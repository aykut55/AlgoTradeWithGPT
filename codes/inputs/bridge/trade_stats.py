import json
import sys

pnl = json.load(sys.stdin.buffer)
print(json.dumps({
    "language": "python",
    "count": len(pnl),
    "wins": sum(x > 0 for x in pnl),
    "losses": sum(x < 0 for x in pnl),
    "flat": pnl.count(0),
    "net": sum(pnl),
}))
