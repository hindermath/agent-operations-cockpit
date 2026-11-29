"""Read-only RAW series evidence check before and after RAW-01 completion."""

import argparse
import hashlib
import json
import re
import subprocess
import sys
from pathlib import Path


ROOT = Path(__file__).resolve().parent.parent
GATE = "specs/intake-series/aoc-raw-features/review-gate.json"


def repository_file(relative):
    path = Path(relative)
    resolved = (ROOT / path).resolve()
    if path.is_absolute() or ".." in path.parts or not resolved.is_relative_to(ROOT) or not resolved.is_file():
        raise ValueError(f"Missing or unsafe evidence path: {relative}")
    return resolved


def read(relative):
    return json.loads(repository_file(relative).read_text(encoding="utf-8-sig"))


def validate_artifact(preset, kind, flag, path):
    repository_file(path)
    script = f".specify/presets/intake-{preset}-governance/scripts/validate-intake-{kind}"
    subprocess.run(["bash", f"{script}.sh", f"--{flag.lower()}", path, "--repo", "."], cwd=ROOT, check=True)
    subprocess.run(["pwsh", "-NoProfile", "-File", f"{script}.ps1", f"-{flag}", path, "-Repo", "."], cwd=ROOT, check=True)


def git(*args):
    return subprocess.run(["git", *args], cwd=ROOT, check=True, stdout=subprocess.PIPE).stdout


def validate_archived_raw01(gate, member, row):
    # Bind the archived intake and historical reviews to the implementation merge.
    # Archiv und historische Reviews bleiben an den Implementierungsmerge gebunden.
    lifecycle = read(gate["intakeLifecycle"])
    (record,) = lifecycle["records"]
    original = gate["initialCandidate"]
    archived = member["path"]
    if (lifecycle["schemaVersion"] != "1.1" or record["logicalTargetId"] != "RAW-01"
            or record["originalPath"] != original or record["archivedPath"] != archived
            or record["originalNormalizedSha256"] != member["normalizedSha256"]
            or record["branch"] != "005-reference-agentic-workspace"
            or (ROOT / original).exists()):
        raise ValueError("RAW-01 archive does not match the lifecycle binding.")
    merge = record["implementationMerge"]
    rename = record["archiveRenameCommit"]
    if any(not re.fullmatch(r"[0-9a-f]{40}", revision) for revision in (merge, rename)):
        raise ValueError("RAW-01 completion revisions must be full commit IDs.")
    if (len(git("rev-list", "--parents", "-n", "1", merge).split()) != 3
            or git("rev-parse", f"{rename}^").decode().strip() != merge):
        raise ValueError("RAW-01 rename must directly follow the implementation merge.")
    git("merge-base", "--is-ancestor", rename, "HEAD")
    content = repository_file(archived).read_bytes()
    stamped = f"{original.removesuffix('.md')}.{record['branch']}.md"
    if (hashlib.sha256(content).hexdigest() != record["originalRawSha256"]
            or git("show", f"{merge}:{original}") != content
            or git("show", f"{rename}:{stamped}") != content):
        raise ValueError("RAW-01 archive must preserve the exact merged intake bytes.")
    for key, gate_key in (("authoringReceipt", "authoringReceipt"), ("readySingleReview", "singleReview")):
        evidence = record[key]
        path = row[gate_key]
        blob = repository_file(path).read_bytes()
        if (evidence["path"] != path or evidence["rawSha256"] != hashlib.sha256(blob).hexdigest()
                or git("show", f"{merge}:{path}") != blob):
            raise ValueError(f"Historical RAW-01 evidence drift: {path}")
    return original


def validate(archive_only=False):
    gate = read(GATE)
    config = read("requirements/intake-governance.json")
    manifest_path = gate["seriesManifest"]
    if manifest_path != config["collections"]["seriesManifest"]:
        raise ValueError("The RAW gate and the active series are out of sync.")
    manifest = read(manifest_path)
    members = manifest["orderedTargets"]
    reviews = gate["requiredReviews"]
    paths = [member["path"] for member in members]
    expected_ids = {f"{i:02}" for i in range(1, 10)}
    ids = {match.group(1) for path in paths if (match := re.fullmatch(
        r"requirements/intakes/(?:active|archive)/Lastenheft_RAW-(\d{2})-[^/]+\.md", path
    ))}
    if ids != expected_ids or len(paths) != 9 or [row["intakePath"] for row in reviews] != paths:
        raise ValueError("The gate must cover all nine RAW series targets exactly once in series order.")
    eligible = [member["path"] for member in members if member["status"] == "Eligible"]
    completed = [member["path"] for member in members if member["status"] == "Completed"]
    archived = bool(completed)
    if archived:
        if (completed != paths[:1] or "/archive/Lastenheft_RAW-01-" not in paths[0]
                or eligible != [gate["selectedCandidate"]] or eligible != paths[1:2]
                or "/Lastenheft_RAW-03-" not in eligible[0]):
            raise ValueError("RAW-01 must be archived and RAW-03 the sole selected successor.")
    elif eligible != [gate["initialCandidate"]] or eligible != paths[:1] or "/Lastenheft_RAW-01-" not in eligible[0]:
        raise ValueError("RAW-01 must be the sole selected initial candidate.")
    if archive_only and not archived:
        raise ValueError("RAW-01 is not archived.")

    prerequisite = gate["prerequisite"]
    milestone = read(prerequisite["evidence"])["authoringMilestone"]
    text = repository_file(prerequisite["intake"]).read_text(encoding="utf-8-sig")
    if milestone["intake"] != prerequisite["intake"] or hashlib.sha256(text.encode()).hexdigest() != prerequisite["normalizedSha256"]:
        raise ValueError("META-LH-05 authoring evidence does not bind the milestone intake.")
    milestone_paths = [gate["initialCandidate"], *paths[1:]] if archived else paths
    if {Path(path).name for path in milestone["outputs"]} != {Path(path).name for path in milestone_paths}:
        raise ValueError("META-LH-05 authoring evidence does not cover this RAW series.")

    superseded = {
        read(path.relative_to(ROOT)).get("supersedes")
        for path in (ROOT / "specs/intake-review-results").glob("*.json")
    }
    validate_artifact("sequencing", "series-manifest", "File", manifest_path)
    for index, (member, row) in enumerate(zip(members, reviews)):
        if archive_only and index > 0:
            break
        historical = archived and index == 0
        target_path = validate_archived_raw01(gate, member, row) if historical else member["path"]
        target = {"path": target_path, "normalizedSha256": member["normalizedSha256"]}
        authoring = read(row["authoringReceipt"])
        review = read(row["singleReview"])
        if (authoring["status"] != "ReadyForReview" or authoring["target"] != target
                or authoring["series"]["seriesId"] != manifest["seriesId"]
                or authoring["series"]["manifestPath"] != manifest_path):
            raise ValueError(f"Authoring receipt does not bind the series target: {member['path']}")
        if (review["mode"] != "Single" or review["status"] != "Ready" or review["reviewId"] in superseded
                or len(review["targets"]) != 1
                or any(review["targets"][0].get(key) != value for key, value in target.items())
                or any(review[name] for name in ("findings", "questions", "acceptedRisks"))):
            raise ValueError(f"No current Ready Single review for: {member['path']}")
        if not historical:
            validate_artifact("authoring", "authoring-receipt", "Receipt", row["authoringReceipt"])
            validate_artifact("review", "review-result", "Result", row["singleReview"])
    if archive_only:
        return "RAW-01 manual archive and historical Ready evidence are valid"
    return "RAW-01 archived; RAW-03 selected; eight current Ready Singles and receipts" if archived else (
        "RAW-01 selected; nine current Ready Singles and receipts"
    )


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--archive-only", action="store_true", help="Verify the manual RAW-01 closeout only.")
    args = parser.parse_args()
    try:
        summary = validate(args.archive_only)
    except (KeyError, OSError, TypeError, ValueError, subprocess.CalledProcessError) as error:
        sys.exit(f"RAW review gate blocked: {error}")
    suffix = "" if args.archive_only else " Active evidence passed in Bash and PowerShell."
    print(f"PASS: {summary}.{suffix}")
