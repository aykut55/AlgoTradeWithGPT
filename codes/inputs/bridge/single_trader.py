"""Run workflow 01 with the Bridge build's profiles in a fresh directory."""
import json
from pathlib import Path
import shutil
import subprocess
import uuid


def run_single_trader():
    exe = shutil.which("AlgoTrade.Bridge.exe")
    if not exe:
        raise FileNotFoundError("AlgoTrade.Bridge.exe")
    request = {
        "version": 1,
        "requestId": uuid.uuid4().hex,
        "operation": "runWorkflow",
        "scriptId": "01",
        "args": {"ReadData": True},
    }
    with Path("request.json").open("x", encoding="utf-8", newline="") as out:
        out.write(json.dumps(request) + "\r\n")
    proc = subprocess.run([exe], check=False)
    response = json.loads(Path("result.json").read_text(encoding="utf-8-sig"))
    if response["version"] != 1 or response["requestId"] != request["requestId"]:
        raise RuntimeError("Unexpected Bridge response")
    if proc.returncode or not response["success"]:
        raise RuntimeError(response["error"] or "SingleTrader failed")
    if not response["result"]:
        raise RuntimeError("No completed trader")
    return response["result"]


if __name__ == "__main__":
    print(json.dumps(run_single_trader(), indent=2, ensure_ascii=False))
