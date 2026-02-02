using System.Buffers;

namespace BinaryIIReader;

/// <summary>
/// Represents a single entry (file) within a Binary II archive.
/// </summary>
public class BinaryIIEntry
{
    private readonly Stream _stream;
    private readonly long _dataOffset;

    /// <summary>
    /// Gets the entry's header.
    /// </summary>
    public BinaryIIHeader Header { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="BinaryIIEntry"/> class.
    /// </summary>
    /// <param name="stream">The stream representing the Binary II archive.</param>
    /// <param name="header">The header for this entry.</param>
    /// <param name="dataOffset">The offset in the stream where the file data starts.</param>
    internal BinaryIIEntry(Stream stream, BinaryIIHeader header, long dataOffset)
    {
        _stream = stream;
        _dataOffset = dataOffset;
        Header = header;
    }

    /// <summary>
    /// Gets the file data as a byte array.
    /// </summary>
    /// <returns>A byte array containing the file data.</returns>
    public byte[] GetData()
    {
        byte[] data = new byte[Header.FileLength];
        _stream.Position = _dataOffset;
        int bytesRead = _stream.ReadAtLeast(data, (int)Header.FileLength, throwOnEndOfStream: false);
        if (bytesRead != Header.FileLength)
        {
            throw new InvalidOperationException($"Expected to read {Header.FileLength} bytes, but only read {bytesRead} bytes.");
        }

        return data;
    }

    /// <summary>
    /// Copies the file data to a stream.
    /// </summary>
    /// <param name="destination">The destination stream to write the file data to.</param>
    /// <returns>The number of bytes written to the destination stream.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="destination"/> is null.</exception>
    public int GetData(Stream destination)
    {
        ArgumentNullException.ThrowIfNull(destination);

        _stream.Position = _dataOffset;

        int remaining = (int)Header.FileLength;
        byte[] buffer = ArrayPool<byte>.Shared.Rent(81920);
        try
        {
            int totalBytesWritten = 0;
            while (remaining > 0)
            {
                int toRead = Math.Min(remaining, buffer.Length);
                int bytesRead = _stream.Read(buffer, 0, toRead);
                if (bytesRead == 0)
                {
                    throw new InvalidOperationException($"Expected to read {Header.FileLength} bytes, but only read {totalBytesWritten} bytes.");
                }

                destination.Write(buffer, 0, bytesRead);
                totalBytesWritten += bytesRead;
                remaining -= bytesRead;
            }

            return totalBytesWritten;
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }
}
