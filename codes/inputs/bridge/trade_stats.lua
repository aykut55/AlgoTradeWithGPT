-- Input is a nonempty JSON array of Int32 values serialized by BridgeTradeStats.csx.
local values = assert(io.read("*a"):match("^%s*%[(.-)%]%s*$"))
local wins, losses, flat, net = 0, 0, 0, 0
for item in (values .. ","):gmatch("(.-),") do
    local value = tonumber(assert(item:match("^%s*(%-?%d+)%s*$")))
    net = net + value
    if value > 0 then wins = wins + 1
    elseif value < 0 then losses = losses + 1
    else flat = flat + 1 end
end
print(string.format('{"language":"lua","count":%d,"wins":%d,"losses":%d,"flat":%d,"net":%d}',
    wins + losses + flat, wins, losses, flat, net))
