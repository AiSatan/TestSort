using Generator.Core.Chunk;

namespace Tests.Unit;

[Trait("Category", "Unit")]
public class ChunkPlanTests
{
    [Theory]
    [InlineData(100, 50, 5, 2, new[] { 50, 50 })]
    [InlineData(120, 50, 5, 3, new[] { 50, 50, 20 })]
    [InlineData(50, 50, 5, 1, new[] { 50 })]
    public void Create_VariousSizes_ProducesCorrectChunks(long total, int chunkSize, int minLineSize, int expectedCount,
        int[] expectedSizes)
    {
        var plan = ChunkPlan.Create(total, chunkSize, minLineSize);

        Assert.Equal(expectedCount, plan.Count);
        for (var i = 0; i < expectedCount; i++)
        {
            Assert.Equal(expectedSizes[i], plan.SizeOf(i));
        }
    }

    [Fact]
    public void Create_TotalSizeTooSmall_Throws()
    {
        var ex = Assert.Throws<FormatException>(() => ChunkPlan.Create(3, 50, 10));
        Assert.Contains("at least 10", ex.Message);
    }

    [Fact]
    public void Create_ChunkSizeTooSmall_Throws()
    {
        var ex = Assert.Throws<FormatException>(() => ChunkPlan.Create(100, 10, 10));
        Assert.Contains("at least 20", ex.Message);
    }

    [Fact]
    public void OffsetOf_ReturnsCorrectOffsets()
    {
        var plan = ChunkPlan.Create(100, 40, 5);

        Assert.Equal(0, plan.OffsetOf(0));
        Assert.Equal(40, plan.OffsetOf(1));
        Assert.Equal(80, plan.OffsetOf(2));
    }

    [Fact]
    public void Create_TinyRemainder_ExtendsPreviousChunk()
    {
        var plan = ChunkPlan.Create(203, 100, 5);

        Assert.Equal(2, plan.Count);
        Assert.Equal(100, plan.SizeOf(0));
        Assert.Equal(103, plan.SizeOf(1));
        Assert.Equal(0, plan.OffsetOf(0));
        Assert.Equal(100, plan.OffsetOf(1));
    }

    [Fact]
    public void Create_TotalEqualsMinLineSize_Boundary()
    {
        var plan = ChunkPlan.Create(5, 50, 5);

        Assert.Equal(1, plan.Count);
        Assert.Equal(5, plan.SizeOf(0));
    }

    [Fact]
    public void Create_ChunkSizeEqualsMinDouble_Boundary()
    {
        var plan = ChunkPlan.Create(100, 10, 5);

        Assert.Equal(10, plan.Count);
        for (var i = 0; i < 10; i++)
        {
            Assert.Equal(10, plan.SizeOf(i));
        }
    }

    [Fact]
    public void Create_TotalsFromMinimumToSeveralChunks_AllChunksContiguousBoundedAndExact()
    {
        const int chunkSize = 100;
        const int minLineSize = 5;

        for (var total = minLineSize; total <= 5 * chunkSize; total++)
        {
            var plan = ChunkPlan.Create(total, chunkSize, minLineSize);

            long offset = 0;
            for (long i = 0; i < plan.Count; i++)
            {
                Assert.Equal(offset, plan.OffsetOf(i));
                Assert.InRange(plan.SizeOf(i), minLineSize, chunkSize + minLineSize - 1);
                offset += plan.SizeOf(i);
            }

            Assert.Equal(total, offset);
        }
    }
}
