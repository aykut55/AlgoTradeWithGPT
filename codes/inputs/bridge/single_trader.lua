-- Lua 5.3+. The launcher provides a fresh working directory and the Bridge on PATH.
local previous = io.open("request.json", "rb")
if previous then
    previous:close()
    error("Yeni bir calisma dizini gerekli.")
end

local request = assert(io.open("request.json", "wb"))
assert(request:write([[{"version":1,"requestId":"lua-01","operation":"runWorkflow","scriptId":"01","args":{"ReadData":true,"SummaryOnly":true}}]], "\r\n"))
assert(request:close())

local ok, reason, code = os.execute("AlgoTrade.Bridge.exe")
local response = assert(io.open("result.json", "rb"))
local json = assert(response:read("*a"))
response:close()
print("\nLua | SingleTrader JSON")
io.write(json)
if not ok then
    io.stderr:write("Bridge: ", reason, " ", tostring(code), "\n")
    os.exit(1)
end
