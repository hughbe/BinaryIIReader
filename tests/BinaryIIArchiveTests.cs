using System.Diagnostics;
using System.Security.Cryptography;

namespace BinaryIIReader.Tests;

public class BinaryIIArchiveTests
{
    public static TheoryData<string> DiskImages =>
    [
        "ftp.apple.asimov.net/images/communications/bbs/TIC.DEMO.SHK",
        "ftp.apple.asimov.net/images/communications/PHREAK.AWAY.2.1.SHK",
        "sembiance.com/fileFormatSamples/archive/binary2/a2fter.bxy",
        "sembiance.com/fileFormatSamples/archive/binary2/BImage.bny",
        "sembiance.com/fileFormatSamples/archive/binary2/COUNTY_CARNIVAL.prog",
        "sembiance.com/fileFormatSamples/archive/binary2/CUBIT.prog",
        "sembiance.com/fileFormatSamples/archive/binary2/FRAZZLE.prog",
        "sembiance.com/fileFormatSamples/archive/binary2/guardian.prog",
        "sembiance.com/fileFormatSamples/archive/binary2/lib.bny",
        "sembiance.com/fileFormatSamples/archive/binary2/MINE_SWEEP.prog",
        "sembiance.com/fileFormatSamples/archive/binary2/RASTER.BLASTER.prog",
        "sembiance.com/fileFormatSamples/archive/binary2/REPTON.prog",
        "sembiance.com/fileFormatSamples/archive/binary2/RIBBIT.prog",
        "sembiance.com/fileFormatSamples/archive/binary2/SABOTAGE.prog",
        "sembiance.com/fileFormatSamples/archive/binary2/SUPER.PUCKMAN.prog",
    ];

    [Theory]
    [MemberData(nameof(DiskImages))]
    public void Ctor_Stream(string archiveName)
    {
        var filePath = Path.Combine("Samples", archiveName);
        using var stream = File.OpenRead(filePath);
        var archive = new BinaryIIArchive(stream);
        
        // Verify the archive has at least one entry
        Assert.NotEmpty(archive.Entries);
        Assert.True(archive.Count >= 1);
    }

    [Theory]
    [MemberData(nameof(DiskImages))]
    public void Entries_FilesToFollowIsConsistent(string archiveName)
    {
        var filePath = Path.Combine("Samples", archiveName);
        using var stream = File.OpenRead(filePath);
        var archive = new BinaryIIArchive(stream);

        // Verify FilesToFollow decrements correctly for each entry
        for (int i = 0; i < archive.Count; i++)
        {
            var entry = archive[i];
            int expectedFilesToFollow = archive.Count - i - 1;
            Assert.Equal(expectedFilesToFollow, entry.Header.FilesToFollow);
        }
    }

    [Theory]
    [MemberData(nameof(DiskImages))]
    public void Entries_LastEntryHasZeroFilesToFollow(string archiveName)
    {
        var filePath = Path.Combine("Samples", archiveName);
        using var stream = File.OpenRead(filePath);
        var archive = new BinaryIIArchive(stream);

        // The last entry should always have FilesToFollow == 0
        var lastEntry = archive[archive.Count - 1];
        Assert.Equal(0, lastEntry.Header.FilesToFollow);
    }

    [Theory]
    [MemberData(nameof(DiskImages))]
    public void Entries_CanReadData(string archiveName)
    {
        var filePath = Path.Combine("Samples", archiveName);
        using var stream = File.OpenRead(filePath);
        var archive = new BinaryIIArchive(stream);

        // Verify we can read data from each entry
        foreach (var entry in archive)
        {
            byte[] data = entry.GetData();
            Assert.Equal((int)entry.Header.FileLength, data.Length);
        }
    }

    [Theory]
    [MemberData(nameof(DiskImages))]
    public void Entries_CanReadDataToStream(string archiveName)
    {
        var filePath = Path.Combine("Samples", archiveName);
        using var stream = File.OpenRead(filePath);
        var archive = new BinaryIIArchive(stream);

        // Verify we can read data from each entry to a stream
        foreach (var entry in archive)
        {
            using var memoryStream = new MemoryStream();
            int bytesWritten = entry.GetData(memoryStream);
            Assert.Equal((int)entry.Header.FileLength, bytesWritten);
            Assert.Equal((int)entry.Header.FileLength, memoryStream.Length);
        }
    }

    [Theory]
    [MemberData(nameof(DiskImages))]
    public void Entries_GetDataMethodsReturnSameContent(string archiveName)
    {
        var filePath = Path.Combine("Samples", archiveName);
        using var stream = File.OpenRead(filePath);
        var archive = new BinaryIIArchive(stream);

        // Verify both GetData methods return the same content
        foreach (var entry in archive)
        {
            byte[] directData = entry.GetData();
            
            using var memoryStream = new MemoryStream();
            entry.GetData(memoryStream);
            byte[] streamData = memoryStream.ToArray();

            Assert.Equal(directData, streamData);
        }
    }

    [Theory]
    [MemberData(nameof(DiskImages))]
    public void Archive_IsEnumerable(string archiveName)
    {
        var filePath = Path.Combine("Samples", archiveName);
        using var stream = File.OpenRead(filePath);
        var archive = new BinaryIIArchive(stream);

        // Verify we can enumerate the archive
        int count = 0;
        foreach (var entry in archive)
        {
            Assert.NotNull(entry);
            count++;
        }
        Assert.Equal(archive.Count, count);
    }

    [Theory]
    [MemberData(nameof(DiskImages))]
    public void Archive_IndexerReturnsCorrectEntry(string archiveName)
    {
        var filePath = Path.Combine("Samples", archiveName);
        using var stream = File.OpenRead(filePath);
        var archive = new BinaryIIArchive(stream);

        // Verify indexer returns same entries as Entries collection
        for (int i = 0; i < archive.Count; i++)
        {
            Assert.Same(archive.Entries[i], archive[i]);
        }
    }
}