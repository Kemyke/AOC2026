using System.Reflection.Metadata.Ecma335;
using System.Text;

static Dictionary<long, Dictionary<long, Item>> ParseInput(List<string> input)
{
    long on = 0;
    var ret = new Dictionary<long, Dictionary<long, Item>>();
    var c = input[0].Length;
    Coordinate.MaxX = c;
    Coordinate.MaxY = input.Count;

    for (int i = 0; i < input.Count; i++)
    {
        ret.Add(i, new Dictionary<long, Item>());
        for (int j = 0; j < c; j++)
        {
            var item = new Item { Coordinate = new Coordinate { X = j, Y = i }, ItemType = input[i][j] };
            if (item.ItemType == '#')
                on++;
            ret[i].Add(j, item);
        }
    }

    Coordinate.ObsturcionNo = on;
    return ret;
}

static void VisualizeMap(Dictionary<long, Dictionary<long, Item>> map, string m = "")
{
    StringBuilder sb = new StringBuilder();

    for (int y = 0; y < map.Count; y++)
        sb.AppendLine(string.Join("", map[y].Select(k => k.Value.ItemType)));

    File.AppendAllText("out.txt", m);
    File.AppendAllText("out.txt", Environment.NewLine);
    File.AppendAllText("out.txt", sb.ToString());
    File.AppendAllText("out.txt", Environment.NewLine);
}

static long MapValue(Dictionary<long, Dictionary<long, Item>> map)
{
    long ret = 0;
    for (int y = 0; y < Coordinate.MaxY; y++)
    {
        for (int x = 0; x < Coordinate.MaxX; x++)
        {
            if (map[y][x].ItemType != '.' && map[y][x].ItemType != '#')
            {
                var v = map[y][x].Value();
                long posFactor = 1 + (x * 1000) + (y);
                ret += posFactor * v;
            }
        }
    }
    return ret;
}

static bool? OneCircle(long startX, long startY)
{
    long step = 0;
    long currX = startX;
    long currY = startY;
    var dir = 'r';

    if (Coordinate.Map[currY][currX].ItemType == '|' || Coordinate.Map[currY][currX].ItemType == '7')
    {
        dir = 'd';
    }
    else if (Coordinate.Map[currY][currX].ItemType == 'J')
    {
        dir = 'l';
    }

    do
    {
        if (dir == 'r')
            currX++;
        if (dir == 'l')
            currX--;
        if (dir == 'u')
            currY--;
        if (dir == 'd')
            currY++;

        var item = Coordinate.Map[currY][currX];
        if (item.ItemType == '.')
            return null;
        if (item.ItemType == 'F')
        {
            if (dir == 'u')
                dir = 'r';
            if (dir == 'l')
                dir = 'd';
        }
        if (item.ItemType == '7')
        {
            if (dir == 'u')
                dir = 'l';
            if (dir == 'r')
                dir = 'd';
        }
        if (item.ItemType == 'L')
        {
            if (dir == 'd')
                dir = 'r';
            if (dir == 'l')
                dir = 'u';
        }
        if (item.ItemType == 'J')
        {
            if (dir == 'd')
                dir = 'l';
            if (dir == 'r')
                dir = 'u';
        }
        step++;
    }
    while (currX != startX || currY != startY);


    return step == (Coordinate.MaxX * Coordinate.MaxY) - Coordinate.ObsturcionNo;
}

static bool CheckItem(int y, int x)
{
    while(Coordinate.Map[y][x].ItemType != '.')
    {
        x = x < Coordinate.MaxX - 1 ? x + 1 : 0;

        if (x == 0)
            y = y < Coordinate.MaxY - 1 ? y + 1 : 0;
    }

    var nx = x < Coordinate.MaxX - 1 ? x + 1 : 0;
    int ny;
    if (nx == 0)
        ny = y < Coordinate.MaxY - 1 ? y + 1 : 0;
    else
    {

        ny = y;
    }

    var r = Coordinate.Map[y][x].Coordinate.PossibleItems();
    if (!r.Any())
    {
        return false;
    }
    
    foreach (var pr in r)
    {
        Coordinate.Map[y][x].ItemType = pr;
        var oc = OneCircle(x, y);
        if(oc.HasValue && oc.Value)
        {
            return true;
        }
        else if (oc == null)
        {
            var rr = CheckItem(ny, nx);
            if (rr)
            {
                VisualizeMap(Coordinate.Map, "jo");
                return true;
            }
        }
        else
        {
            VisualizeMap(Coordinate.Map, "szar");
            Coordinate.Map[y][x].ItemType = '.';
            return false;
        }
    }
    Coordinate.Map[y][x].ItemType = '.';
    return false;
}

var input = File.ReadAllLines("input.txt").ToList();
Coordinate.Map = ParseInput(input);

long ret1 = 0;
long ret2 = 0;
bool foundNew = true;

File.Delete("out.txt");
//VisualizeMap(Coordinate.Map);

while (foundNew)
{
    foundNew = false;
    for (int y = 0; y < Coordinate.MaxY; y++)
    {
        for (int x = 0; x < Coordinate.MaxX; x++)
        {
            if (Coordinate.Map[y][x].ItemType == '.')
            {
                var r = Coordinate.Map[y][x].Coordinate.FillFixTraces();
                foundNew |= r;
            }
        }
    }
}

//VisualizeMap(Coordinate.Map);
ret1 = MapValue(Coordinate.Map);

//var thread = new Thread(() =>
//{
    var bb = CheckItem(0, 0);
    ret2 = MapValue(Coordinate.Map);
    Console.WriteLine(ret2);
//}, 128 * 1024 * 1024);


//VisualizeMap(Coordinate.Map);

Console.WriteLine(ret1);

//thread.Start();
//thread.Join();

public class Coordinate
{
    public static long ObsturcionNo { get; set; }
    public static long MaxX { get; set; }
    public static long MaxY { get; set; }
    public static Dictionary<long, Dictionary<long, Item>> Map { get; set; }

    public long X { get; set; }
    public long Y { get; set; }

    public Item Up()
    {
        if (Y > 0)
            return Map[Y - 1][X];
        return null;
    }


    public Item Down()
    {
        if (Y < MaxY - 1)
            return Map[Y + 1][X];
        return null;
    }

    public Item Left()
    {
        if (X > 0)
            return Map[Y][X - 1];
        return null;
    }


    public Item Right()
    {
        if (X < MaxX - 1)
            return Map[Y][X + 1];
        return null;
    }

    public List<char> PossibleItems()
    {
        List<char> ret = new List<char> { '|', '-', 'J', 'L', '7', 'F' };
        var up = Up();
        var down = Down();
        var left = Left();
        var right = Right();

        var uc = up == null ? false : up.DownNeighborConnect();
        var dc = down == null ? false : down.UpNeighborConnect();
        var lc = left == null ? false : left.RightNeighborConnect();
        var rc = right == null ? false : right.LeftNeighborConnect();

        if (!uc)
        {
            ret.Remove('|');
            ret.Remove('J');
            ret.Remove('L');

        }
        else if (up != null && up.ItemType != '.')
        {
            ret.Remove('-');
            ret.Remove('7');
            ret.Remove('F');
        }

        if (!dc)
        {
            ret.Remove('|');
            ret.Remove('7');
            ret.Remove('F');

        }
        else if (down != null && down.ItemType != '.')
        {
            ret.Remove('-');
            ret.Remove('J');
            ret.Remove('L');
        }

        if (!lc)
        {
            ret.Remove('-');
            ret.Remove('7');
            ret.Remove('J');

        }
        else if (left != null && left.ItemType != '.')
        {
            ret.Remove('|');
            ret.Remove('L');
            ret.Remove('F');
        }

        if (!rc)
        {
            ret.Remove('-');
            ret.Remove('L');
            ret.Remove('F');

        }
        else if (right != null && right.ItemType != '.')
        {
            ret.Remove('|');
            ret.Remove('J');
            ret.Remove('7');
        }
        return ret;
    }

    public bool FillFixTraces()
    {
        var up = Up();
        var down = Down();
        var left = Left();
        var right = Right();

        var uc = up == null ? false : up.DownNeighborConnect();
        var dc = down == null ? false : down.UpNeighborConnect();
        var lc = left == null ? false : left.RightNeighborConnect();
        var rc = right == null ? false : right.LeftNeighborConnect();

        var numMaybe = ((up != null && up.ItemType == '.') ? 1 : 0) +
                       ((down != null && down.ItemType == '.') ? 1 : 0) +
                       ((left != null && left.ItemType == '.') ? 1 : 0) +
                       ((right != null && right.ItemType == '.') ? 1 : 0);

        var pc = (uc ? 1 : 0) + (dc ? 1 : 0) + (lc ? 1 : 0) + (rc ? 1 : 0);
        if (pc == 2 || pc - numMaybe == 2)
        {
            if(pc > 2)
            {
                if (up != null && up.ItemType == '.')
                    uc = false;
                if (down != null && down.ItemType == '.')
                    dc = false;
                if (left != null && left.ItemType == '.')
                    lc = false;
                if (right != null && right.ItemType == '.')
                    rc = false;
            }


            if (uc && dc)
                Map[Y][X].ItemType = '|';
            if (lc && rc)
                Map[Y][X].ItemType = '-';
            if (uc && lc)
                Map[Y][X].ItemType = 'J';
            if (uc && rc)
                Map[Y][X].ItemType = 'L';
            if (dc && lc)
                Map[Y][X].ItemType = '7';
            if (dc && rc)
                Map[Y][X].ItemType = 'F';
            return true;
        }
        return false;
    }
}

public class Item
{
    public Coordinate Coordinate { get; set; }
    public char ItemType { get; set; }

    public long Value()
    {
        if (ItemType == '|')
            return 2;
        if (ItemType == '-')
            return 3;
        if (ItemType == 'F')
            return 5;
        if (ItemType == '7')
            return 7;
        if (ItemType == 'L')
            return 11;
        if (ItemType == 'J')
            return 13;

        throw new Exception();

    }

    public bool UpNeighborConnect()
    {
        if (ItemType == '#')
            return false;
        if (ItemType == '|')
            return true;
        if (ItemType == '-')
            return false;
        if (ItemType == 'F')
            return false;
        if (ItemType == '7')
            return false;
        if (ItemType == 'L')
            return true;
        if (ItemType == 'J')
            return true;

        return true;
    }

    public bool DownNeighborConnect()
    {
        if (ItemType == '#')
            return false;
        if (ItemType == '|')
            return true;
        if (ItemType == '-')
            return false;
        if (ItemType == 'F')
            return true;
        if (ItemType == '7')
            return true;
        if (ItemType == 'L')
            return false;
        if (ItemType == 'J')
            return false;

        return true;
    }

    public bool LeftNeighborConnect()
    {
        if (ItemType == '#')
            return false;
        if (ItemType == '|')
            return false;
        if (ItemType == '-')
            return true;
        if (ItemType == 'F')
            return false;
        if (ItemType == '7')
            return true;
        if (ItemType == 'L')
            return false;
        if (ItemType == 'J')
            return true;

        return true;
    }

    public bool RightNeighborConnect()
    {
        if (ItemType == '#')
            return false;
        if (ItemType == '|')
            return false;
        if (ItemType == '-')
            return true;
        if (ItemType == 'F')
            return true;
        if (ItemType == '7')
            return false;
        if (ItemType == 'L')
            return true;
        if (ItemType == 'J')
            return false;

        return true;
    }
}
