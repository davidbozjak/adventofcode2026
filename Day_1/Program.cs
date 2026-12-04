var ids = new InputProvider<long>("Input.txt", long.TryParse).ToList();

var grps = ids.GroupBy(w => w).ToDictionary(w => w.Key, w => w.Count());

var ordered = grps.OrderByDescending(w => w.Value);

var threeMostCommon = ordered.Take(3).Select(w => w.Key).Aggregate((w, wnext) => w * wnext);
var threeLeastCommon = ordered.Reverse().Take(3).Select(w => w.Key).Aggregate((w, wnext) => w * wnext);

Console.WriteLine($"Part 1: {threeMostCommon}");
Console.WriteLine($"Part 2: {threeLeastCommon}");