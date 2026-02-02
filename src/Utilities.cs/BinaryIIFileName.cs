using System.Diagnostics;
using System.Text;

namespace BinaryIIReader.Utilities;

/// <summary>
/// Represents a Binary II file name.
/// </summary>
public readonly struct BinaryIIFileName
{
    /// <summary>
    /// The size of the Binary II file name in bytes.
    /// </summary>
    public const int Size = 65;

    /// <summary>
    /// Gets the length of the file name.
    /// </summary>
    public byte Length { get; }

    /// <summary>
    /// Gets the file name bytes.
    /// </summary>
    public ByteArray64 RawData { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="BinaryIIFileName"/> struct.
    /// </summary>
    /// <param name="data">The data containing the Binary II file name.</param>
    /// <exception cref="ArgumentException">Thrown when the data is too small or contains an invalid length.</exception>
    public BinaryIIFileName(ReadOnlySpan<byte> data)
    {
        if (data.Length != Size)
        {
            throw new ArgumentException("data must be exactly 65 bytes long.", nameof(data));
        }

        int offset = 0;

        Length = data[offset];
        offset += 1;

        if (Length > 64)
        {
            throw new ArgumentException("Invalid Binary II file name length.", nameof(data));
        }

        RawData = new ByteArray64(data.Slice(offset, ByteArray64.Size));
        offset += ByteArray64.Size;

        Debug.Assert(offset == data.Length, "Did not consume all bytes for Binary II file name.");
    }

    /// <inheritdoc/>
    public override string ToString()
    {
        return Encoding.ASCII.GetString(RawData.AsSpan()[..Length]);
    }

    /// <summary>
    /// Gets the ProDOS file name (ASCII) from this Binary II file name.
    /// </summary>
    public string FileName => Encoding.ASCII.GetString(RawData.AsSpan()[..Length]);

    /// <summary>
    /// Gets the native file name when present. Returns null when the native
    /// file name field is not present (which is indicated when the ProDOS
    /// length byte is greater than 15).
    ///
    /// Layout of <see cref="RawData"/>: bytes 0-14 contain the ProDOS name
    /// (up to 15 bytes), byte 15 contains the length of the native name
    /// (0-48), and bytes 16-63 contain the native name data.
    /// </summary>
    public string? NativeFileName
    {
        get
        {
            if (Length > 15)
            {
                return null;
            }

            var span = RawData.AsSpan();
            byte nativeLen = span[15];
            if (nativeLen == 0)
            {
                return string.Empty;
            }

            int len = Math.Min((int)nativeLen, 48);
            return Encoding.ASCII.GetString(span.Slice(16, len));
        }
    }

    /// <summary>
    /// Performs an implicit conversion from <see cref="BinaryIIFileName"/> to <see cref="string"/>.
    /// </summary>
    /// <param name="fileName">The file name.</param>
    public static implicit operator string(BinaryIIFileName fileName) => fileName.ToString();
}
