using System.Security.Cryptography;

string Append(string v, char t)
{
    var ret = v + t;
    if (ret.Length > 4)
        return v;
    return ret;
}

string Multiply(string v, char t)
{
    var ret = (long.Parse(v) * long.Parse(t.ToString())).ToString();
    if (ret.Length > 4)
        return v;
    return ret;
}

string Divide(string v, char t)
{
    return (long.Parse(v) / long.Parse(t.ToString())).ToString();
}

string Transform(string v, char t, char t2)
{
    return v.Replace(t, t2);
}

string Oct(string v)
{
   var ret =  Convert.ToString(long.Parse(v), 8);
    if (ret.Length > 4)
        return v;
    return ret;
}

string Bksp(string v)
{
    if (v.Length == 1)
        return "0";
    return v.Substring(0, v.Length - 1);
}

string DoRule(string v, string rule)
{
    if (rule == "oct")
        return Oct(v);
    if(rule == "bksp")
        return Bksp(v);
    if (rule.StartsWith('*'))
        return Multiply(v, rule[1]);
    if(rule.StartsWith('/'))
        return Divide(v, rule[1]);
    if(rule.Length == 1)
        return Append(v, rule[0]);
    var rs = rule.Split("->");
    return Transform(v, rs[0][0], rs[1][0]);
}

var input = File.ReadAllText("input.txt");
List<string> rules = input.Split(' ').Select(s => s.Trim('[').Trim(']')).ToList();

long ret1 = 0;
long ret2 = 0;

HashSet<long> vals = new HashSet<long> { 0 };
HashSet<string> newvals = new HashSet<string> { "0" };

string c = "0";
//for(int i = 0; i < 3; i++)
while(true)
{
    if (newvals.Count == 0)
        break;
    var nvs = newvals.ToList();
    newvals.Clear();
    foreach (var v in nvs)
    {
        foreach(var r  in rules)
        {
            var nv = DoRule(v, r);
            var lnv = long.Parse(nv);
            if (!vals.Contains(lnv))
            {
                newvals.Add(nv);
                vals.Add(lnv);
            }
        }
    }
}

ret2 = vals.Sum();

Console.WriteLine(ret1);
Console.WriteLine(ret2);
Console.ReadLine();