using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;

Dictionary<char, Room> ParseInput(string[] lines)
{
    var ret = new Dictionary<char, Room>();
    Room r = null;
    int mlc = 0;
    int rlc = 0;
    int mid = 0;
    int rid = 0;
    foreach (var line in lines)
    {
        if (line == "")
            continue;
        else if (line.Contains("Room"))
        {
            if (r != null)
            {
                r.maxY = r.MundaneMap.Keys.Count;
                r.maxX = r.MundaneMap.First().Value.Keys.Count;
                r.TopExit = (0, r.MundaneMap[0].Single(v => v.Value.ItemType == '.').Key, r.MundaneMap[0].Single(v => v.Value.ItemType == '.').Value.Id);
                r.BottomExit = (r.maxY - 1, r.MundaneMap[r.maxY - 1].Single(v => v.Value.ItemType == '.').Key, r.MundaneMap[r.maxY - 1].Single(v => v.Value.ItemType == '.').Value.Id);
                r.LeftExit = (r.MundaneMap.Select(kvp => (kvp.Key, kvp.Value[0])).Single(v => v.Item2.ItemType == '.').Key, 0, r.MundaneMap.Select(kvp => (kvp.Key, kvp.Value[0])).Single(v => v.Item2.ItemType == '.').Item2.Id);
                r.RightExit = (r.MundaneMap.Select(kvp => (kvp.Key, kvp.Value[r.maxX - 1])).Single(v => v.Item2.ItemType == '.').Key, r.maxX - 1, r.MundaneMap.Select(kvp => (kvp.Key, kvp.Value[r.maxX - 1])).Single(v => v.Item2.ItemType == '.').Item2.Id);

                ret.Add(r.Id, r);
            }
            mlc = 0;
            rlc = 0;
            mid = 0;
            rid = 0;
            r = new Room { Id = line.Replace("Room \"", "").Replace("\":", "")[0] };
        }
        else if (line.Contains("."))
        {
            r.MundaneMap.Add(mlc, new Dictionary<long, Item>());
            for (int i = 0; i < line.Length; i++)
                r.MundaneMap[mlc].Add(i, new Item { Id = mid++, ItemType = line[i] });
            mlc++;
        }
        else
        {
            r.RecursiveMap.Add(rlc, new Dictionary<long, Item>());
            for (int i = 0; i < line.Length; i++)
                r.RecursiveMap[rlc].Add(i, new Item { Id = rid++, ItemType = line[i] });
            rlc++;
        }
    }
    r.maxY = r.MundaneMap.Keys.Count;
    r.maxX = r.MundaneMap.First().Value.Keys.Count;
    r.TopExit = (0, r.MundaneMap[0].Single(v => v.Value.ItemType == '.').Key, r.MundaneMap[0].Single(v => v.Value.ItemType == '.').Value.Id);
    r.BottomExit = (r.maxY - 1, r.MundaneMap[r.maxY - 1].Single(v => v.Value.ItemType == '.').Key, r.MundaneMap[r.maxY - 1].Single(v => v.Value.ItemType == '.').Value.Id);
    r.LeftExit = (r.MundaneMap.Select(kvp => (kvp.Key, kvp.Value[0])).Single(v => v.Item2.ItemType == '.').Key, 0, r.MundaneMap.Select(kvp => (kvp.Key, kvp.Value[0])).Single(v => v.Item2.ItemType == '.').Item2.Id);
    r.RightExit = (r.MundaneMap.Select(kvp => (kvp.Key, kvp.Value[r.maxX - 1])).Single(v => v.Item2.ItemType == '.').Key, r.maxX - 1, r.MundaneMap.Select(kvp => (kvp.Key, kvp.Value[r.maxX - 1])).Single(v => v.Item2.ItemType == '.').Item2.Id);

    ret.Add(r.Id, r);
    return ret;
}

Dictionary<int, long> Dijkstra(Dictionary<int, List<(int Node, long Weight)>> graph, int start)
{
    var ret = new Dictionary<int, long>();
    var q = new PriorityQueue<int, long>();

    foreach (var node in graph.Keys)
    {
        ret[node] = long.MaxValue;
    }

    ret[start] = 0;
    q.Enqueue(start, 0);

    while (q.TryDequeue(out int c, out long d))
    {
        if (d > ret[c])
            continue;

        foreach (var (neighbor, weight) in graph[c])
        {
            long newDistance = d + weight;

            if (newDistance < ret[neighbor])
            {
                ret[neighbor] = newDistance;
                q.Enqueue(neighbor, newDistance);
            }
        }
    }

    return ret;
}

var input = File.ReadAllLines("input.txt");
long ret1 = long.MaxValue;

var rooms = ParseInput(input);

foreach (var room in rooms)
{
    var g = room.Value.BuildMundaneGraph();
    room.Value.Distances.Add(1, new Dictionary<(char from, char to), long>());

    var dists = Dijkstra(g, room.Value.MundaneMap[room.Value.LeftExit.y][room.Value.LeftExit.x].Id);
    room.Value.LeftToTop = dists[room.Value.TopExit.id];
    room.Value.LeftToRight = dists[room.Value.RightExit.id];
    room.Value.LeftToBottom = dists[room.Value.BottomExit.id];
    dists = Dijkstra(g, room.Value.MundaneMap[room.Value.TopExit.y][room.Value.TopExit.x].Id);
    room.Value.TopToBottom= dists[room.Value.BottomExit.id];
    room.Value.TopToRight= dists[room.Value.RightExit.id];
    dists = Dijkstra(g, room.Value.MundaneMap[room.Value.BottomExit.y][room.Value.BottomExit.x].Id);
    room.Value.BottomToRight= dists[room.Value.RightExit.id];

    room.Value.Distances[1].Add(('l', 'u'), room.Value.LeftToTop);
    room.Value.Distances[1].Add(('u', 'l'), room.Value.LeftToTop);
    room.Value.Distances[1].Add(('l', 'r'), room.Value.LeftToRight);
    room.Value.Distances[1].Add(('r', 'l'), room.Value.LeftToRight);
    room.Value.Distances[1].Add(('l', 'd'), room.Value.LeftToBottom);
    room.Value.Distances[1].Add(('d', 'l'), room.Value.LeftToBottom);
    room.Value.Distances[1].Add(('u', 'd'), room.Value.TopToBottom);
    room.Value.Distances[1].Add(('d', 'u'), room.Value.TopToBottom);
    room.Value.Distances[1].Add(('u', 'r'), room.Value.TopToRight);
    room.Value.Distances[1].Add(('r', 'u'), room.Value.TopToRight);
    room.Value.Distances[1].Add(('d', 'r'), room.Value.BottomToRight);
    room.Value.Distances[1].Add(('r', 'd'), room.Value.BottomToRight);
}

var dbg = rooms.Min(r => r.Value.LeftToRight);


var roomT = rooms['T'];
ret1 = roomT.Dist(rooms, 10, ('l', 'r'));

Console.WriteLine(ret1);
Console.ReadLine();

class Room
{
    public char Id { get; set; }
    public long maxX { get; set; }
    public long maxY { get; set; }

    public Dictionary<long, Dictionary<long, Item>> RecursiveMap { get; set; } = new Dictionary<long, Dictionary<long, Item>>();
    public Dictionary<long, Dictionary<long, Item>> MundaneMap { get; set; } = new Dictionary<long, Dictionary<long, Item>>();

    public (long y, long x, int id) TopExit { get; set; }
    public (long y, long x, int id) BottomExit { get; set; }
    public (long y, long x, int id) LeftExit { get; set; }
    public (long y, long x, int id) RightExit { get; set; }

    public long LeftToRight = long.MaxValue;
    public long LeftToTop = long.MaxValue;
    public long LeftToBottom = long.MaxValue;
    public long TopToBottom = long.MaxValue;
    public long TopToRight = long.MaxValue;
    public long BottomToRight = long.MaxValue;

    public Dictionary<int, Dictionary<(char from, char to), long>> Distances { get; set; } = new Dictionary<int, Dictionary<(char from, char to), long>>();

    public bool IsDeadEnd { get { return LeftToRight == long.MaxValue && LeftToTop == long.MaxValue && LeftToBottom == long.MaxValue && TopToBottom == long.MaxValue && TopToRight == long.MaxValue && BottomToRight == long.MaxValue; } }
    public bool IsTopDeadEnd { get { return LeftToTop == long.MaxValue && TopToBottom == long.MaxValue && TopToRight == long.MaxValue ; } }
    public bool IsBottomDeadEnd { get { return LeftToBottom == long.MaxValue && TopToBottom == long.MaxValue && BottomToRight == long.MaxValue; } }
    public bool IsLeftDeadEnd { get { return LeftToRight == long.MaxValue && LeftToTop == long.MaxValue && LeftToBottom == long.MaxValue; } }
    public bool IsRightDeadEnd { get { return LeftToRight == long.MaxValue && TopToRight == long.MaxValue && BottomToRight == long.MaxValue; } }

    public List<(long y, long x, char edge)> Adjacent((long y, long x)coord)
    {
        List<(long, long, char edge)> ret = new List<(long, long, char edge)>();
        if(coord.y>0)
        {
            ret.Add((coord.y - 1, coord.x, 'u'));
        }
        if(coord.y < maxY - 1)
        {
            ret.Add((coord.y + 1, coord.x, 'd'));
        }
        if (coord.x > 0)
        {
            ret.Add((coord.y, coord.x - 1, 'l'));
        }
        if (coord.x < maxX - 1)
        {
            ret.Add((coord.y, coord.x + 1, 'r'));
        }
        return ret;
    }

    public Dictionary<int, List<(int Node, long Weight)>> BuildMundaneGraph()
    {
        int id = 0;
        Dictionary<int, List<(int Node, long Weight)>> ret = new Dictionary<int, List<(int Node, long Weight)>>();
        foreach (var my in MundaneMap)
        {
            foreach (var mx in my.Value)
            {
                if (mx.Value.ItemType == '#')
                    continue;
                var ws = new List<(int Node, long Weight)>();
                var ns = Adjacent((my.Key, mx.Key));
                foreach (var n in ns)
                {
                    var it = MundaneMap[n.y][n.x];
                    if (it.ItemType != '#')
                    {
                        ws.Add((it.Id, 1));
                    }
                }
                ret.Add(mx.Value.Id, ws);
            }
        }

        return ret;
    }

    public long Dist(Dictionary<char, Room> rooms, int level, (char from, char to) dir)
    {
        if(level == 2)
        {

        }
        if (Distances.ContainsKey(level) && Distances[level].ContainsKey(dir))
        {
            return Distances[level][dir];
        }
        else
        {
            var nextMoves = new PriorityQueue<(long y, long x, char dir, long dist), long>();
            var starts = new List<(long y, long x, char edge)> { (maxY / 2, 0, 'l'), (0, maxX / 2, 'u'), (maxY / 2, maxX - 1, 'r'), (maxY - 1, maxX / 2, 'd') };

            var start = starts.Single(k=>k.edge == dir.from);
            var end = starts.Single(k => k.edge == dir.to);
            char dc = ' ';
            if (dir.from == 'l')
                dc = 'r';
            if (dir.from == 'r')
                dc = 'l';
            if (dir.from == 'u')
                dc = 'd';
            if (dir.from == 'd')
                dc = 'u';


            (long y, long x, char dir, long dist) currMove = (start.y, start.x, dc, 0);
            var cache = new Dictionary<(long, long), long>();
            while (true)
            {
                var currRoom = rooms[RecursiveMap[currMove.y][currMove.x].ItemType];
                if (currMove.y == end.y && currMove.x == end.x)
                {
                    long sr = long.MaxValue;
                    if (currMove.dir == 'r' && currRoom.Dist(rooms, level - 1, ('l', dir.to)) != long.MaxValue)
                    {
                        sr = currMove.dist + currRoom.Dist(rooms, level - 1, ('l', dir.to));
                    }
                    else if (currMove.dir == 'd' && currRoom.Dist(rooms, level - 1, ('u', dir.to)) != long.MaxValue)
                    {
                        sr = currMove.dist + currRoom.Dist(rooms, level - 1, ('u', dir.to));
                    }
                    else if (currMove.dir == 'u' && currRoom.Dist(rooms, level - 1, ('d', dir.to)) != long.MaxValue)
                    {
                        sr = currMove.dist + currRoom.Dist(rooms, level - 1, ('d', dir.to));
                    }
                    else if (currMove.dir == 'l' && currRoom.Dist(rooms, level - 1, ('r', dir.to)) != long.MaxValue)
                    {
                        sr = currMove.dist + currRoom.Dist(rooms, level - 1, ('r', dir.to));
                    }

                    if(!Distances.ContainsKey(level))
                    {
                        Distances.Add(level, new Dictionary<(char from, char to), long>());
                    }
                    Distances[level].Add(dir, sr);
                    Distances[level].Add((dir.to, dir.from), sr);

                    return sr;
                }
                
                var ns = Adjacent((currMove.y, currMove.x));
                long l = long.MaxValue, r = long.MaxValue, u = long.MaxValue, d = long.MaxValue;

                if (currMove.dir == 'r')
                {
                    l = long.MaxValue;
                    r = currRoom.Dist(rooms, level - 1, ('l', 'r'));
                    u = currRoom.Dist(rooms, level - 1, ('l', 'u')); 
                    d = currRoom.Dist(rooms, level - 1, ('l', 'd')); 
                }
                else if (currMove.dir == 'l')
                {
                    r = long.MaxValue;
                    l = currRoom.Dist(rooms, level - 1, ('r', 'l')); 
                    u = currRoom.Dist(rooms, level - 1, ('r', 'u')); 
                    d = currRoom.Dist(rooms, level - 1, ('r', 'd')); 
                }
                else if (currMove.dir == 'u')
                {
                    d = long.MaxValue;
                    r = currRoom.Dist(rooms, level - 1, ('d', 'r')); 
                    u = currRoom.Dist(rooms, level - 1, ('d', 'u')); 
                    l = currRoom.Dist(rooms, level - 1, ('d', 'l')); 
                }
                else if (currMove.dir == 'd')
                {
                    u = long.MaxValue;
                    d = currRoom.Dist(rooms, level - 1, ('u', 'd')); 
                    r = currRoom.Dist(rooms, level - 1, ('u', 'r')); 
                    l = currRoom.Dist(rooms, level - 1, ('u', 'l')); 
                }

                foreach (var n in ns)
                {
                    if (n.edge == 'u' && u != long.MaxValue)
                    {
                        var v = currMove.dist + u + 1;
                        if (!cache.ContainsKey((n.y, n.x)))
                        {
                            cache.Add((n.y, n.x), long.MaxValue);
                        }
                        if (cache[(n.y, n.x)] > v)
                        {
                            nextMoves.Enqueue((n.y, n.x, n.edge, v), v);
                            cache[(n.y, n.x)] = v;
                        }
                    }
                    else if (n.edge == 'd' && d != long.MaxValue)
                    {
                        var v = currMove.dist + d + 1;
                        if (!cache.ContainsKey((n.y, n.x)))
                        {
                            cache.Add((n.y, n.x), long.MaxValue);
                        }
                        if (cache[(n.y, n.x)] > v)
                        {
                            nextMoves.Enqueue((n.y, n.x, n.edge, v), v);
                            cache[(n.y, n.x)] = v;
                        }
                    }
                    else if (n.edge == 'r' && r != long.MaxValue)
                    {
                        var v = currMove.dist + r + 1;
                        if (!cache.ContainsKey((n.y, n.x)))
                        {
                            cache.Add((n.y, n.x), long.MaxValue);
                        }
                        if (cache[(n.y, n.x)] > v)
                        {
                            nextMoves.Enqueue((n.y, n.x, n.edge, v), v);
                            cache[(n.y, n.x)] = v;
                        }
                    }
                    else if (n.edge == 'l' && l != long.MaxValue)
                    {
                        var v = currMove.dist + l + 1;
                        if (!cache.ContainsKey((n.y, n.x)))
                        {
                            cache.Add((n.y, n.x), long.MaxValue);
                        }
                        if (cache[(n.y, n.x)] > v)
                        {
                            nextMoves.Enqueue((n.y, n.x, n.edge, v), v);
                            cache[(n.y, n.x)] = v;
                        }
                    }
                }
                if (nextMoves.Count == 0)
                    break;
                currMove = nextMoves.Dequeue();
            }
        }
        if (!Distances.ContainsKey(level))
        {
            Distances.Add(level, new Dictionary<(char from, char to), long>());
        }

        Distances[level].Add(dir, long.MaxValue);
        Distances[level].Add((dir.to, dir.from), long.MaxValue);

        return long.MaxValue;
    }
}

class Item
{
    public int Id { get; set; }
    public char ItemType { get; set; }
}

class RoomItem
{
    public int Id { get; set; }
    public char ItemType { get; set; }
}