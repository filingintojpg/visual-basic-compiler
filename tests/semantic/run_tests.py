#!/usr/bin/env python3
import re, subprocess, sys, os, collections

ERR = re.compile(r"^(NAME|TYPE|VALUE|FLOW|CODEGEN|INTERNAL) ERROR at line (\d+): (.*)$")
PARSER_ERR = re.compile(r"(PARSER|LEXER) ERROR|syntax error", re.I)

def parse_cases(path):
    lines = open(path, encoding="utf-8").read().split("\n")
    cases, cur = [], None
    for number, raw in enumerate(lines, 1):
        s = raw.strip()
        if s.startswith("'"):
            if cur is None or cur["code"]:
                cur = {"start": number, "end": number, "expected": [], "code": False}
                cases.append(cur)
            text = s[1:].strip()
            if text.startswith("Ошибка:"):
                cur["expected"].append(text[len("Ошибка:"):].strip())
        elif s:
            if cur is None:
                cur = {"start": number, "end": number, "expected": [], "code": False}
                cases.append(cur)
            cur["code"] = True
            cur["end"] = number
    for i, c in enumerate(cases):
        c["limit"] = cases[i + 1]["start"] - 1 if i + 1 < len(cases) else len(lines)
    return cases

def run_compiler(command, path):
    p = subprocess.run(command + [os.path.relpath(path)], capture_output=True, text=True)
    return p.stdout + "\n" + p.stderr

def main(argv):
    strict = "--lines" in argv
    argv = [a for a in argv if a != "--lines"]
    command = ["docker", "compose", "run", "--rm", "vb"]
    if "--" in argv:
        i = argv.index("--"); command = argv[i + 1:]; argv = argv[:i]
    here = os.path.dirname(os.path.abspath(__file__))
    files = argv or sorted(os.path.join(here, f) for f in os.listdir(here) if f.endswith(".vb"))
    failed = 0
    for path in files:
        name = os.path.basename(path)
        cases = parse_cases(path)
        output = run_compiler(command, path)
        actual = [(int(m.group(2)), m.group(3).strip()) for m in map(ERR.match, output.split("\n")) if m]
        problems = []
        if PARSER_ERR.search(output) and not actual:
            problems.append("the file was not parsed:\n    " + "\n    ".join(l for l in output.split("\n") if PARSER_ERR.search(l))[:400])
        expected = collections.Counter(m for c in cases for m in c["expected"])
        got = collections.Counter(m for _, m in actual)
        for m in sorted((expected - got).elements()): problems.append(f"expected, but not reported: {m}")
        for m in sorted((got - expected).elements()): problems.append(f"reported, but not expected:  {m}")
        if strict and not problems:
            for line, m in actual:
                owner = next((c for c in cases if c["start"] <= line <= c["limit"]), cases[0] if line == 0 else None)
                if owner is None or m not in owner["expected"]:
                    problems.append(f"line {line}: '{m}' is not expected in the test case that contains this line")
        print(("PASS  " if not problems else "FAIL  ") + name + f"   ({sum(expected.values())} errors expected)")
        for p in problems: print("      " + p)
        failed += bool(problems)
    print(f"\n{len(files) - failed} of {len(files)} files passed")
    return 1 if failed else 0

if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
