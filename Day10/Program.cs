Dictionary<int, int> Dijkstra(Dictionary<int, List<(int Node, int Weight)>> graph, int start)
{
    var ret = new Dictionary<int, int>();
    var q = new PriorityQueue<int, int>();

    foreach (var node in graph.Keys)
    {
        ret[node] = int.MaxValue;
    }

    ret[start] = 0;
    q.Enqueue(start, 0);

    while (q.TryDequeue(out int c, out int d))
    {
        if (d > ret[c])
            continue;

        foreach (var (neighbor, weight) in graph[c])
        {
            int newDistance = d + weight;

            if (newDistance < ret[neighbor])
            {
                ret[neighbor] = newDistance;
                q.Enqueue(neighbor, newDistance);
            }
        }
    }

    return ret;
}

List<Map> ParseInput(string[] input)
{
    var maps = new List<Map>();
    int id = 0;
    int i = 0;
    bool end = false;
    while (!end)
    {
        var map = new Map();
        var currLine = input[i];
        int y = 0;
        id = 0;
        while (currLine != "" && i < input.Length)
        {
            map.Items.Add(y, new Dictionary<int, Item>());
            currLine = input[i];

            for (int x = 0; x < currLine.Length; x++)
            {
                var item = new Item { Id = id, Coordinate = new Coordinate { X = x, Y = y }, ItemType = currLine[x] };
                map.ItemsList.Add(item);
                map.Items[y].Add(x, item);
                id++;
            }
            i++;
            y++;
        }
        map.Items.Remove(map.Items.Keys.Max());
        maps.Add(map);
        if (i == input.Length)
            end = true;
        i++;
    }
    return maps;
}

long SolveMap(Map map)
{
    var range = Enumerable.Range(0, map.Sections.Count);
    var nextMoves = new PriorityQueue<(string, List<Item>), int>();
    Dictionary<string, int> cache = new Dictionary<string, int>();

    string movesofar = "";
    while (!range.All(i => map.Sections[i].Shelter.Coordinate.X == map.Sections[i].Robot.Coordinate.X && map.Sections[i].Shelter.Coordinate.Y == map.Sections[i].Robot.Coordinate.Y))
    {
        var possMove = new HashSet<char>();
        for (int csi = 0; csi < map.Sections.Count; csi++)
        {
            var cs = map.Sections[csi];
            var pms = cs.Neighbour(cs.Robot);
            foreach (var pm in pms)
            {
                possMove.Add(pm.Item2);
            }
        }

        foreach (var pm in possMove)
        {
            var iss = map.Sections.Select(s => s.MoveRobot(pm)).ToList();
            var state = string.Join(",", iss.Select(s => s.Coordinate.X + "," + s.Coordinate.Y)) + "," + pm;
            if(cache.ContainsKey(state))
            {
                if (movesofar.Length + 1 >= cache[state])
                {
                    continue;
                }
                else
                {
                    cache[state] = movesofar.Length + 1;
                }
            }
            else
            {
                cache.Add(state, movesofar.Length + 1);
            }
            
            var maxdist = iss.Select((s, i) => map.Sections[i].Distances[s.Id]).Max();
            nextMoves.Enqueue((movesofar + pm, iss), maxdist + movesofar.Length + 1);
        }

        var nm = nextMoves.Dequeue();

        movesofar = nm.Item1;
        for (int ni = 0; ni < nm.Item2.Count; ni++)
        {
            map.Sections[ni].Robot = nm.Item2[ni];
        }
    }
    return movesofar.Length;
}

var input = File.ReadAllLines("input.txt");
long ret1 = 1;
long ret2 = 1;
File.Delete("out.txt");

List<Map> maps = ParseInput(input);


foreach (var map in maps)
{
    var sr = 0;
    map.SplitToSections();

    foreach (var r in map.Sections)
    {
        var g = r.BuildGraph();
        r.Distances = Dijkstra(g, r.Shelter.Id);
        
        var dsts = Dijkstra(g, r.Robot.Id);
        var xx = dsts[r.Shelter.Id];
        sr += xx;
    }
    ret1 *= sr;
    var r2 = SolveMap(map);
    ret2 *= r2;
    Console.WriteLine(r2);
}


Console.WriteLine(ret1);
Console.WriteLine(ret2);
Console.ReadLine();

public class MapSection
{
    public Dictionary<int, Dictionary<int, Item>> Items { get; set; } = new Dictionary<int, Dictionary<int, Item>>();
    public List<Item> ItemsList { get; set; } = new List<Item>();

    public Item Robot { get; set; }
    public Item Shelter { get; set; }
    public Dictionary<int , int> Distances{ get; set; }
    public Dictionary<(int From, int To), int> Floyd { get; set; }

    public Item MoveRobot(char dir)
    {
        Item ret = Robot;
        if(dir == 'l')
        {
            if (Items.ContainsKey(Robot.Coordinate.Y))
            {
                if (Items[Robot.Coordinate.Y].ContainsKey(Robot.Coordinate.X - 1))
                {
                    var ni = Items[Robot.Coordinate.Y][Robot.Coordinate.X - 1];
                    if (ni.ItemType != '#')
                        ret = ni; ;
                }
            }
        }
        else if (dir == 'r')
        {
            if (Items.ContainsKey(Robot.Coordinate.Y))
            {
                if (Items[Robot.Coordinate.Y].ContainsKey(Robot.Coordinate.X + 1))
                {
                    var ni = Items[Robot.Coordinate.Y][Robot.Coordinate.X + 1];
                    if (ni.ItemType != '#')
                        ret = ni; ;
                }
            }
        }
        else if (dir == 'u')
        {
            if (Items.ContainsKey(Robot.Coordinate.Y - 1))
            {
                if (Items[Robot.Coordinate.Y - 1].ContainsKey(Robot.Coordinate.X))
                {
                    var ni = Items[Robot.Coordinate.Y - 1][Robot.Coordinate.X];
                    if (ni.ItemType != '#')
                        ret = ni; ;
                }
            }
        }
        else if (dir == 'd')
        {
            if (Items.ContainsKey(Robot.Coordinate.Y + 1))
            {
                if (Items[Robot.Coordinate.Y + 1].ContainsKey(Robot.Coordinate.X))
                {
                    var ni = Items[Robot.Coordinate.Y + 1][Robot.Coordinate.X];
                    if (ni.ItemType != '#')
                        ret = ni; ;
                }
            }
        }
        return ret;
    }

    public List<(Item, char)> Neighbour(Item item)
    {
        var ret = new List<(Item, char)>();
        var nx = item.Coordinate.X;
        var ny = item.Coordinate.Y;

        if (Items.ContainsKey(ny))
        {
            if (Items[ny].ContainsKey(nx - 1))
            {
                var ni = Items[ny][nx - 1];
                if (ni.ItemType != '#')
                    ret.Add((ni, 'l'));
            }
        }

        if (Items.ContainsKey(ny))
        {
            if (Items[ny].ContainsKey(nx + 1))
            {
                var ni = Items[ny][nx + 1];
                if (ni.ItemType != '#')
                    ret.Add((ni, 'r'));
            }
        }

        if (Items.ContainsKey(ny - 1))
        {
            if (Items[ny - 1].ContainsKey(nx))
            {
                var ni = Items[ny - 1][nx];
                if (ni.ItemType != '#')
                    ret.Add((ni, 'u'));
            }
        }

        if (Items.ContainsKey(ny + 1))
        {
            if (Items[ny + 1].ContainsKey(nx))
            {
                var ni = Items[ny + 1][nx];
                if (ni.ItemType != '#')
                    ret.Add((ni, 'd'));
            }
        }

        return ret;
    }

    public Dictionary<int, List<(int Node, int Weight)>> BuildGraph()
    {
        Dictionary<int, List<(int Node, int Weight)>> ret = new Dictionary<int, List<(int Node, int Weight)>>();
        foreach (var item in ItemsList)
        {
            if (item.ItemType == '#')
                continue;
            var ws = new List<(int Node, int Weight)>();
            var ns = item.Coordinate.Adjacent();
            foreach (var n in ns)
            {
                if (Items.ContainsKey(n.Y))
                {
                    if (Items[n.Y].ContainsKey(n.X))
                    {
                        var it = Items[n.Y][n.X];
                        if (it.ItemType != '#')
                        {
                            ws.Add((it.Id, 1));
                        }
                    }
                }
            }
            ret.Add(item.Id, ws);
        }

        return ret;
    }
}

public class Map
{
    public List<MapSection> Sections { get; set; } = new List<MapSection>();

    public Dictionary<int, Dictionary<int, Item>> Items { get; set; } = new Dictionary<int, Dictionary<int, Item>>();
    public List<Item> ItemsList { get; set; } = new List<Item>();

    public void SplitToSections()
    {
        int splitwidth = 0;
        for (int i = 1; i < Items[0].Count - 1; i++)
        {
            if (ItemsList.Where(item => item.Coordinate.X == i).All(item => item.ItemType == '#'))
            {
                splitwidth = i;
                break;
            }
        }

        var splitmapnum = Items[0].Count / splitwidth;
        for (int i = 0; i < splitmapnum; i++)
        {
            var ms = new MapSection();
            ms.ItemsList = ItemsList.Where(item => item.Coordinate.X >= i * splitwidth && item.Coordinate.X <= i * splitwidth + splitwidth).ToList();
            for (int cy = 0; cy < Items.Count; cy++)
            {
                ms.Items.Add(cy, new Dictionary<int, Item>());
                for (int cx = 0; cx <= splitwidth; cx++)
                {
                    var vi = Items[cy][i * splitwidth + cx];
                    ms.Items[cy].Add(i * splitwidth + cx, vi);
                    if (vi.ItemType == '@')
                        ms.Robot = vi;
                    if (vi.ItemType == 'S')
                        ms.Shelter = vi;
                }
            }
            Sections.Add(ms);
        }
    }
}

public class Coordinate
{
    public int X { get; set; }
    public int Y { get; set; }

    public List<Coordinate> Adjacent()
    {
        List<Coordinate> ret =
        [
            new Coordinate { Y = Y - 1, X = X },
                new Coordinate { Y = Y, X = X - 1 },
                new Coordinate { Y = Y, X = X + 1 },
                new Coordinate { Y = Y + 1, X = X },
        ];

        return ret;
    }
}

public class Item
{
    public int Id { get; set; }
    public Coordinate Coordinate { get; set; }
    public char ItemType { get; set; }
}
