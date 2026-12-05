var btns = new StringInputProvider("Input.txt").First().Split(["[", "]", " "], StringSplitOptions.RemoveEmptyEntries);

var funcs = btns.Select(CreateFunc).ToList();

HashSet<string> allEndStates = ["0"];

RecursiveSearch("", 0, 3);

var distinctValues = allEndStates.Select(long.Parse).ToHashSet();

Console.WriteLine($"Part 1: {distinctValues.Sum()}");

allEndStates.Clear();

RecursiveSearch("", 0, int.MaxValue);

distinctValues = allEndStates.Select(long.Parse).ToHashSet();

Console.WriteLine($"Part 2: {distinctValues.Sum()}");

Func<string, string> CreateFunc(string input)
{
    return input switch
    {
        "bksp" => Backspace,
        "oct" => ToOct,
        var s when s.Contains("->") => current => Replace(s[0], s[3], current),
        var s when s[0] == '*' => current => Multiply(s[1] - '0', current),
        var s when s[0] == '/' => current => Divide(s[1] - '0', current),
        { Length: 1 } => current => Insert(input[0], current),
        _ => throw new Exception()
    };
}

void RecursiveSearch(string current, int depth, int maxDepth)
{
    if (depth >= maxDepth)
        return;
    
    foreach (var func in funcs)
    {
        var newCurrent = func(current);
        if (allEndStates.Add(newCurrent) || maxDepth < int.MaxValue)
        {
            RecursiveSearch(newCurrent, depth + 1, maxDepth);
        }
    }
}

static string Insert(char btn, string current)
{
    if (current.Length == 4)
        return current;

    return current + btn;
}

static string Multiply(long factor, string current)
{
    long value = current.Length == 0 ? 0 : long.Parse(current);

    long result = value * factor;

    var resultStr = result.ToString();

    if (resultStr.Length > 4)
        return current;

    return resultStr;
}

static string Divide(long devisor, string current)
{
    long value = current.Length == 0 ? 0 : long.Parse(current);

    long result = value / devisor;

    return result.ToString();
}

static string Replace(char from, char to, string current)
{
    if (current.Length == 0) 
        current = "0";
    var newCurrent = current.Replace(from, to);

    return newCurrent;
}

static string ToOct(string current)
{
    long value = current.Length == 0 ? 0 : long.Parse(current);

    var oct = Convert.ToString(value, 8);

    if (oct.Length > 4)
        return current;

    return oct;
}

static string Backspace(string current)
{
    return current.Length > 1 ? current[0..^1] : "0";
}