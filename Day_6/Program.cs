using System.Drawing;
using System.Text.RegularExpressions;

Regex numRegex = new(@"\d+");

var connections = new StringInputProvider("Input.txt").ToList();

var allLights = new UniqueFactory<int, Light>(w => new Light(w, new HashSet<Light>()));

foreach (var line in connections)
{
    var numbers = numRegex.Matches(line).Select(w => int.Parse(w.Value)).ToList();

    if (numbers.Count < 2) throw new Exception();

    var id = numbers[0];
    var light = allLights.GetOrCreateInstance(id);

    for (int i = 1; i < numbers.Count; i++)
    {
        var connectedLight = allLights.GetOrCreateInstance(numbers[i]);
        light.ConnectedLights.Add(connectedLight);
        connectedLight.ConnectedLights.Add(light);
    }
}

int minTotalDistance = int.MaxValue;
Light centerLight = allLights.AllCreatedInstances.First();

Dictionary<(Light, Light), int> allDistances = new Dictionary<(Light, Light), int>();

foreach (var light in allLights.AllCreatedInstances)
{
    var distances = new Dictionary<Light, int>() { { light, 0 } };
    allDistances.Add((light, light), 0);

    FillDistances(light, 0, distances, null);

    if (distances.Count != allLights.AllCreatedInstances.Count)
        throw new Exception();

    foreach (var destination in distances)
    {
        if (light == destination.Key)
            continue;

        if (allDistances.ContainsKey((light, destination.Key)))
        {
            if (allDistances[(light, destination.Key)] != destination.Value)
                throw new Exception();

            if (allDistances[(destination.Key, light)] != destination.Value)
                throw new Exception();
        }
        else
        {
            allDistances.Add((light, destination.Key), destination.Value);
            allDistances.Add((destination.Key, light), destination.Value);
        }
        
    }

    int totalDistance = distances.Values.Sum();

    //Console.WriteLine($"Total distance for {light.Id}: {totalDistance}");

    if (totalDistance < minTotalDistance)
    {
        minTotalDistance = totalDistance;
        centerLight = light;
        Console.WriteLine($"-- New min found: {light.Id}, distance: {minTotalDistance}");
    }
}

Console.WriteLine($"Part 1: {centerLight.Id}");

// find conerners

var corners = allLights.AllCreatedInstances.Where(w => w.ConnectedLights.Count == 2).ToList();

if (corners.Count != 4) throw new Exception();

//artibtrarily pick first corner
var corner = corners[0];

var orderedByDistances = corners.Select(w => new { Light = w, Distance = allDistances[(corner, w)] })
    .OrderBy(w => w.Distance)
    .ToList();

var allTiles = new UniqueFactory<Point, LightTile>((pos) => new LightTile() { RelativeX = pos.X, RelativeY = pos.Y });

// pick which goes top and which goes left arbitrarily, but we know that the one that is furthest away is the opposite corner
var corner0 = allTiles.GetOrCreateInstance(new Point(0, 0));
corner0.Light = orderedByDistances[0].Light;

var corner1 = allTiles.GetOrCreateInstance(new Point(orderedByDistances[1].Distance, 0));
corner1.Light = orderedByDistances[1].Light;

var corner2 = allTiles.GetOrCreateInstance(new Point(0, orderedByDistances[2].Distance));
corner2.Light = orderedByDistances[2].Light;

var corner3 = allTiles.GetOrCreateInstance(new Point(orderedByDistances[1].Distance, orderedByDistances[2].Distance));
corner3.Light = orderedByDistances[3].Light;

//Find paths between corners and set positions on them
var path0_1 = AStarPathfinder.FindPath(corner0.Light, corner1.Light, _ => 0, w => w.ConnectedLights);

for (int i = 0, x = 0; i < path0_1.Count; i++, x++)
{
    var coordinate = new Point(x, 0);
    
    #if DEBUG
    if (allTiles.InstanceForIdentifierExists(coordinate))
    {
        var existing = allTiles.GetInstanceOrThrow(coordinate);
        if (existing.Light != path0_1[i])
            throw new Exception();
    }
    #endif

    var tile = allTiles.GetOrCreateInstance(coordinate);
    tile.Light = path0_1[i];
}

var path0_2 = AStarPathfinder.FindPath(corner0.Light, corner2.Light, _ => 0, w => w.ConnectedLights);

for (int i = 0, y = 0; i < path0_2.Count; i++, y++)
{
    var coordinate = new Point(0, y);

#if DEBUG
    if (allTiles.InstanceForIdentifierExists(coordinate))
    {
        var existing = allTiles.GetInstanceOrThrow(coordinate);
        if (existing.Light != path0_2[i])
            throw new Exception();
    }
#endif

    var tile = allTiles.GetOrCreateInstance(coordinate);
    tile.Light = path0_2[i];
}

var path1_3 = AStarPathfinder.FindPath(corner1.Light, corner3.Light, _ => 0, w => w.ConnectedLights);

for (int i = 0, y = 0; i < path1_3.Count; i++, y++)
{
    var coordinate = new Point(corner1.RelativeX, y);

#if DEBUG
    if (allTiles.InstanceForIdentifierExists(coordinate))
    {
        var existing = allTiles.GetInstanceOrThrow(coordinate);
        if (existing.Light != path1_3[i])
            throw new Exception();
    }
#endif

    var tile = allTiles.GetOrCreateInstance(coordinate);
    tile.Light = path1_3[i];
}

var path2_3 = AStarPathfinder.FindPath(corner2.Light, corner3.Light, _ => 0, w => w.ConnectedLights);

for (int i = 0, x = 0; i < path0_1.Count; i++, x++)
{
    var coordinate = new Point(x, corner2.RelativeY);

#if DEBUG
    if (allTiles.InstanceForIdentifierExists(coordinate))
    {
        var existing = allTiles.GetInstanceOrThrow(coordinate);
        if (existing.Light != path2_3[i])
            throw new Exception();
    }
#endif

    var tile = allTiles.GetOrCreateInstance(coordinate);
    tile.Light = path2_3[i];
}

PrintCurrentWorld();

var remainingGridCoordinates = Enumerable.Range(corner0.RelativeY, corner3.RelativeY)
    .SelectMany(y => Enumerable.Range(corner0.RelativeX, corner3.RelativeX).Select(x => new Point(x, y)))
    .Where(w => !allTiles.InstanceForIdentifierExists(w))
    .ToList();

while (remainingGridCoordinates.Any())
{
    foreach (var coordinate in remainingGridCoordinates)
    {
        if (allTiles.InstanceForIdentifierExists(coordinate))
            throw new Exception();

        Point[] connected = [
            coordinate.Up(),
            coordinate.Down(),
            coordinate.Left(),
            coordinate.Right()
        ];

        var existingConnected = connected.Select(w => allTiles.GetInstanceOrDeafult(w))
            .Where(w => w != null)
            .ToList();

        if (existingConnected.Count > 1)
        {
            // Because we know we are !inside! the grid we can get a deterministic position already for 2 connected points
            IEnumerable<Light> intersection = existingConnected[0].Light.ConnectedLights;

            for (int i = 1; i < existingConnected.Count; i++)
            {
                intersection = intersection.Intersect(existingConnected[i].Light.ConnectedLights);
            }

            intersection = intersection.Except(allTiles.AllCreatedInstances.Select(w => w.Light));

            if (intersection.Count() != 1)
                throw new Exception();

            var tile = allTiles.GetOrCreateInstance(coordinate);
            tile.Light = intersection.First();

            remainingGridCoordinates.Remove(coordinate);
            PrintCurrentWorld();
            break;
        }
    }
}

// Demo input:
//var expected_light1_X = 11;
//var expected_light1_Y = 20;
//var expected_light2_X = 10;
//var expected_light2_Y = 22;
//var expected_light3_X = 12;
//var expected_light3_Y = 20;
// Real input:
var expected_light1_X = 47;
var expected_light1_Y = 30;
var expected_light2_X = 29;
var expected_light2_Y = 59;
var expected_light3_X = 56;
var expected_light3_Y = 35;

foreach (var tile in allTiles.AllCreatedInstances)
{
    tile.X = tile.RelativeX;
    tile.Y = tile.RelativeY;
}

for (int i = 0; ; i++)
{
    var tile_light1 = allTiles.AllCreatedInstances.First(w => w.Light.Id == 1);

    var offsetX = expected_light1_X - tile_light1.X;
    var offsetY = expected_light1_Y - tile_light1.Y;

    Console.WriteLine($"Iteration {i}: OffsetX: {offsetX} OffsetY: {offsetY}");

    // Set offset based on first point

    foreach (var tile in allTiles.AllCreatedInstances)
    {
        tile.X = tile.X + offsetX;
        tile.Y = tile.Y + offsetY;
    }

    // check that transpose indeed worked as expected
    if (tile_light1.X != expected_light1_X ||
        tile_light1.Y != expected_light1_Y)
        throw new Exception();

    //PrintCurrentWorld();

    var tile_light2 = allTiles.AllCreatedInstances.First(w => w.Light.Id == 2);
    var tile_light3 = allTiles.AllCreatedInstances.First(w => w.Light.Id == 3);

    // if both tile 2 and tile 3 match then we found the appropriate transformation

    if (tile_light2.X == expected_light2_X &&
        tile_light2.Y == expected_light2_Y &&
        tile_light3.X == expected_light3_X &&
        tile_light3.Y == expected_light3_Y)
    {
        break;
    }

    foreach (var tile in allTiles.AllCreatedInstances)
    {
        tile.X = tile.RelativeX;
        tile.Y = tile.RelativeY;
    }

    if (i == 0)
    {
        Rotate90();
    }
    else if (i == 1)
    {
        Rotate180();
    }
    else if (i == 2)
    {
        Rotate270();
    }
    else if (i == 3)
    {
        FlipHorizontal();
    }
    else if (i == 4)
    {
        Rotate90();
        FlipHorizontal();
    }
    else if (i == 5)
    {
        Rotate180();
        FlipHorizontal();
    }
    else if (i == 6)
    {
        Rotate270();
        FlipHorizontal();
    }
    else throw new Exception();
}

//var tile7 = allTiles.AllCreatedInstances.First(w => w.Light.Id == 7);
//Console.WriteLine($"Part 2: ({tile7.X},{tile7.Y})");
var tile2026 = allTiles.AllCreatedInstances.First(w => w.Light.Id == 2026);
Console.WriteLine($"Part 2: ({tile2026.X},{tile2026.Y})");

void FlipHorizontal()
{
    foreach (var tile in allTiles.AllCreatedInstances)
    {
        var newX = -tile.X;
        var newY = tile.Y;

        tile.X = newX;
        tile.Y = newY;
    }
}

void Rotate90()
{
    // apply transform matrix
    // [0  -1] [x]
    // [1   0] [y]
    foreach (var tile in allTiles.AllCreatedInstances)
    {
        var newX = tile.X * 0 + tile.Y * -1;
        var newY = tile.X * 1 + tile.Y * 0;

        tile.X = newX;
        tile.Y = newY;
    }
}

void Rotate180()
{
    // apply transform matrix
    // [-1  0] [x]
    // [0   -1] [y]
    foreach (var tile in allTiles.AllCreatedInstances)
    {
        var newX = tile.X * -1 + tile.Y * 0;
        var newY = tile.X * 0 + tile.Y * -1;

        tile.X = newX;
        tile.Y = newY;
    }
}

void Rotate270()
{
    // apply transform matrix
    // [ 0  1] [x]
    // [-1  0] [y]
    foreach (var tile in allTiles.AllCreatedInstances)
    {
        var newX = tile.X * 0 + tile.Y * 1;
        var newY = tile.X * -1 + tile.Y * 0;

        tile.X = newX;
        tile.Y = newY;
    }
}

void PrintCurrentWorld()
{
    var world = new SimpleWorld<LightTile>(allTiles.AllCreatedInstances);
    var printer = new WorldPrinter();
    printer.Print(world);
}

void FillDistances(Light current, int currentDistance, Dictionary<Light, int> distances, Light? cameFrom)
{
    foreach (var light in current.ConnectedLights)
    {
        if (light == cameFrom)
            continue;

        if (distances.ContainsKey(light))
        {
            if (distances[light] > currentDistance + 1)
            {
                distances[light] = currentDistance + 1;

                FillDistances(light, currentDistance + 1, distances, current);
            }
        }
        else
        {
            distances.Add(light, currentDistance + 1);

            FillDistances(light, currentDistance + 1, distances, current);
        }
    }
}

record Light(int Id, HashSet<Light> ConnectedLights) : INode
{
    public int Cost => 1;
}

class LightTile : IWorldObject
{
    public Light Light { get; set; }

    public int RelativeX { get; set; }
    
    public int RelativeY { get; set; }

    public int? X { get; set; }

    public int? Y { get; set; }

    public Point Position => X != null ? new Point(X.Value, Y.Value) : new Point(RelativeX, RelativeY);

    public char CharRepresentation => Light.Id.ToString()[0];

    public int Z => 1;
}