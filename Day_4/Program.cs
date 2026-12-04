var lines = new StringInputProvider("Input.txt").ToList();

int totalInstructions = 0;

foreach (var line in lines)
{
    totalInstructions += GetMinRepeatingSubstring(line);
}

Console.WriteLine($"Part 1: {totalInstructions}");

var totalLine = string.Join("", lines);

Console.WriteLine($"Part 2: {GetMinRepeatingSubstring(totalLine)}");

int GetMinRepeatingSubstring(string line)
{
    for (int i = 1; i <= line.Length; i++)
    {
        var substring = line[0..i];

        if (CanMatch(substring, line))
        {
            return i;
        }
    }

    return totalInstructions;
}

bool CanMatch(string suggestion, string original)
{
    if (suggestion.Length > original.Length)
        throw new Exception();

    for (int i = 0, j = 0; i < original.Length; i++, j++)
    {
        if (j == suggestion.Length)
            j = 0;

        var suggestedC = suggestion[j];
        var originalC = original[i];

        if (suggestedC == '?')
        {
            var updatedSuggestion = suggestion[0..j] + originalC + suggestion[(j + 1)..];

            if (updatedSuggestion.Length != suggestion.Length)
                throw new Exception();

            suggestion = updatedSuggestion;
            if (originalC != '?')
            {
                // suggestion changed, recheck whole
                i = j = -1;
            }

            continue;
        }

        if (originalC != '?' && suggestedC != originalC)
            return false;
    }

    return true;
}

