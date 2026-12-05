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
    if (input == "bksp")
        return Backspace;
    else if (input == "oct")
        return ToOct;
    else if (input.Contains("->")) {
        var parts = input.Split(["->", " "], StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length != 2)
            throw new Exception();

        return current => Replace(parts[0], parts[1], current);
    }
    else if (input.Contains("*"))
    {
        if (input.Length != 2) throw new Exception();

        var digit = input[1] - '0';

        return current => Multiply(digit, current);
    }
    else if (input.Contains("/"))
    {
        if (input.Length != 2) throw new Exception();

        var digit = input[1] - '0';

        return current => Divide(digit, current);
    }
    else if (input.Length == 1) 
        return current => Insert(input, current);
    else throw new Exception();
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

static string Insert(string btn, string current)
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

static string Replace(string from, string to, string current)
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