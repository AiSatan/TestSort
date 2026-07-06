using System.Collections.Frozen;

namespace Generator.Core;

internal sealed class Vocabulary : IVocabulary
{
    private const int VocabularySizeDivisor = 45;
    private const int MaxVocabularySize = 1000;

    private static readonly string[] Words =
    [
        "apple", "banana", "cherry", "orange", "grape",
        "lemon", "peach", "pear", "melon", "plum",
        "coffee", "water", "computer", "keyboard", "mouse",
        "window", "garden", "summer", "winter", "ocean",
        "a", "to", "sun", "cloud", "station", "blueberry", "strawberry"
    ];

    private static readonly FrozenDictionary<int, string[]> WordsByLength;
    private static readonly int[] AvailableLengths;
    private static readonly int MinWordLength;
    private static readonly int MaxWordLength;

    private readonly string[] _phrases;

    static Vocabulary()
    {
        WordsByLength = Words
            .GroupBy(w => w.Length)
            .ToFrozenDictionary(g => g.Key, g => g.ToArray());

        AvailableLengths = WordsByLength.Keys.Order().ToArray();
        MinWordLength = AvailableLengths[0];
        MaxWordLength = AvailableLengths[^1];
    }

    internal Vocabulary(int? seed, long totalSize)
    {
        var random = seed.HasValue ? new Random(seed.Value) : Random.Shared;

        var vocabularySize = (int)Math.Clamp(totalSize / VocabularySizeDivisor, 1L, MaxVocabularySize);

        _phrases = new string[vocabularySize];
        for (var i = 0; i < vocabularySize; i++)
        {
            _phrases[i] = CreateRandomPhrase(random);
        }
    }

    public int ShortestWordLength => MinWordLength;

    public string Pick(Random random)
    {
        return _phrases[random.Next(_phrases.Length)];
    }

    public string PickExact(Random random, int byteLength)
    {
        if (byteLength < MinWordLength)
        {
            throw new ArgumentOutOfRangeException(nameof(byteLength));
        }

        var remaining = byteLength;
        var words = new List<string>();

        while (remaining > MaxWordLength)
        {
            var maxLength = Math.Min(MaxWordLength, remaining - (MinWordLength + 1));
            var word = PickWordUpTo(random, maxLength);
            words.Add(word);
            remaining -= word.Length + 1;
        }

        words.Add(PickWordOfLength(random, remaining));
        return string.Join(' ', words);
    }

    private static string PickWord(Random random)
    {
        return Words[random.Next(Words.Length)];
    }

    private static string PickWordOfLength(Random random, int exactLength)
    {
        var words = WordsByLength[exactLength];
        return words[random.Next(words.Length)];
    }

    private static string PickWordUpTo(Random random, int maxLength)
    {
        var candidates = AvailableLengths.Where(x => x <= maxLength).ToArray();
        return PickWordOfLength(random, candidates[random.Next(candidates.Length)]);
    }

    private static string CreateRandomPhrase(Random random)
    {
        if (random.Next(4) == 0)
        {
            return PickWord(random);
        }

        return $"{PickWord(random)} is {PickWord(random)}";
    }
}
