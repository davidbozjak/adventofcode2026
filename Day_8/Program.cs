using System.Text;

var input = new StringInputProvider("Input.txt").ToList();

if (input.Count != 3) throw new Exception();

var seed = input[0][(input[0].LastIndexOf(" ") + 1)..];
int passwordStart = int.Parse(input[1][(input[1].LastIndexOf(" ") + 1)..]);
int passwordLength = int.Parse(input[2][(input[2].LastIndexOf(" ") + 1)..]);

Console.WriteLine($"Part 1: {BuildPassword(seed, passwordStart, passwordLength)}");

long part2Start = 100000000000000 + passwordStart;

Console.WriteLine($"Part 2: {BuildPassword(seed, part2Start, passwordLength)}");

static string BuildPassword(string seed, long start, long length)
{
    var builder = new StringBuilder();

    for (int i = 0; i < length; i++)
    {
        builder.Append(GetCharAtPos(start + i - 1, seed));
    }

    return builder.ToString();
}

static char GetCharAtPos(long pos, string seed)
{
    while (pos >= seed.Length)
    {
        // Full disclosure: Magic math is magic, credit u/edo360 && https://en.wikipedia.org/wiki/Triangular_number
        long n = (1 + (long)Math.Floor(Math.Sqrt(8 * (pos - seed.Length) + 1))) / 2l;
        long k = pos - seed.Length - ((n * (n - 1)) / 2);
        pos = 2 * n - 2 - k;
    }

    return seed[(int)pos]; //safe to cast long to int as now the number is within seed length
}