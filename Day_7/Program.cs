using Microsoft.Z3;
using System.Text.RegularExpressions;

Regex numRegex = new(@"-?\d+");

var wholeStringInput = new StringInputProvider("Input.txt").ToList();

// Use Z3 to build a system of equation and then get both part 1 and part 2 from the same model

var context = new Context();

var factory = new UniqueFactory<string, (RealExpr x, RealExpr y)>(name => (context.MkRealConst(name + "_X"), context.MkRealConst(name + "_Y")));

var solver = context.MkSolver();

foreach (var line in wholeStringInput)
{
    var name = line[0..line.IndexOf(" ")];

    var point = factory.GetOrCreateInstance(name);

    if (line.Contains("at"))
    {
        var coords = numRegex.Matches(line).Select(w => int.Parse(w.Value)).ToArray();

        if (coords.Length != 2) throw new Exception();

        solver.Add(context.MkEq(point.x, context.MkReal(coords[0])));
        solver.Add(context.MkEq(point.y, context.MkReal(coords[1])));
    }
    else if (line.Contains("from"))
    {
        var coords = numRegex.Matches(line).Select(w => int.Parse(w.Value)).ToArray();

        if (coords.Length != 2) throw new Exception();

        var anchorName = line[(line.LastIndexOf(" ") + 1)..];

        var anchorPoint = factory.GetOrCreateInstance(anchorName);

        solver.Add(context.MkEq(point.x, context.MkAdd(anchorPoint.x, context.MkReal(coords[0]))));
        solver.Add(context.MkEq(point.y, context.MkAdd(anchorPoint.y, context.MkReal(coords[1]))));
    }
    else if (line.Contains("between"))
    {
        var anchorName1 = line[(line.LastIndexOf("between ") + 8)..(line.LastIndexOf(" and "))];

        var anchorPoint1 = factory.GetOrCreateInstance(anchorName1);

        var anchorName2 = line[(line.LastIndexOf(" ") + 1)..];

        var anchorPoint2 = factory.GetOrCreateInstance(anchorName2);

        solver.Add(context.MkEq(point.x, context.MkDiv(context.MkAdd(anchorPoint1.x, anchorPoint2.x), context.MkReal(2))));
        solver.Add(context.MkEq(point.y, context.MkDiv(context.MkAdd(anchorPoint1.y, anchorPoint2.y), context.MkReal(2))));
    }
    else throw new Exception();
}

var is_sat = solver.Check();

if (is_sat != Status.SATISFIABLE)
{
    throw new Exception();
}

var model = solver.Model;

var shovel_expr = factory.GetInstanceOrThrow("SHOVEL");

var part1_x = model.Evaluate(shovel_expr.x);
var part1_y = model.Evaluate(shovel_expr.y);

var x_expr = factory.GetInstanceOrThrow("X");

var part2_x = model.Evaluate(x_expr.x);
var part2_y = model.Evaluate(x_expr.y);

Console.WriteLine($"Part 1: {part1_x},{part1_y}");
Console.WriteLine($"Part 2: {part2_x},{part2_y}");
