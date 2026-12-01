var input = File.ReadAllLines("input.txt");
long ret1 = 0;
long ret2 = 0;

var ol = input.Select(k => (k, input.Count(j => j == k))).Distinct().OrderByDescending(kvp=>kvp.Item2).Take(3).ToList();
var ol2 = input.Select(k => (k, input.Count(j => j == k))).Distinct().OrderBy(kvp=>kvp.Item2).Take(3).ToList();

ret1 = (long.Parse(ol[0].k)) * (long.Parse(ol[1].k)) * (long.Parse(ol[2].k));
ret2 = (long.Parse(ol2[0].k)) * (long.Parse(ol2[1].k)) * (long.Parse(ol2[2].k));

Console.WriteLine(ret1);
Console.WriteLine(ret2);
Console.ReadLine();