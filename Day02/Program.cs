var input = "roggyrgyoyvyyrvyrgovrrvrgorgvrrygroyyorvgryggvrygoryoyygovrorvrvgrorgygyrvryoroorryryrgrrorvrrgrgrrvrrvgvggryoyoyvyrvrrroyrrgvorvyrrvgyggroggrrrrgyrgvgvvgvrrvrgryoogrvrrryvvgyrryorrvygrrrrrrryrorrgvoyoyyygvrrrgoyyrrrgygvoogyrvrrrygrgrooovogrryrggrvvrygygvrgrggggryrrrorygvyyrrgrrrgvyyoryvorvrgryrrrryyvrorrggryyyvrrrgovyvoogvgyorroyrvyyyvgyygorryoygrogrrrvgrvgvygovyygrvrrrrvgyyvgooryrrrryyroyorrrooogyyrrgogyvgygvoogrrvoygvvyrgvoororrvgroooovgoogrroggvvroryyyoyoyvyvvyrrvyggvoygyygoygvryyyvgyvrrgyggrryovryvyrrrrrorvrgrggvgyygogyrovrvogrvorgryrrvvgvgrvygrgyrrrvroyvovoggrgvrvrrgryrryrrggggrgvrgvyyogoygrrrygoryrvyrrryorrrrovgvrrryrorvgyygrvvggyvvygyvyyyggrvryyoorrrgvryrrvgrgvgyoryoryrogvrvyorgoggryoryrryyvrggrygvygooryggogyyggygggrrrrrvyrrgrgorgyvoryrrgrorooogrgvyrgyorvvgyoogrorrryrovogoovoogyggrgvgyygvrrvgrooygrggoovvyvrrgorrgorgryrygrrgvryrvrvrrvvrgvyrrorrorvgroorgryrrrrgvgygrrgoyggooryyrgggyoorovrygrrovgrygyoyo";
var pattern = "roygbv";
var pos = 0;

long ret1 = 0;
long ret2 = 0;

foreach (var ch in input)
{
    var n = pattern.IndexOf(ch);
    if (n > pos)
        ret1 += (n - pos);
    else
        ret1 += (n - pos ) + 6;
    pos = n;
}

var rs = input.Count(ch => ch == 'r') ;
var vs = input.Count(ch => ch == 'v') - 1;
var bs = input.Count(ch => ch == 'b') - 1;
var gs = input.Count(ch => ch == 'g') - 1;
var ys = input.Count(ch => ch == 'y') - 1;
var os = input.Count(ch => ch == 'o') - 1;

ret2 = 6 * rs + 5 + 6 * vs + 5 + 6 * bs + 5 + 6 * gs + 5 + 6 * ys + 5 + 6 * os;

Console.WriteLine(ret1);
Console.WriteLine(ret2);
Console.ReadLine();