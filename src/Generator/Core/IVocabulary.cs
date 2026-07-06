namespace Generator.Core;

internal interface IVocabulary
{
    int ShortestWordLength { get; }

    string Pick(Random random);

    string PickExact(Random random, int byteLength);
}
