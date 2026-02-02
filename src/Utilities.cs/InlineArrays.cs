using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace BinaryIIReader.Utilities;

/// <summary>
/// An inline array of 3 bytes.
/// </summary>
[InlineArray(Size)]
public struct ByteArray3
{
    /// <summary>
    /// The size of the array in bytes.
    /// </summary>
    public const int Size = 3;

    private byte _element0;

    /// <summary>
    /// Initializes a new instance of the <see cref="ByteArray3"/> struct.
    /// </summary>
    public ByteArray3(ReadOnlySpan<byte> data)
    {
        if (data.Length != Size)
        {
            throw new ArgumentException($"Data must be {Size} bytes in length.", nameof(data));
        }

        data.CopyTo(AsSpan());
    }

    /// <summary>
    /// Gets a span over the elements of the array.
    /// </summary>   
    public Span<byte> AsSpan() =>
        MemoryMarshal.CreateSpan(ref _element0, Size);
}

/// <summary>
/// An inline array of 21 bytes.
/// </summary>
[InlineArray(Size)]
public struct ByteArray21
{
    /// <summary>
    /// The size of the array in bytes.
    /// </summary>
    public const int Size = 21;

    private byte _element0;

    /// <summary>
    /// Initializes a new instance of the <see cref="ByteArray21"/> struct.
    /// </summary>
    public ByteArray21(ReadOnlySpan<byte> data)
    {
        if (data.Length != Size)
        {
            throw new ArgumentException($"Data must be {Size} bytes in length.", nameof(data));
        }

        data.CopyTo(AsSpan());
    }

    /// <summary>
    /// Gets a span over the elements of the array.
    /// </summary>   
    public Span<byte> AsSpan() =>
        MemoryMarshal.CreateSpan(ref _element0, Size);
}

/// <summary>
/// An inline array of 64 bytes.
/// </summary>
[InlineArray(Size)]
public struct ByteArray64
{
    /// <summary>
    /// The size of the array in bytes.
    /// </summary>
    public const int Size = 64;

    private byte _element0;

    /// <summary>
    /// Initializes a new instance of the <see cref="ByteArray64"/> struct.
    /// </summary>
    public ByteArray64(ReadOnlySpan<byte> data)
    {
        if (data.Length != Size)
        {
            throw new ArgumentException($"Data must be {Size} bytes in length.", nameof(data));
        }

        data.CopyTo(AsSpan());
    }

    /// <summary>
    /// Gets a span over the elements of the array.
    /// </summary>   
    public Span<byte> AsSpan() =>
        MemoryMarshal.CreateSpan(ref _element0, Size);
}
