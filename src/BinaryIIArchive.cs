using System.Collections;
using System.Collections.ObjectModel;

namespace BinaryIIReader;

/// <summary>
/// Represents a Binary II archive that can contain one or more files.
/// </summary>
/// <remarks>
/// Binary II files can hold multiple disk files in a series of header/data pairs.
/// Each header's "files to follow" byte indicates how many files remain after it.
/// The data areas following each header are padded to 128-byte boundaries.
/// </remarks>
public class BinaryIIArchive : IReadOnlyList<BinaryIIEntry>
{
    private readonly Stream _stream;
    private readonly List<BinaryIIEntry> _entries;
    private ReadOnlyCollection<BinaryIIEntry>? _readOnlyEntries;

    /// <summary>
    /// Gets the number of entries in the archive.
    /// </summary>
    public int Count => _entries.Count;

    /// <summary>
    /// Gets the entry at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index of the entry to get.</param>
    /// <returns>The entry at the specified index.</returns>
    public BinaryIIEntry this[int index] => _entries[index];

    /// <summary>
    /// Gets all entries in the archive.
    /// </summary>
    public ReadOnlyCollection<BinaryIIEntry> Entries => _readOnlyEntries ??= _entries.AsReadOnly();

    /// <summary>
    /// Initializes a new instance of the <see cref="BinaryIIArchive"/> class.
    /// </summary>
    /// <param name="stream">The stream representing the Binary II archive.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="stream"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown if the stream is not seekable or readable, or if it contains invalid Binary II data.</exception>
    public BinaryIIArchive(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        if (!stream.CanSeek || !stream.CanRead)
        {
            throw new ArgumentException("Stream must be seekable and readable.", nameof(stream));
        }

        _stream = stream;
        _entries = [];

        ReadEntries();
    }

    private void ReadEntries()
    {
        var currentOffset = _stream.Position;
        Span<byte> headerBuffer = stackalloc byte[BinaryIIHeader.Size];

        while (true)
        {
            _stream.Position = currentOffset;

            // Try to read a header
            int bytesRead = _stream.Read(headerBuffer);
            if (bytesRead == 0)
            {
                // End of stream - no more entries
                break;
            }

            if (bytesRead != BinaryIIHeader.Size)
            {
                if (_entries.Count == 0)
                {
                    throw new ArgumentException("Stream is too small to contain a valid Binary II archive.", nameof(_stream));
                }

                // Partial header at end - stop reading
                break;
            }

            // Check if this looks like a Binary II header
            if (!BinaryIIHeader.IsBinaryII(headerBuffer))
            {
                if (_entries.Count == 0)
                {
                    throw new ArgumentException("Stream does not contain a valid Binary II archive.", nameof(_stream));
                }

                // Not a valid header - stop reading
                break;
            }

            // IsBinaryII already validated signature and ID byte, skip re-validation.
            var header = new BinaryIIHeader(headerBuffer, validate: false);
            long dataOffset = currentOffset + BinaryIIHeader.Size;

            // Pre-allocate the list on the first entry using FilesToFollow.
            if (_entries.Count == 0)
            {
                _entries.Capacity = header.FilesToFollow + 1;
            }

            var entry = new BinaryIIEntry(_stream, header, dataOffset);
            _entries.Add(entry);

            // Move to the next entry (header + data padded to 128-byte boundary)
            currentOffset += header.TotalEntrySize;

            // If FilesToFollow is 0, this is the last entry
            if (header.FilesToFollow == 0)
            {
                break;
            }
        }

        if (_entries.Count == 0)
        {
            throw new ArgumentException("Stream does not contain any valid Binary II entries.", nameof(_stream));
        }
    }

    /// <summary>
    /// Returns an enumerator that iterates through the entries.
    /// </summary>
    /// <returns>An enumerator for the entries.</returns>
    public IEnumerator<BinaryIIEntry> GetEnumerator() => _entries.GetEnumerator();

    /// <summary>
    /// Returns an enumerator that iterates through the entries.
    /// </summary>
    /// <returns>An enumerator for the entries.</returns>
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
