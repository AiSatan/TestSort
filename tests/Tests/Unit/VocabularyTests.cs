using Generator.Core;

namespace Tests.Unit;

[Trait("Category", "Unit")]
public class VocabularyTests
{
    [Fact]
    public void Constructor_SameSeed_ProducesSameSequence()
    {
        var a = new Vocabulary(42, 45000);
        var b = new Vocabulary(42, 45000);

        var ra = new Random(0);
        var rb = new Random(0);

        for (var i = 0; i < 100; i++)
        {
            Assert.Equal(a.Pick(ra), b.Pick(rb));
        }
    }

    [Fact]
    public void Constructor_DifferentSeed_ProducesDifferentSequence()
    {
        var a = new Vocabulary(42, 45000);
        var b = new Vocabulary(43, 45000);

        var ra = new Random(0);
        var rb = new Random(0);

        var same = true;
        for (var i = 0; i < 100; i++)
        {
            if (a.Pick(ra) == b.Pick(rb))
            {
                continue;
            }

            same = false;
            break;
        }

        Assert.False(same);
    }

    [Fact]
    public void ShortestWordLength_IsCorrect()
    {
        var vocab = new Vocabulary(42, 45);

        Assert.True(vocab.ShortestWordLength >= 1);
    }

    [Fact]
    public void Pick_ReturnsWordFromVocabulary()
    {
        var vocab = new Vocabulary(42, 45000);
        var random = new Random(0);

        for (var i = 0; i < 50; i++)
        {
            var word = vocab.Pick(random);
            Assert.False(string.IsNullOrWhiteSpace(word));
        }
    }

    [Fact]
    public void PickExact_ReturnsRequestedLength()
    {
        var vocab = new Vocabulary(42, 45000);
        var random = new Random(0);

        for (var length = 1; length <= 100; length++)
        {
            Assert.Equal(length, vocab.PickExact(random, length).Length);
        }
    }
}
