using System;
using System.IO;
using static QuantifierExtensions;

enum Quantifier
{
    One,
    OneOrMore,
    ZeroOrOne,
    ZeroOrMore
}

static class QuantifierExtensions
{
    public static Quantifier MapToQuantifier(this char c)
    {
        return c switch
        {
            '+' => Quantifier.OneOrMore,
            '?' => Quantifier.ZeroOrOne,
            '*' => Quantifier.ZeroOrMore,
            _ => Quantifier.One
        };
    }

    public static int GetMinCharsCount(this Quantifier quantifier)
    {
        return quantifier switch
        {
            Quantifier.One => 1,
            Quantifier.OneOrMore => 1,
            _ => 0
        };
    }
}

record Pattern
{
    public required Func<char, bool> Matcher { get; init;}
    public required Quantifier Quantifier { get; init; }
}

class Program
{
    static bool MatchPattern(string inputLine, string patternStr)
    {
        if (patternStr is ['[', .., ']'])
        {
            return inputLine
                .Any(x => patternStr[1] == '^'
                    ? !patternStr.Trim('[', ']', '^').Contains(x)
                    : patternStr.Trim('[', ']').Contains(x)
                );
        }

        bool atStart = false;
        bool atEnd = false;

        if (patternStr is ['^', .. var restStart])
        {
            atStart = true;
            patternStr = new string(restStart);
        }

        if (patternStr is [.. var restEnd, '$'])
        {
            atEnd = true;
            patternStr = new string(restEnd);
        }

        List<Pattern> elementsToProof = new();
        int patternInd = 0;
        while (patternInd < patternStr.Length)
        {
            char c = patternStr[patternInd];
            Func<char, bool> matcher;

            if (c == '\\' && patternInd + 1 < patternStr.Length)
            {
                char next = patternStr[patternInd + 1];
                matcher = next switch
                {
                    'd' => x => char.IsDigit(x),
                    'w' => x => char.IsLetterOrDigit(x) || x == '_',
                    _ => x => x == next
                };
                patternInd += 2;
            }
            else
            {
                matcher = x => x == c;
                patternInd++;
            }

            Quantifier quantifier = Quantifier.One;
            if (patternInd < patternStr.Length)
            {
                quantifier = patternStr[patternInd].MapToQuantifier();
                if (quantifier is not Quantifier.One)
                {
                    patternInd++;
                }
            }

            elementsToProof.Add(
                new()
                {
                    Matcher = matcher,
                    Quantifier = quantifier
                }
            );
        }

        return IsMatch(inputLine, elementsToProof, atStart, atEnd);
    }

    static bool IsMatch(string input, IEnumerable<Pattern> patterns, bool atStart, bool atEnd)
    {
        Console.WriteLine($"--patterns quantifiers: [{string.Join(", ", patterns.Select(x => x.Quantifier))}]");

        int minLen = patterns.Sum(x => x.Quantifier.GetMinCharsCount());

        if (input.Length < minLen)
        {
            return false;
        }

        IEnumerable<int> startInds = (atStart, atEnd) switch
        {
            (true, true) => [0],
            (true, false) => [0],
            (false, true) => [input.Length - minLen],
            _ => Enumerable.Range(0, input.Length - minLen + 1)
        };

        Console.WriteLine($"--startInds: [{string.Join(", ", startInds)}]");

        return startInds.Any(ind => MatchFromPosition(input, ind, patterns.ToList(), 0));
    }

    static bool MatchFromPosition(string input, int posInd, List<Pattern> patterns, int patternIndex)
    {
        if (patternIndex == patterns.Count)
        {
            return true;
        }

        Pattern elem = patterns[patternIndex];

        switch (elem.Quantifier)
        {
            case Quantifier.One:
                if (posInd < input.Length && elem.Matcher(input[posInd]))
                {
                    return MatchFromPosition(input, posInd + 1, patterns, patternIndex + 1);
                }
                return false;

            case Quantifier.OneOrMore:
                int startPos = posInd;
                while (posInd < input.Length && elem.Matcher(input[posInd]))
                {
                    posInd++;
                }

                for (int i = posInd; i > startPos; i--)
                {
                    if (MatchFromPosition(input, i, patterns, patternIndex + 1))
                    {
                        return true;
                    }
                }
                return false;

            default:
                return false;
        }
    }

    static void Main(string[] args)
    {
        if (args.Length == 0 || args[0] != "-E")
        {
            Console.WriteLine("Expected first argument to be '-E'");
            Environment.Exit(2);
        }

        string input = Console.In.ReadToEnd();
        string pattern = args.Length > 1 ? args[1] : "";

        if(MatchPattern(input, pattern))
        {
            Console.WriteLine("match");
            Environment.Exit(0);
        } 
        else 
        {
            Console.WriteLine("not match");
            Environment.Exit(1);
        }
    }
}
