using MathNet.Numerics.LinearAlgebra.Double;

void AddEquation(List<string> variables, List<(string, long)> cs, long result, List<double[]> rows, List<double> results)
{
    var row = new double[variables.Count];

    foreach (var (v, c) in cs)
        row[variables.IndexOf(v)] = c;

    rows.Add(row);
    results.Add(result);
}

var input = File.ReadAllLines("input.txt");

string ret1;

List<Location> known = new List<Location>();
List<Location> unknown = new List<Location>();

foreach(var line in input)
{
    var ss = line.Split(" ");

    if (line.Contains(" at "))
    {
        var ls = ss[3].Split(",");
        var l = new Location
        {
            Id = ss[0],
            X = long.Parse(ls[0]),
            Y = long.Parse(ls[1]),
        };
        known.Add(l);
    }
    else if (line.Contains(" from "))
    {
        var ls = ss[2].Split(",");
        var l = new Location
        {
            Id = ss[0],
            RelativeId = ss[4],
            RelativeX = long.Parse(ls[0]),
            RelativeY = long.Parse(ls[1]),
        };
        unknown.Add(l);

        
        //var l2 = new Location
        //{
        //    Id = ss[4],
        //    RelativeId = ss[0],
        //    RelativeX = -1 * long.Parse(ls[0]),
        //    RelativeY = -1 * long.Parse(ls[1]),
        //};
        //unknown.Add(l2);
    }
    else if (line.Contains(" between "))
    {
        var l = new Location
        {
            Id = ss[0],
            BetweenId1 = ss[3],
            BetweenId2 = ss[5],
        };
        unknown.Add(l);

        //var l2 = new Location
        //{
        //    Id = ss[3],
        //    TwiceId1 = ss[0],
        //    TwiceId2 = ss[5],
        //};
        //var l3 = new Location
        //{
        //    Id = ss[5],
        //    TwiceId1 = ss[0],
        //    TwiceId2 = ss[3],
        //};
        //unknown.Add(l2);
        //unknown.Add(l3);
    }
    else
    {
        throw new Exception("WTF");
    }
}

var goal = unknown.Single(l => l.Id == "SHOVEL");
while(goal.X == null)
{
    //var akl = unknown.Where(ul => known.Any(kl => kl.Id == ul.Id)).ToList();
    //foreach(var ak in akl)
    //{
    //    var ll = known.First(l => l.Id == ak.Id);
    //    ak.X = ll.X; 
    //    ak.Y = ll.Y;
    //    unknown.Remove(ak);
    //    known.Add(ak);
    //}

    var uls = unknown.Where(l => known.Any(ll=>ll.Id == l.RelativeId)).ToList();
    
    foreach(var ul in uls)
    {
        var ll = known.First(l => l.Id == ul.RelativeId);
        ul.X = ll.X + ul.RelativeX;
        ul.Y = ll.Y + ul.RelativeY;

        unknown.Remove(ul);
        known.Add(ul);
    }

    var ubs = unknown.Where(l => known.Any(ll => ll.Id == l.BetweenId1) && known.Any(ll => ll.Id == l.BetweenId2)).ToList();
    foreach (var ub in ubs)
    {
        var ub1 = known.First(l => l.Id == ub.BetweenId1);
        var ub2 = known.First(l => l.Id == ub.BetweenId2);

        ub.X = (ub1.X + ub2.X) / 2;
        ub.Y = (ub1.Y + ub2.Y) / 2;

        unknown.Remove(ub);
        known.Add(ub);
    }

    //var uts = unknown.Where(l => known.Any(ll => ll.Id == l.TwiceId1) && known.Any(ll => ll.Id == l.TwiceId2)).ToList();
    //foreach (var ut in uts)
    //{
    //    var ut1 = known.First(l => l.Id == ut.TwiceId1);
    //    var ut2 = known.First(l => l.Id == ut.TwiceId2);

    //    ut.X = ut1.X + (ut1.X - ut2.X);
    //    ut.Y = ut1.Y + (ut1.Y - ut2.Y);

    //    unknown.Remove(ut);
    //    known.Add(ut);
    //}
}

ret1 = goal.X + "," + goal.Y;

Console.WriteLine(ret1);

List<double[]> rows = new List<double[]>();
List<double> results = new List<double>();

var variables = known.Select(l=>l.Id).Union(unknown.Select(l=>l.Id)).Union(unknown.Select(l => l.RelativeId)).Union(unknown.Select(l => l.BetweenId1)).Union(unknown.Select(l => l.BetweenId2)).Distinct().ToList();
variables.Remove("");

foreach(var l in known)
{
    AddEquation(variables, new(){ (l.Id, 1)}, l.Y.Value, rows, results);
}

foreach (var l in unknown)
{
    if(l.RelativeId != "")
    {
        AddEquation(variables, new() { (l.Id, 1), (l.RelativeId, -1) }, l.RelativeY, rows, results);
    }
    else
    {
        AddEquation(variables, new() { (l.Id, 2), (l.BetweenId1, -1), (l.BetweenId2, -1) }, 0, rows, results);
    }
}

var matrix = DenseMatrix.OfRowArrays(rows);
var vector = DenseVector.OfEnumerable(results);
var svd = matrix.Svd(true);

var solution = svd.Solve(vector);
var index = variables.IndexOf("X");
double ret2 = solution[index];

Console.WriteLine(ret2);
Console.ReadLine();

class Location
{
    public string Id { get; set; }
    public long? X { get; set; }
    public long? Y { get; set; }

    public string RelativeId { get; set; } = "";
    public long RelativeX { get; set; }
    public long RelativeY { get; set; }

    public string BetweenId1 { get; set; } = "";
    public string BetweenId2 { get; set; } = "";

    //public string TwiceId1 { get; set; } = "";
    //public string TwiceId2 { get; set; } = "";
}

