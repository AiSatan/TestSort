using Generator.Core;
using Generator.Core.Chunk;
using Generator.Internal;
using Tests.Helpers;

namespace Tests.Integration;

[Trait("Category", "Integration")]
public class FileGeneratorTests : IDisposable
{
    private readonly TempDirectory _tempDir = new();

    public void Dispose()
    {
        _tempDir.Dispose();
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task GenerateAsync_CreatesFileWithCorrectSize()
    {
        var output = _tempDir.NewFilePath();
        var options = new GeneratorOptions(output, 1024, 512, 42);
        var mock = new MockChunkGenerator(10, (span, _) => span.Fill((byte)'x'));
        var generator = new FileGenerator(options, mock);

        await generator.GenerateAsync();

        var fi = new FileInfo(output);
        Assert.True(fi.Exists);
        Assert.Equal(1024, fi.Length);
    }

    [Fact]
    public async Task GenerateAsync_CleansUpOutputOnFailure()
    {
        var output = _tempDir.NewFilePath();
        var options = new GeneratorOptions(output, 1024, 512, 42);
        var mock = new MockChunkGenerator(10, (_, _) => throw new InvalidOperationException("fail"));
        var generator = new FileGenerator(options, mock);

        await Assert.ThrowsAsync<InvalidOperationException>(() => generator.GenerateAsync());

        Assert.False(File.Exists(output));
    }

    [Fact]
    public async Task GenerateAsync_DeterministicWithSeed()
    {
        var out1 = _tempDir.NewFilePath();
        var out2 = _tempDir.NewFilePath();
        var opts1 = new GeneratorOptions(out1, 1024, 512, 42);
        var opts2 = new GeneratorOptions(out2, 1024, 512, 42);
        var mock = new MockChunkGenerator(10, (span, random) => random.NextBytes(span));

        await new FileGenerator(opts1, mock).GenerateAsync();
        await new FileGenerator(opts2, mock).GenerateAsync();

        Assert.Equal(await File.ReadAllBytesAsync(out1), await File.ReadAllBytesAsync(out2));
    }

    [Fact]
    public async Task GenerateAsync_CanceledToken_ThrowsAndCleansUp()
    {
        var output = _tempDir.NewFilePath();
        var options = new GeneratorOptions(output, 5000, 1024, 42);
        var mock = new MockChunkGenerator(10, (span, rng) => rng.NextBytes(span));

        var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new FileGenerator(options, mock).GenerateAsync(cts.Token));

        Assert.False(File.Exists(output));
    }

    [Fact]
    public async Task GenerateAsync_ExistingLargerFile_ReplacedWithExactSize()
    {
        var output = _tempDir.NewFilePath();
        await File.WriteAllBytesAsync(output, new byte[4096]);

        var options = new GeneratorOptions(output, 100, 1024, 42);
        var mock = new MockChunkGenerator(10, (span, _) => span.Fill((byte)'x'));

        await new FileGenerator(options, mock).GenerateAsync();

        Assert.Equal(100, new FileInfo(output).Length);
    }

    private sealed class MockChunkGenerator : IChunkGenerator
    {
        private readonly Action<Span<byte>, Random>? _fill;

        public MockChunkGenerator(int minLineBytes, Action<Span<byte>, Random>? fill = null)
        {
            MinLineBytes = minLineBytes;
            _fill = fill;
        }

        public int MinLineBytes { get; }

        public void Fill(Span<byte> chunk, Random random)
        {
            _fill?.Invoke(chunk, random);
        }
    }
}
