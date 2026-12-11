List<Range> ConsolidateRanges(List<Range> ranges)
{
    var sorted = ranges.OrderBy(r => r.Start).ToList();

    if (sorted.Count == 0)
        return new List<Range>();

    var result = new List<Range>();

    var currentStart = sorted[0].Start;
    var currentEnd = sorted[0].End;

    foreach (var range in sorted.Skip(1))
    {
        if (range.Start <= currentEnd + 1)
        {
            currentEnd = Math.Max(currentEnd, range.End);
        }
        else
        {
            result.Add(new Range(currentStart, currentEnd));
            currentStart = range.Start;
            currentEnd = range.End;
        }
    }

    result.Add(new Range(currentStart, currentEnd));

    return result;
}

long RangeLength(Range range)
{
    return range.End - range.Start + 1;
}

var input = File.ReadAllLines("input.txt");

long ret1 = 2026;
long ret2 = 0;

List<Rule> rules = new List<Rule>();

foreach (var line in input)
{
    var l = line.Replace("acc = ", "");
    long o;
    char op;
    long? co = null;
    char? cop = null;
    if (l.Contains(" if "))
    {
        var sc = l.Split(" if ");
        if (sc[1].Contains(">"))
        {
            co = long.Parse(sc[1].Split(" > ")[1]);
            cop = '>';
        }
        else
        {
            cop = '<';
            co = long.Parse(sc[1].Split(" < ")[1]);
        }
        l = sc[0];
    }

    if (l.Contains(" + "))
    {
        op = '+';
        o = long.Parse(l.Split(" + ")[1]);
    }
    else
    {
        op = '-';
        o = long.Parse(l.Split(" - ")[0]);
    }
    rules.Add(new Rule { Operand = o, Operator = op, ConditionOperator = cop, ConditionValue = co });
}

foreach (var rule in rules)
{
    ret1 = rule.Eval(ret1);
}
Console.WriteLine(ret1);


var possValues = new List<Range> { new Range(2026, 2026) };

Console.WriteLine("Rules: " + rules.Count);
foreach (var rule in rules.Reverse<Rule>())
{
    var pvs = new List<Range>();
    foreach (var range in possValues)
        pvs.AddRange(rule.EvalBackwards(range));

    possValues = ConsolidateRanges(pvs);
}
ret2 = possValues.Sum(t => RangeLength(t));

Console.WriteLine(ret2);
Console.ReadLine();

public record Range(long Start, long End);

class Rule
{
    public char Operator { get; set; }
    public long Operand { get; set; }
    public char? ConditionOperator { get; set; }
    public long? ConditionValue { get; set; }

    public long Eval(long acc)
    {
        if (ConditionOperator != null)
        {
            if (ConditionOperator == '>' && acc <= ConditionValue)
                return acc;
            if (ConditionOperator == '<' && acc >= ConditionValue)
                return acc;
        }

        if (Operator == '+')
            return acc + Operand;
        else
            return Operand - acc;
    }

    public HashSet<long> EvalBackwards(long result)
    {
        var ret = new HashSet<long>();
        if (ConditionOperator != null)
        {
            if (ConditionOperator == null || (ConditionOperator == '>' && result <= ConditionValue) || (ConditionOperator == '<' && result >= ConditionValue))
                ret.Add(result);
        }

        if (Operator == '+')
        {
            var pv = result - Operand;
            if (ConditionOperator == null || (ConditionOperator == '>' && pv > ConditionValue) || (ConditionOperator == '<' && pv < ConditionValue))
                ret.Add(pv);
        }
        else
        {
            var pv = Operand - result;
            if (ConditionOperator == null || (ConditionOperator == '>' && pv > ConditionValue) || (ConditionOperator == '<' && pv < ConditionValue))
                ret.Add(pv);
        }
        return ret;
    }

    public HashSet<Range> EvalBackwards(Range range)
    {
        var ret = new HashSet<Range>();
        if (ConditionOperator == null)
        {
            if (Operator == '+')
            {
                ret.Add(new Range(range.Start - Operand, range.End - Operand));
            }
            else
            {
                ret.Add(new Range(Operand - range.End, Operand - range.Start));
            }
            return ret;
        }


        if (ConditionOperator == '>')
        {
            if (range.End <= ConditionValue)
            {
                ret.Add(range);
            }
            else if (ConditionValue.Value < range.End)
            {
                ret.Add(new Range(range.Start, ConditionValue.Value));
            }
        }
        else if (ConditionOperator == '<')
        {
            if (range.Start >= ConditionValue)
            {
                ret.Add(range);
            }
            else if (range.End > ConditionValue.Value)
            {
                ret.Add(new Range(ConditionValue.Value, range.End));
            }
        }

        Range pv;

        if (Operator == '+')
        {
            pv = new Range(range.Start - Operand, range.End - Operand);

        }
        else
        {
            pv = new Range(Operand - range.End, Operand - range.Start);
        }

        if (ConditionOperator == '>')
        {
            if (pv.Start > ConditionValue)
            {
                ret.Add(pv);
            }
            else if (pv.End > ConditionValue.Value)
            {
                ret.Add(new Range(ConditionValue.Value + 1, pv.End));
            }
        }
        else if (ConditionOperator == '<')
        {
            if (pv.End < ConditionValue)
            {
                ret.Add(pv);
            }
            else if (ConditionValue.Value < pv.End)
            {
                ret.Add(new Range(pv.Start, ConditionValue.Value - 1));
            }
        }

        return ret;
    }
}