namespace BinaryIIReader.Utilities;

/// <summary>
/// Represents the data flags for a Binary II file entry.
/// </summary>
[Flags]
public enum BinaryIIDataFlags : byte
{
    /// <summary>
    /// No special flags set.
    /// </summary>
    None = 0,

    /// <summary>
    /// The file is sparse (bit 0).
    /// </summary>
    Sparse = 1 << 0,

    /// <summary>
    /// The file is encrypted (bit 6).
    /// </summary>
    Encrypted = 1 << 6,

    /// <summary>
    /// The file is compressed (bit 7).
    /// </summary>
    Compressed = 1 << 7,
}
