var map = new StringInputProvider("Input.txt").ToList();

var tileWorld = new TileWorld(map, true, GetTile);

var printer = new WorldPrinter();

printer.Print(tileWorld);

// squares are defined by having 4 sides of equal lengths

int maxSideLen = Math.Max(tileWorld.MaxX, tileWorld.MaxY);

int alignedSquares = 0;
int countSquares = 0;

for (int sideLen = 1; sideLen <= maxSideLen; sideLen++)
{
    for (int rotationOffset = -sideLen + 1; rotationOffset <= sideLen; rotationOffset++)
    {
        for (int y = 0; y < tileWorld.MaxY; y++)
        {
            for (int x = 0; x < tileWorld.MaxX; x++)
            {
                Tile?[] edges = [
                    tileWorld.GetTileAtOrNull(x, y),
                    tileWorld.GetTileAtOrNull(x + sideLen, y + rotationOffset),
                    tileWorld.GetTileAtOrNull(x - rotationOffset, y + sideLen),
                    tileWorld.GetTileAtOrNull(x + sideLen - rotationOffset, y + sideLen + rotationOffset)
                    ];

                if (edges.All(w => w != null && w is TreeTile))
                {
                    countSquares++;

                    if (rotationOffset == 0)
                        alignedSquares++;
                }
            }
        }
    }
}

Console.WriteLine($"Part 1: {alignedSquares}");
Console.WriteLine($"Part 2: {countSquares}");

Tile GetTile(int x, int y, char c, Func<Tile, IEnumerable<Tile>> func)
{
    if (c == '#')
    {
        return new TreeTile(x, y, func);
    }
    else
    {
        return new Tile(x, y, true, func);
    }
}

class TreeTile : Tile
{
    public override char CharRepresentation => '#';

    public TreeTile(int x, int y, Func<Tile, IEnumerable<Tile>> fillTraversibleNeighboursFunc)
        : base(x, y, true, fillTraversibleNeighboursFunc)
    {

    }
}