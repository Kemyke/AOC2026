using System.Text;

bool Match(string pattern, string barcode)
{
    for(int i = 0; i < barcode.Length; i++)
    {
        if (barcode[i] == '?')
            continue;
        if (pattern[i % pattern.Length] != barcode[i])
            return false;
    }
    return true;
}

bool Match2(string pattern, string barcode)
{
    for (int i = 0; i < barcode.Length; i++)
    {
        if (barcode[i] == '?' || pattern[i % pattern.Length] == '?')
            continue;
        if (pattern[i % pattern.Length] != barcode[i])
            return false;
    }
    return true;
}

var input = File.ReadAllLines("input.txt").ToList();
long ret1 = 0;
long ret2 = 0;

foreach (var line in input)
{
    var minV = 0;
    var g = line.Where(c => c != '?').Distinct();
    var min = g.Count();
    bool found = false;

    if (min == 0 || min == 1)
    {
        minV = 1;
        found = true;
    }
    else
    {
        for (int i = min; i <= line.Length; i++)
        {
            List<string> list = new List<string> { "" };

            foreach (var cc in line.Take(i))
            {
                if (cc == '?')
                {
                    List<string> newlist = new List<string>();

                    foreach (var pc in g)
                    {
                        newlist.AddRange(list.Select(s => s + pc));
                    }
                    list = newlist;
                }
                else
                    list = list.Select(s => s + cc).ToList();
            }

            if (list.Any(p => Match(p, line)))
            {
                minV = i;
                found = true;
                break;
            }
        }
    }
    if (!found)
    {

    }
    ret1 += minV;
}

var line2 = string.Concat(input);
for (int i = 1; i < line2.Length; i++)
{
    if(i == 16)
    {

    }
    if (Match2(string.Concat(line2.Take(i)), line2))
        Console.WriteLine(i);
}

Console.WriteLine(ret1);
//Console.WriteLine(ret2);
Console.ReadLine();