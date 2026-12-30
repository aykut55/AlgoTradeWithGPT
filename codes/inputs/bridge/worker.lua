-- Input is a single JSON object serialized by C#.
local args = io.read("*a")
io.write('{"language":"lua","args":', args, '}')
