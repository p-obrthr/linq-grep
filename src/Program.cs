using System;
using System.IO;

static bool MatchPattern(string inputLine, string pattern)
{
    if(pattern.StartsWith("[") && pattern.EndsWith("]"))
    {
        return inputLine
            .Any(x => pattern[1] == '^' 
                ? !pattern.Trim('[', ']', '^').Contains(x) 
                : pattern.Trim('[', ']').Contains(x)
            );
    }

    List<Func<char, bool>> toProofs = [];
    int patternInd = 0;
    while (patternInd < pattern.Length)
    {
        char current = pattern[patternInd];

        toProofs.Add(current switch
        {
            '\\' when patternInd + 1 < pattern.Length => pattern[patternInd + 1] switch
            {
                'd' => x => char.IsDigit(x),
                'w' => x => char.IsLetterOrDigit(x) || x == '_',
                char following => x => x == following 
            },
            _ => x => x == current
        });

        patternInd += (current == '\\') ? 2 : 1;
    }

    return IsMatch(inputLine, toProofs);
}

static bool IsMatch(string inputLine, List<Func<char, bool>> toProofs)
{
    return inputLine.Length >= toProofs.Count 
        && Enumerable.Range(0, inputLine.Length - toProofs.Count + 1)
            .Any(startInd => toProofs
                .Select((proof, idx) => proof(inputLine[startInd + idx]))
                .All(match => match)
            );
}

if (args[0] != "-E")
{
    Console.WriteLine("Expected first argument to be '-E'");
    Environment.Exit(2);
}

string pattern = args[1];
string inputLine = Console.In.ReadToEnd();

Environment.Exit(MatchPattern(inputLine, pattern) ? 0 : 1);
