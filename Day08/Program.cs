using System.Text;

var seed = "ntrhmspb";
var seed2 = "ntrhmspb";
var pwdStart = 1383;
var pwdLenght = 16;

int i = 0;
while (seed.Length < pwdStart + pwdLenght)
{
    seed += new string(seed.Substring(i, i + 1).Reverse().ToArray());
    i++;
}
var ret1 = seed.Substring(pwdStart - 1, pwdLenght);
Console.WriteLine(ret1);

var pwdStart2 = 100000000000000 + 1383;
i = 0;
long sum = 0;
while (sum < pwdStart2)
{
    sum += i; 
    i++;
}
i--;
long presum = sum - i;
var diff = pwdStart2 - presum - seed2.Length - 1;
var idiff = (int)diff;

var sb = new StringBuilder(seed2, 2 * i);

int j = 0;
while(sb.Length < 2 * i)
{
    sb.Append(sb.ToString(j, j + 1).Reverse().ToArray());
    j++;
}

var ss = new string(sb.ToString(i - 1, i).Reverse().ToArray());

var ret2 = ss.Substring(idiff, pwdLenght);
Console.WriteLine(ret2);
Console.ReadLine();