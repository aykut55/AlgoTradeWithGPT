import json
import sys

args = json.load(sys.stdin.buffer)
print(json.dumps({"language": "python", "args": args}, ensure_ascii=True))
