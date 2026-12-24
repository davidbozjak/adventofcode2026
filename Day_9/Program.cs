using System.Drawing;

var map = new StringInputProvider("Input.txt").ToList();

var tileWorld = new TileWorld(map, false, GetTile);

var printer = new WorldPrinter();

printer.Print(tileWorld);

LoopDeterministicUpdates();

printer.Print(tileWorld);

Console.WriteLine($"Part 1: {GetPrintingCost(tileWorld.WorldObjects)}");

// Part 2: 
// For a random tile that has only 2 selections to do, pick one at random and then follow the path.
// - if it makes the full loop, we are done
// - if it makes a shorter loop, and the loop ends adjacent to where we started - permanently remove this possibility
// Continue until one long full path exists

int totalPathLength = tileWorld.WorldObjects.Count(w => w.CharRepresentation != '#');

bool any = true;
while (any)
{
    any = false;

    var candidates = tileWorld.WorldObjects.Cast<CircuitTile>()
        .Where(w => w.IsTraversable == true)
        .Where(w => w.RemainingOptions.Count > 1)
        .OrderBy(w => w.RemainingOptions.Count)
        .ToList();

    main: foreach (var candidate in candidates)
    {
        var options = candidate.RemainingOptions;

        foreach (var selectedOption in options)
        {
            var nextTile = candidate.GetNextTiles(selectedOption).FirstOrDefault(w => w.CharRepresentation != '.');

            if (nextTile == null)
                continue;

            var pointOfFork = FollowPathUntilFork(nextTile, candidate, totalPathLength);

            if (pointOfFork != null)
            {
                if (candidate.AdjacentPositions.Contains(pointOfFork.Position))
                {
                    any = true;

                    if (candidate.Position.Left() == pointOfFork.Position)
                    {
                        candidate.RemainingOptions = candidate.RemainingOptions.Except(['-', 'J', '7']).ToList();
                    }
                    else if (candidate.Position.Right() == pointOfFork.Position)
                    {
                        candidate.RemainingOptions = candidate.RemainingOptions.Except(['-', 'L', 'F']).ToList();
                    }
                    else if (candidate.Position.Up() == pointOfFork.Position)
                    {
                        candidate.RemainingOptions = candidate.RemainingOptions.Except(['|', 'L', 'J']).ToList();
                    }
                    else if (candidate.Position.Down() == pointOfFork.Position)
                    {
                        candidate.RemainingOptions = candidate.RemainingOptions.Except(['|', 'F', '7']).ToList();
                    }
                    else throw new Exception();

                    if (candidate.RemainingOptions.Count == 0)
                        throw new Exception();
                   
                    if (candidate.RemainingOptions.Count == 1)
                    {
                        candidate.SelectedPath = candidate.RemainingOptions[0];

                        LoopDeterministicUpdates();

                        //printer.Print(tileWorld);
                        Console.WriteLine($"{DateTime.Now.ToShortTimeString()}: Down to {tileWorld.WorldObjects.Cast<CircuitTile>()
                            .Where(w => w.IsTraversable == true)
                            .Count(w => w.RemainingOptions.Count > 1)}");
                    }

                    break main;
                }
            }
            else
            {
                // we are done
                break main;
            }
        }
    }
}

printer.Print(tileWorld);

Console.WriteLine($"Part 2: {GetPrintingCost(tileWorld.WorldObjects)}");

IWorldObject? FollowPathUntilFork(IWorldObject startPoint, IWorldObject firstTile, int expectedPathLength)
{
    var queue = new PriorityQueue<(Point current, IWorldObject tile), int>();
    queue.Enqueue((startPoint.Position, firstTile), 1);

    while (queue.Count > 0)
    {
        (var current, var prev) = queue.Dequeue();

        if (current == firstTile.Position)
        {
            return null;
        }

        var tileOnMap = tileWorld.GetTileAt(current) as CircuitTile ?? throw new Exception();

        if (tileOnMap.CharRepresentation == '#')
        {
            throw new Exception();
        }
        else if (tileOnMap.CharRepresentation == '.')
        {
            // Do not try to handle undecided paths

            return tileOnMap;    
        }
        else
        {
            var nextTiles = tileOnMap.GetNextTiles();
            if (nextTiles.Count() != 2) throw new Exception();

            var next = nextTiles.First(w => w.Position != prev.Position);
            queue.Enqueue((next.Position, tileOnMap), 0);
        }
    }

    throw new Exception();
}

static long GetPrintingCost(IEnumerable<IWorldObject> tiles)
{
    long printCost = 0;

    foreach (IWorldObject tile in tiles)
    {
        long positionFactor = 1 + tile.Position.Y * 1 + tile.Position.X * 1000;

        printCost += positionFactor * GetBasePrintCost(tile);
    }

    return printCost;

    static int GetBasePrintCost(IWorldObject t)
    {
        return t.CharRepresentation switch
        {
            '|' => 2,
            '-' => 3,
            'F' => 5,
            '7' => 7,
            'L' => 11,
            'J' => 13,
            '#' => 0,
            '.' => 0,
            _ => throw new Exception()
        };
    }
}

Tile GetTile(int x, int y, char c, Func<Tile, IEnumerable<Tile>> func)
{
    return new CircuitTile(x, y, c, func);
}

void LoopDeterministicUpdates()
{
    bool any = true;

    while (any)
    {
        any = false;
        foreach (CircuitTile tile in tileWorld.WorldObjects)
        {
            if (!tile.IsTraversable) continue;

            if (tile.CharRepresentation == '.')
            {
                if (tile.UpdateShape())
                {
                    any = true;
                }
            }
        }
    }
}

class CircuitTile : Tile
{
    private bool _done = false;
    private char c;

    public override char CharRepresentation => this.c;

    private HashSet<CircuitTile>? finalNextTiles = null;
    public List<char> RemainingOptions = ['|', '-', 'F', '7', 'L', 'J'];

    public char SelectedPath
    {
        get => _done ? this.c : throw new Exception();
        set
        {
            _done = true;
            this.RemainingOptions.Clear();
            this.c = value;
        }
    }

    public CircuitTile(int x, int y, char c, Func<Tile, IEnumerable<Tile>> fillTraversibleNeighboursFunc)
        : base(x, y, c != '#', fillTraversibleNeighboursFunc)
    {
        this.c = c;

        if (this.c != '.')
        {
            this.SelectedPath = this.c;
        }
    }

    public bool UpdateShape()
    {
        if (!this.IsTraversable)
            return false;

        if (this._done)
            return false;

        var assignedTiles = this.TraversibleNeighbours
                .ToList();

        bool canConnectUp = new[] { '.', '|', '7', 'F' }.Contains(assignedTiles.FirstOrDefault(w => w.Position == this.Position.Up())?.CharRepresentation ?? '#');
        bool canConnectDown = new[] { '.', '|', 'J', 'L' }.Contains(assignedTiles.FirstOrDefault(w => w.Position == this.Position.Down())?.CharRepresentation ?? '#');
        bool canConnectLeft = new[] { '.', '-', 'F', 'L' }.Contains(assignedTiles.FirstOrDefault(w => w.Position == this.Position.Left())?.CharRepresentation ?? '#');
        bool canConnectRight = new[] { '.', '-', '7', 'J' }.Contains(assignedTiles.FirstOrDefault(w => w.Position == this.Position.Right())?.CharRepresentation ?? '#');

        if (!canConnectUp)
        {
            this.RemainingOptions = this.RemainingOptions.Except(['|', 'L', 'J']).ToList();
        }

        if (!canConnectDown)
        {
            this.RemainingOptions = this.RemainingOptions.Except(['|', 'F', '7']).ToList();
        }

        if (!canConnectLeft)
        {
            this.RemainingOptions = this.RemainingOptions.Except(['-', 'J', '7']).ToList();
        }

        if (!canConnectRight)
        {
            this.RemainingOptions = this.RemainingOptions.Except(['-', 'L', 'F']).ToList();
        }

        if (this.RemainingOptions.Count == 0)
            throw new Exception();

        int countStrong = new[] { canConnectUp, canConnectDown, canConnectLeft, canConnectRight }.Sum(w => w ? 1 : 0);

        if (countStrong > 2)
        {
            canConnectUp = new[] { '|', '7', 'F' }.Contains(assignedTiles.FirstOrDefault(w => w.Position == this.Position.Up())?.CharRepresentation ?? '#');
            canConnectDown = new[] { '|', 'J', 'L' }.Contains(assignedTiles.FirstOrDefault(w => w.Position == this.Position.Down())?.CharRepresentation ?? '#');
            canConnectLeft = new[] { '-', 'F', 'L' }.Contains(assignedTiles.FirstOrDefault(w => w.Position == this.Position.Left())?.CharRepresentation ?? '#');
            canConnectRight = new[] { '-', '7', 'J' }.Contains(assignedTiles.FirstOrDefault(w => w.Position == this.Position.Right())?.CharRepresentation ?? '#');
        }

        if (canConnectUp && canConnectDown && !canConnectLeft && !canConnectRight)
        {
            this.SelectedPath = '|';
            return true;
        }

        if (!canConnectUp && !canConnectDown && canConnectLeft && canConnectRight)
        {
            this.SelectedPath = '-';
            return true;
        }

        if (!canConnectUp && canConnectDown && !canConnectLeft && canConnectRight)
        {
            this.SelectedPath = 'F';
            return true;
        }

        if (!canConnectUp && canConnectDown && canConnectLeft && !canConnectRight)
        {
            this.SelectedPath = '7';
            return true;
        }

        if (canConnectUp && !canConnectDown && canConnectLeft && !canConnectRight)
        {
            this.SelectedPath = 'J';
            return true;
        }

        if (canConnectUp && !canConnectDown && !canConnectLeft && canConnectRight)
        {
            this.SelectedPath = 'L';
            return true;
        }

        // Since it is only strong connections left, exclude remaining options that don't use the strong connection - final solution must be to take one of those
        if (canConnectUp)
        {
            this.RemainingOptions = this.RemainingOptions.Except(['-', 'F', '7']).ToList();
        }

        if (canConnectDown)
        {
            this.RemainingOptions = this.RemainingOptions.Except(['-', 'L', 'J']).ToList();
        }

        if (canConnectLeft)
        {
            this.RemainingOptions = this.RemainingOptions.Except(['|', 'F', 'L']).ToList();
        }

        if (canConnectRight)
        {
            this.RemainingOptions = this.RemainingOptions.Except(['|', 'J', '7']).ToList();
        }

        if (this.RemainingOptions.Count == 0)
            throw new Exception();

        return false;
    }

    public IEnumerable<CircuitTile> GetNextTiles()
    {
        if (this.finalNextTiles != null)
            return finalNextTiles;

        if (this._done)
        {
            this.finalNextTiles = this.GetNextTiles(this.SelectedPath).ToHashSet();
            return finalNextTiles;
        }
        else
        {
            var next = new HashSet<CircuitTile>();

            foreach (var option in this.RemainingOptions)
            {
                next.AddRange(this.GetNextTiles(option));
            }

            return next;
        }
    }

    public IEnumerable<CircuitTile> GetNextTiles(char option)
    {
        var next = new HashSet<CircuitTile>();

        if (option == '|')
        {
            next.AddIfNotNull(this.TraversibleNeighbours.Cast<CircuitTile>().FirstOrDefault(w => w.Position == this.Position.Up()));
            next.AddIfNotNull(this.TraversibleNeighbours.Cast<CircuitTile>().FirstOrDefault(w => w.Position == this.Position.Down()));
        }

        if (option == '-')
        {
            next.AddIfNotNull(this.TraversibleNeighbours.Cast<CircuitTile>().FirstOrDefault(w => w.Position == this.Position.Left()));
            next.AddIfNotNull(this.TraversibleNeighbours.Cast<CircuitTile>().FirstOrDefault(w => w.Position == this.Position.Right()));
        }

        if (option == 'F')
        {
            next.AddIfNotNull(this.TraversibleNeighbours.Cast<CircuitTile>().FirstOrDefault(w => w.Position == this.Position.Down()));
            next.AddIfNotNull(this.TraversibleNeighbours.Cast<CircuitTile>().FirstOrDefault(w => w.Position == this.Position.Right()));
        }

        if (option == '7')
        {
            next.AddIfNotNull(this.TraversibleNeighbours.Cast<CircuitTile>().FirstOrDefault(w => w.Position == this.Position.Down()));
            next.AddIfNotNull(this.TraversibleNeighbours.Cast<CircuitTile>().FirstOrDefault(w => w.Position == this.Position.Left()));
        }

        if (option == 'L')
        {
            next.AddIfNotNull(this.TraversibleNeighbours.Cast<CircuitTile>().FirstOrDefault(w => w.Position == this.Position.Up()));
            next.AddIfNotNull(this.TraversibleNeighbours.Cast<CircuitTile>().FirstOrDefault(w => w.Position == this.Position.Right()));
        }

        if (option == 'J')
        {
            next.AddIfNotNull(this.TraversibleNeighbours.Cast<CircuitTile>().FirstOrDefault(w => w.Position == this.Position.Up()));
            next.AddIfNotNull(this.TraversibleNeighbours.Cast<CircuitTile>().FirstOrDefault(w => w.Position == this.Position.Left()));
        }

        return next;
    }
}