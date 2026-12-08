using System.Drawing;
using System.Text.RegularExpressions;

Regex numRegex = new(@"-?\d+");

var wholeStringInput = new StringInputProvider("Input.txt").ToList();

var shovel = GetInstruction("SHOVEL", "");

Console.WriteLine($"Part 1: {shovel.Position}");

Instruction GetInstruction(string name, string caller)
{
    var line = GetLineForName(name, caller);

    if (!line.StartsWith(name))
    {
        //instruction got swapped, so update the name so the caller will be correct
        name = line[..(line.IndexOf(" ") + 1)];
    }

    if (line.Contains("at"))
    {
        var coords = numRegex.Matches(line).Select(w => int.Parse(w.Value)).ToArray();

        if (coords.Length != 2) throw new Exception();

        return new ExactInstruction(name, coords[0], coords[1]);
    }
    else if (line.Contains("from"))
    {
        var coords = numRegex.Matches(line).Select(w => int.Parse(w.Value)).ToArray();

        if (coords.Length != 2) throw new Exception();

        var anchorName = line[(line.LastIndexOf(" ") + 1)..];

        return new OffsetInstruction(name, coords[0], coords[1], GetInstruction(anchorName, name));
    }
    else if (line.Contains("between"))
    {
        var anchorName1 = line[(line.LastIndexOf("between ") + 8)..(line.LastIndexOf(" and "))];
        var anchorName2 = line[(line.LastIndexOf(" ") + 1)..];

        return new SpanInstruction(name, GetInstruction(anchorName1, name), GetInstruction(anchorName2, name));
    }
    else throw new Exception();
}

string GetLineForName(string name, string caller)
{
    var startWithKey = $"{name} is ";
    var countExact = wholeStringInput.Count(w => w.StartsWith(startWithKey));
    if (countExact == 1)
    {
        return wholeStringInput.First(w => w.StartsWith(startWithKey));
    }
    else
    {
        throw new Exception();
    }
}


abstract record Instruction(string Name)
{
    abstract public Point Position { get; }
}

record ExactInstruction(string Name, int x, int y) : Instruction(Name)
{
    public override Point Position => new Point(x, y);
}

record SpanInstruction(string Name, Instruction Ref1, Instruction Ref2) : Instruction(Name)
{
    public override Point Position => new Point((Ref1.Position.X + Ref2.Position.X) / 2, (Ref1.Position.Y + Ref2.Position.Y) / 2);
}

record OffsetInstruction(string Name, int offsetX, int offsetY, Instruction Ref) : Instruction(Name)
{
    public override Point Position => new Point(Ref.Position.X + offsetX, Ref.Position.Y + offsetY);
}