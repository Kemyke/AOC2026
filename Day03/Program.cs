var input = File.ReadAllLines("input.txt");

long ret1 = 0;
long ret2 = 0;

for (int y = 0; y < input.Length - 1; y++)
{
    var idxs = input[y].Select((c, i) => (c, i)).Where(t => t.c == '#').Select(t => t.i).ToList();
    for (int x = 0; x < idxs.Count - 1; x++)
    {
        var vx = idxs[x];
        for (int xx = x + 1; xx < idxs.Count; xx++)
        {
            var vxx = idxs[xx];
            if (input.Length > y + vxx - vx)
            {
                if (input[y + vxx - vx][vx] == '#' && input[y + vxx - vx][vxx] == '#')
                {
                    ret1++;
                    ret2++;
                }
            }
        }
    }
}

for (int y = 0; y < input.Length - 1; y++)
{
    var idxs = input[y].Select((c, i) => (c, i)).Where(t => t.c == '#').Select(t => t.i).ToList();
    for (int x = 0; x < idxs.Count; x++)
    {
        var vx = idxs[x];
        for (var yy = y + 1; yy < input.Length; yy++)
        {
           var secidxs = input[yy].Select((c, i) => (c, i)).Where(t => t.i > vx && t.c == '#').Select(t => t.i).ToList();
            foreach (var sx in secidxs)
            {
                if(yy + sx - vx < input.Length && y + sx - vx < input.Length && sx - (yy - y) < input[0].Length && vx - (yy - y) < input[0].Length && vx - (yy - y) >= 0 && sx - (yy - y) >= 0)
                if (input[yy + sx - vx][sx - (yy - y)] == '#' && input[y + sx - vx][vx - (yy - y)] == '#' )
                {
                    ret2++;
                }
            }
        }
    }
}

Console.WriteLine(ret1);
Console.WriteLine(ret2);
Console.ReadLine();