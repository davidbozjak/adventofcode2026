using System.Drawing;
using System.Text.RegularExpressions;

List<Robot> robots = new List<Robot>();

var map = new StringInputProvider("Input.txt").ToList();

var tileWorld = new TileWorld(map, false, GetTile);

MazeState.tileWorld = tileWorld;

var shelterTiles = tileWorld.WorldObjects.Where(w => w is ShelterTile).ToList();

var printer = new WorldPrinter();


printer.Print(tileWorld);

var pathsLengths = new List<int>();

foreach (var robot in robots)
{
    var startState = new MazeState([robot]);
    var path = AStarPathfinder.FindPath(startState, new EndMazeState(), _ => 0, w => w.GetState());
    pathsLengths.Add(path.Count - 1);
}

Console.WriteLine($"Part 1: {pathsLengths.Sum()}");

var startStateBroadcast = new MazeState(robots);

var pathBroadcast = AStarPathfinder.FindPath(startStateBroadcast, new EndMazeState(), w => w.Robots.Max(w => shelterTiles.Min(ww => ww.Position.Distance(w.Position))), w => w.Broadcast());

Console.WriteLine($"Part 2: {pathBroadcast.Count - 1}");

Tile GetTile(int x, int y, char c, Func<Tile, IEnumerable<Tile>> func)
{
    if (c == '@')
    {
        var tile = new MazeTile(x, y, c, func);

        robots.Add(new Robot(tile));

        return tile;
    }
    else if (c == 'S')
    {
        return new ShelterTile(x, y, func);
    }
    else
    {
        return new MazeTile(x, y, c, func);
    }
}

class MazeTile : Tile
{
    public override char CharRepresentation => this.IsTraversable ? '.' : '#';

    public MazeTile(int x, int y, char c, Func<Tile, IEnumerable<Tile>> fillTraversibleNeighboursFunc)
        : base(x, y, c != '#' , fillTraversibleNeighboursFunc)
    {

    }
}

class ShelterTile : Tile
{
    public override char CharRepresentation => 'S';

    public ShelterTile(int x, int y, Func<Tile, IEnumerable<Tile>> fillTraversibleNeighboursFunc)
        : base(x, y, true, fillTraversibleNeighboursFunc)
    {

    }
}

class MazeState : INode, IEquatable<MazeState>
{
    public static TileWorld tileWorld;
    public static UniqueFactory<string, MazeState> uniqueFactory = new UniqueFactory<string, MazeState>(w => new MazeState(w));

    public int Cost => 1;

    private readonly List<Robot> robots;

    public IReadOnlyCollection<Robot> Robots => robots;

    public MazeState(IEnumerable<Robot> robots)
    {
        this.robots = robots.ToList();
    }

    public MazeState(string stateString)
    {
        var split = stateString.Split("--");

        Regex numRegex = new(@"\d+");

        this.robots = split.Select(w =>
        {
            var nums = numRegex.Matches(w).Select(w => int.Parse(w.Value)).ToArray();
            if (nums.Length != 2) throw new Exception();
            return new Point(nums[0], nums[1]);
        }).Select(w => new Robot(tileWorld.GetTileAt(w)))
        .ToList();
    }

    public virtual bool IsEndState => this.robots.All(w => w.IsSheltered);

    public IEnumerable<MazeState> GetState()
    {
        if (robots.Count != 1)
            throw new Exception();

        foreach (var next in robots[0].GetMoves())
        {
            yield return uniqueFactory.GetOrCreateInstance(next.ToString());
        }
    }

    public IEnumerable<MazeState> Broadcast()
    {
        List<Func<Point, Point>> instructions = 
        [
            (Point w) => w.Up(),
            (Point w) => w.Down(),
            (Point w) => w.Left(),
            (Point w) => w.Right()
        ];

        foreach (var instruction in instructions)
        {
            var robotsAfter = this.robots.Select(w => w.Move(instruction));

            var stateString = string.Join("--", robotsAfter);

            yield return uniqueFactory.GetOrCreateInstance(stateString);
        }
    }

    public bool Equals(MazeState? other)
    {
        if (other == null)
        {
            return false;
        }
        else
        {
            if (other.IsEndState)
            {
                return this.IsEndState;
            }
            else
            {
                return this.robots.All(w => other.robots.Any(ww => ww.Equals(w)));
            }
        }
    }

    public override string ToString()
    {
        return string.Join("--", this.robots);
    }

    public override int GetHashCode()
    {
        return this.ToString().GetHashCode();
    }
}

class EndMazeState : MazeState
{
    public EndMazeState() 
        : base(Enumerable.Empty<Robot>())
    {
    }

    public override bool IsEndState => true;
}

class Robot : IWorldObject
{
    public Point Position => OccupiedTile.Position;

    public char CharRepresentation => '@';

    public int Z => 2;

    public Tile OccupiedTile { get; }

    public bool IsSheltered => OccupiedTile is ShelterTile;

    public Robot (Tile tile)
    {
        this.OccupiedTile = tile;
    }

    public IEnumerable<Robot> GetMoves()
    {
        foreach (var tile in this.OccupiedTile.TraversibleNeighbours)
        {
            yield return new Robot(tile);
        }
    }

    public Robot Move(Func<Point, Point> instruction)
    {
        var next = instruction(this.Position);
        var nextTile = this.OccupiedTile.TraversibleNeighbours.FirstOrDefault(w => w.Position == next);

        if (nextTile != null)
        {
            return new Robot(nextTile);
        }
        else
        {
            return this;
        }
    }

    public override string ToString()
    {
        return this.Position.ToString();
    }
}