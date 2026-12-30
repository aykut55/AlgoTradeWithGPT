-- Lua 5.3+. Start in a new job directory with the bridge executable on PATH.
local previous = io.open("request.json", "rb")
if previous then previous:close(); error("Use a new job directory") end
local request = assert(io.open("request.json", "wb"))
request:write([[{"version":1,"requestId":"lua-01","operation":"runWorkflow","scriptId":"sample","args":{"values":[2,3,5]}}]], "\r\n")
request:close()
local ok = os.execute("AlgoTrade.Bridge.exe")
local result = assert(io.open("result.json", "rb"))
local text = result:read("*a")
result:close()
print(text)
assert(ok, "Bridge call failed")
