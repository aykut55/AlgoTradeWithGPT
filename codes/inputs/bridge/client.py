"""Run in a fresh job directory with AlgoTrade.Bridge.exe on PATH."""
import json
import shutil
import subprocess
from pathlib import Path

exe = shutil.which("AlgoTrade.Bridge.exe")
if not exe:
    raise FileNotFoundError("AlgoTrade.Bridge.exe")
request = {"version": 1, "requestId": "python-01", "operation": "runWorkflow",
           "scriptId": "sample", "args": {"values": [2, 3, 5]}}
with Path("request.json").open("x", encoding="utf-8", newline="") as out:
    out.write(json.dumps(request) + "\r\n")
proc = subprocess.run([exe], timeout=150, check=False)
response = json.loads(Path("result.json").read_text(encoding="utf-8"))
if proc.returncode or response["requestId"] != request["requestId"] or not response["success"]:
    raise RuntimeError(response.get("error") or "Bridge call failed")
print(response["result"])
