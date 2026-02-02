using BenchmarkDotNet.Attributes;
using BinaryIIReader;

namespace BinaryIIReader.Benchmarks;

/// <summary>
/// Benchmarks for reading and enumerating Binary II archives.
/// </summary>
[MemoryDiagnoser]
[ShortRunJob]
public class BinaryIIArchiveBenchmarks
{
    private byte[] _smallArchiveData = null!;
    private byte[] _mediumArchiveData = null!;
    private byte[] _largeArchiveData = null!;

    // Small archive
    private const string SmallArchivePath = "Samples/sembiance.com/fileFormatSamples/archive/binary2/CUBIT.prog";
    // Medium archive
    private const string MediumArchivePath = "Samples/sembiance.com/fileFormatSamples/archive/binary2/lib.bny";
    // Larger archive for stress testing
    private const string LargeArchivePath = "Samples/sembiance.com/fileFormatSamples/archive/binary2/BImage.bny";

    [GlobalSetup]
    public void Setup()
    {
        _smallArchiveData = File.ReadAllBytes(SmallArchivePath);
        _mediumArchiveData = File.ReadAllBytes(MediumArchivePath);
        _largeArchiveData = File.ReadAllBytes(LargeArchivePath);
    }

    [Benchmark(Description = "Parse archive headers (small)")]
    public BinaryIIArchive ParseHeaders_Small()
    {
        using var stream = new MemoryStream(_smallArchiveData);
        return new BinaryIIArchive(stream);
    }

    [Benchmark(Description = "Parse archive headers (medium)")]
    public BinaryIIArchive ParseHeaders_Medium()
    {
        using var stream = new MemoryStream(_mediumArchiveData);
        return new BinaryIIArchive(stream);
    }

    [Benchmark(Description = "Parse archive headers (large)")]
    public BinaryIIArchive ParseHeaders_Large()
    {
        using var stream = new MemoryStream(_largeArchiveData);
        return new BinaryIIArchive(stream);
    }

    [Benchmark(Description = "Extract all data (small)")]
    public long ExtractAllData_Small()
    {
        using var stream = new MemoryStream(_smallArchiveData);
        var archive = new BinaryIIArchive(stream);
        long totalBytes = 0;
        foreach (var entry in archive.Entries)
        {
            var data = entry.GetData();
            totalBytes += data.Length;
        }
        return totalBytes;
    }

    [Benchmark(Description = "Extract all data (medium)")]
    public long ExtractAllData_Medium()
    {
        using var stream = new MemoryStream(_mediumArchiveData);
        var archive = new BinaryIIArchive(stream);
        long totalBytes = 0;
        foreach (var entry in archive.Entries)
        {
            var data = entry.GetData();
            totalBytes += data.Length;
        }
        return totalBytes;
    }

    [Benchmark(Description = "Extract all data (large)")]
    public long ExtractAllData_Large()
    {
        using var stream = new MemoryStream(_largeArchiveData);
        var archive = new BinaryIIArchive(stream);
        long totalBytes = 0;
        foreach (var entry in archive.Entries)
        {
            var data = entry.GetData();
            totalBytes += data.Length;
        }
        return totalBytes;
    }
}
