using Generator.Core;
using Generator.Core.Chunk;
using GeneratedText = Tests.Helpers.GeneratedText;

namespace Tests.Unit;

[Trait("Category", "Unit")]
public class ChunkGeneratorTests
{
    [Fact]
    public void Fill_ProducesValidLineFormat()
    {
        var vocab = new MockVocabulary("apple", "banana");
        var gen = new ChunkGenerator(vocab);
        var buffer = new byte[1024];

        gen.Fill(buffer, new Random(42));

        GeneratedText.AssertValidLines(buffer);
    }

    [Fact]
    public void Fill_BufferTooSmall_Throws()
    {
        var vocab = new MockVocabulary("hello");
        var gen = new ChunkGenerator(vocab);

        var ex = Assert.Throws<ArgumentException>(() => gen.Fill(new byte[2], new Random(0)));
        Assert.Contains("cannot fit", ex.Message);
    }

    [Fact]
    public void Fill_WritesCompleteLinesWithoutPadding()
    {
        var vocab = new MockVocabulary("apple");
        var gen = new ChunkGenerator(vocab);

        for (var size = 9; size < 128; size++)
        {
            var buffer = new byte[size];

            gen.Fill(buffer, new Random(size));

            Assert.Equal((byte)'\n', buffer[^1]);
            Assert.DoesNotContain((byte)0, buffer);
            GeneratedText.AssertValidLines(buffer);
        }
    }

    private sealed class MockVocabulary : IVocabulary
    {
        private readonly string[] _words;

        public MockVocabulary(params string[] words)
        {
            _words = words;
            ShortestWordLength = words.Min(w => w.Length);
        }

        public int ShortestWordLength { get; }

        public string Pick(Random random)
        {
            return _words[random.Next(_words.Length)];
        }

        public string PickExact(Random random, int byteLength)
        {
            return new string(_words[random.Next(_words.Length)][0], byteLength);
        }
    }
}
