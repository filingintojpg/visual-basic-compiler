#!/usr/bin/env python3
import os, subprocess, sys, tempfile

here = os.path.dirname(os.path.abspath(__file__))
args = sys.argv[1:]
files = args[:args.index('--')] if '--' in args else []
rest = args[args.index('--') + 1:] if '--' in args else args
compiler = rest[0]
rtl = rest[1] if len(rest) > 1 else '/build/rtl'
if not files:
    files = sorted(os.path.join(here, f) for f in os.listdir(here) if f.endswith('.vb'))

failed = 0
for vb in files:
    expected_path = vb[:-3] + '.expected'
    expected = open(expected_path, encoding='utf-8', newline='').read()
    with tempfile.TemporaryDirectory() as out:
        env = dict(os.environ, VB_OUT=out)
        c = subprocess.run([compiler, vb], env=env, capture_output=True, text=True)
        main_file = os.path.join(out, '.main')
        if c.returncode != 0 or not os.path.exists(main_file):
            print(f'FAIL {os.path.basename(vb)}: compilation\n{c.stdout}{c.stderr}')
            failed += 1
            continue
        main = open(main_file).read().strip()
        r = subprocess.run(['java', '-cp', f'{out}:{rtl}', main], capture_output=True, text=True)
        if r.stdout != expected:
            print(f'FAIL {os.path.basename(vb)}: output differs\n--- expected\n{expected}--- got\n{r.stdout}{r.stderr}')
            failed += 1
        else:
            print(f'ok   {os.path.basename(vb)}')
print(f'{len(files) - failed}/{len(files)} passed')
sys.exit(1 if failed else 0)
