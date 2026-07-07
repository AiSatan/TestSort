using Generator.Core;
using Generator.Core.Chunk;
using Generator.Internal;
using Tests.Helpers;
using GeneratedText = Tests.Helpers.GeneratedText;

namespace Tests.Integration;

[Trait("Category", "Integration")]
public class GeneratorIntegrationTests : IDisposable
{
    private readonly TempDirectory _tempDir = new();

    public void Dispose()
    {
        _tempDir.Dispose();
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task Generate_SmallFile_AllLinesValid()
    {
        var output = _tempDir.NewFilePath();
        var options = new GeneratorOptions(output, 4096, 1024, 42);
        var vocabulary = new Vocabulary(42, 4096);
        var chunkGen = new ChunkGenerator(vocabulary);
        var generator = new FileGenerator(options, chunkGen);

        await generator.GenerateAsync();

        var fileInfo = new FileInfo(output);
        Assert.True(fileInfo.Exists);
        Assert.Equal(4096, fileInfo.Length);

        var content = await File.ReadAllBytesAsync(output);
        Assert.DoesNotContain((byte)0, content);
        GeneratedText.AssertValidLines(content);
    }

    [Fact]
    public async Task Generate_ExactChunkMultiple_CorrectSize()
    {
        var output = _tempDir.NewFilePath();
        var options = new GeneratorOptions(output, 2048, 1024, 42);
        var vocabulary = new Vocabulary(42, 2048);
        var chunkGen = new ChunkGenerator(vocabulary);
        var generator = new FileGenerator(options, chunkGen);

        await generator.GenerateAsync();

        var fileInfo = new FileInfo(output);
        Assert.Equal(2048, fileInfo.Length);
    }

    [Fact]
    public async Task Generate_WithSeed_Deterministic()
    {
        var output1 = _tempDir.NewFilePath();
        var output2 = _tempDir.NewFilePath();
        var opts1 = new GeneratorOptions(output1, 2048, 1024, 42);
        var opts2 = new GeneratorOptions(output2, 2048, 1024, 42);

        await new FileGenerator(opts1, new ChunkGenerator(new Vocabulary(42, 2048))).GenerateAsync();
        await new FileGenerator(opts2, new ChunkGenerator(new Vocabulary(42, 2048))).GenerateAsync();

        Assert.Equal(await File.ReadAllBytesAsync(output1), await File.ReadAllBytesAsync(output2));
    }

    [Fact]
    public async Task Generate_DuplicateStringParts_Exist()
    {
        var output = _tempDir.NewFilePath();
        const int smallSize = 1024;
        var options = new GeneratorOptions(output, smallSize, 256, 42);
        var vocabulary = new Vocabulary(42, smallSize);
        var chunkGen = new ChunkGenerator(vocabulary);
        var generator = new FileGenerator(options, chunkGen);

        await generator.GenerateAsync();

        GeneratedText.AssertContainsDuplicateStringParts(await File.ReadAllBytesAsync(output));
    }
}
