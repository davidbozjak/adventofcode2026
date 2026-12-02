var singleDigitCharParser = new SingleLineStringInputParser<char>(char.TryParse, str => str!.ToCharArray().Select(w => w.ToString()).ToArray());
var singleDigitCharInput = new InputProvider<char>("Input.txt", singleDigitCharParser.GetValue).ToList();

char[] waypointOrder = ['r', 'o', 'y', 'g', 'b', 'v'];

int totalDistance = 0;

char current = 'r';

for (int i = 0; i < singleDigitCharInput.Count; i++)
{
    var next = singleDigitCharInput[i];
    totalDistance += distanceTo(current, next);
    current = next;
}

Console.WriteLine($"Part 1: {totalDistance}");

var avaliableWaypoints = singleDigitCharInput.ToList();

totalDistance = 0;
current = 'r';

for (int i = 0; i < singleDigitCharInput.Count; i++)
{
    var next = getCharWithMaxDistance(current);
    avaliableWaypoints.Remove(next);
    totalDistance += distanceTo(current, next);
    current = next;
}

Console.WriteLine($"Part 2: {totalDistance}");

int distanceTo(char start, char end)
{
    var current = waypointOrder.IndexOf(start);

    int steps = 1;

    for (; ; steps++)
    {
        var index = (current + steps) % waypointOrder.Length;
        var colorAt = waypointOrder[index];

        if (colorAt == end)
        {
            break;
        }
    }

    return steps;
}

char getCharWithMaxDistance(char current)
{
    var remainingSet = avaliableWaypoints.ToHashSet();

    while (true)
    {
        if (remainingSet.Contains(current))
            return current;

        var indexOfCurrent = waypointOrder.IndexOf(current);
        var nextIndex = indexOfCurrent - 1;
        
        if (nextIndex < 0)
            nextIndex = waypointOrder.Length - 1;

        current = waypointOrder[nextIndex];
    }
}