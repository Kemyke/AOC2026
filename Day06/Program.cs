using System.Xml.Schema;
using System.Xml.XPath;

var input = File.ReadAllLines("input.txt");

long ret1 = 0;
long ret2 = 0;

Dictionary<long, Light> lights = new Dictionary<long, Light>();

foreach(var line in input)
{
    var ls = line.Split('-');
    var id = long.Parse(ls[0]);
    var links = ls[1].Split(',').Select(s => long.Parse(s)).ToList();

    if(!lights.ContainsKey(id))
    {
        lights[id] = new Light { Id = id };
    }
    foreach(var l in links)
    {
        if (!lights.ContainsKey(l))
        {
            lights[l] = new Light { Id = l };
        }
        lights[id].Links.Add(l);
        lights[l].Links.Add(id);
    }
}

var corner = lights.Where(l => l.Value.Links.Count == 2).Skip(3).First();
corner.Value.X = 0;
corner.Value.Y = 0;

long maxx = 0;
long x = 1;
long y = 0;
var currL = lights[corner.Value.Links.First()];
while(currL.Links.Count != 2)
{
    currL.X = x;
    currL.Y = y;

    currL = lights[currL.Links.Single(l => lights[l].Links.Count <= 3 && lights[l].X == null)];
    x++;
}
currL.X = x;
currL.Y = y;

maxx = x;

currL = lights[currL.Links.Single(l => lights[l].X == null)];
y++;
while (currL.Links.Count != 2)
{
    currL.X = x;
    currL.Y = y;

    currL = lights[currL.Links.Single(l => lights[l].Links.Count <= 3 && lights[l].X == null)];
    y++;
}
currL.X = x;
currL.Y = y;

currL = lights[currL.Links.Single(l => lights[l].X == null)];
x--;
while (currL.Links.Count != 2)
{
    currL.X = x;
    currL.Y = y;

    currL = lights[currL.Links.Single(l => lights[l].Links.Count <= 3 && lights[l].X == null)];
    x--;
}

currL.X = x;
currL.Y = y;

currL = lights[currL.Links.Single(l => lights[l].X == null)];
y--;
while (y != 1)
{
    currL.X = x;
    currL.Y = y;
    currL = lights[currL.Links.Single(l => lights[l].Links.Count <= 3 && lights[l].X == null)];
    y--;
}
currL.X = x;
currL.Y = y;


for(int ny = 1; ny < maxx;  ny++)
{
    for(int nx = 1; nx < maxx; nx++)
    {
        var n1 = lights.Values.Single(l => l.X == nx - 1 && l.Y == ny);
        var n2 = lights.Values.Single(l => l.X == nx && l.Y == ny - 1);
        var nl = lights.Single(l => l.Value.X == null && l.Value.Links.Contains(n1.Id) && l.Value.Links.Contains(n2.Id));

        nl.Value.X = nx;
        nl.Value.Y = ny;
    }
}


ret1 = lights.Single(l => l.Value.X == maxx / 2 && l.Value.Y == maxx / 2).Value.Id;

Console.WriteLine("L1: " + lights[1].X + " " + lights[1].Y);
Console.WriteLine("L2: " + lights[2].X + " " + lights[2].Y);
Console.WriteLine("L3: " + lights[3].X + " " + lights[3].Y);

Console.WriteLine(ret1);
Console.WriteLine(ret2);
Console.ReadLine();

class Light
{
    public long Id { get; set; }
    public long? X { get; set; }
    public long? Y { get; set; }

    public List<long> Links { get; set; } = new List<long>();
}