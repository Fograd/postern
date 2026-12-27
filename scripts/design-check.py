#!/usr/bin/env python3
"""Counts distances and corners outside docs/dev/DESIGN.md, per app.

Older screens still have many; the numbers in BASELINE may only go down.
  python3 scripts/design-check.py            fails when an app has more than its baseline
  python3 scripts/design-check.py --list ios lists the places
"""
import pathlib
import re
import sys

ROOT = pathlib.Path(__file__).resolve().parent.parent
SPACE = {0, 1, 2, 4, 8, 12, 16, 24, 32}
CORNER = {8, 12, 20}
BASELINE = {"ios": 117, "mac": 345}
APPS = {"ios": ["apps/ios/App"], "mac": ["apps/mac/Postern"]}

DISTANCE = re.compile(r"(?:\bspacing: |\.padding\((?:\[?\.[\w, .\]]+, )?)-?(\d+(?:\.\d+)?)\b")
ROUND = re.compile(r"cornerRadius: (\d+(?:\.\d+)?)\b")


def places(app):
    for folder in APPS[app]:
        for file in sorted((ROOT / folder).rglob("*.swift")):
            for n, line in enumerate(file.read_text().splitlines(), 1):
                for pattern, allowed, what in ((DISTANCE, SPACE, "distance"), (ROUND, CORNER, "corner")):
                    for m in pattern.finditer(line):
                        if float(m[1]) not in allowed:
                            yield f"{file.relative_to(ROOT)}:{n}: {what} {m[1]}"


def main():
    if len(sys.argv) == 3 and sys.argv[1] == "--list":
        print("\n".join(places(sys.argv[2])))
        return 0
    failed = False
    for app, limit in BASELINE.items():
        count = sum(1 for _ in places(app))
        failed |= count > limit
        print(f"{app}: {count} outside the design rules (limit {limit}){'  <- more than before' if count > limit else ''}")
    return int(failed)


sys.exit(main())
