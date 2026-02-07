using System.Buffers.Binary;
using System.Diagnostics;
using System.Text;
using BinaryIIReader.Utilities;
using ProDosVolumeReader;

namespace BinaryIIReader;

/// <summary>
/// Represents a Binary II header block.
/// Binary II is a wrapper format for ProDOS files, typically used for file transfers.
/// </summary>
public readonly struct BinaryIIHeader
{
    /// <summary>
    /// The size of the Binary II header in bytes.
    /// </summary>
    public const int Size = 128;

    /// <summary>
    /// Gets the Binary II signature byte at offset 0x12.
    /// </summary>
    private const byte ExpectedIDByte = 0x02;

    /// <summary>
    /// Gets the Binary II signature bytes.
    /// </summary>
    public ByteArray3 IDBytes { get; }

    /// <summary>
    /// Gets the ProDOS access byte.
    /// </summary>
    public FileAccessFlags AccessCode { get; }

    /// <summary>
    /// Gets the ProDOS file type.
    /// </summary>
    public FileType FileType { get; }

    /// <summary>
    /// Gets the ProDOS auxiliary type.
    /// </summary>
    public ushort AuxType { get; }

    /// <summary>
    /// Gets the ProDOS storage type.
    /// </summary>
    public StorageType StorageType { get; }

    /// <summary>
    /// Gets the size of the file in 512-byte blocks (includes ProDOS overhead).
    /// </summary>
    public ushort SizeInBlocks { get; }

    /// <summary>
    /// Gets the ProDOS modification date.
    /// </summary>
    public ushort ModificationDate { get; }

    /// <summary>
    /// Gets the ProDOS modification time.
    /// </summary>
    public ushort ModificationTime { get; }

    /// <summary>
    /// Gets the ProDOS creation date.
    /// </summary>
    public ushort CreationDate { get; }

    /// <summary>
    /// Gets the ProDOS creation time.
    /// </summary>
    public ushort CreationTime { get; }

    /// <summary>
    /// Gets the ID byte ($02).
    /// </summary>
    public byte IdByte { get; }

    /// <summary>
    /// Gets the reserved byte.
    /// </summary>
    public byte Reserved1 { get; }

    /// <summary>
    /// Gets the length of the file in bytes.
    /// </summary>
    public uint FileLength { get; }

    /// <summary>
    /// Gets the file name.
    /// </summary>
    public BinaryIIFileName FileName { get; }

    /// <summary>
    /// Gets the reserved bytes.
    /// </summary>
    public ByteArray21 Reserved2 { get; }

    /// <summary>
    /// Gets the GS/OS auxiliary type high word.
    /// </summary>
    public ushort GsosAuxTypeHigh { get; }

    /// <summary>
    /// Gets the GS/OS access high byte.
    /// </summary>
    public byte GsosAccessHigh { get; }

    /// <summary>
    /// Gets the GS/OS file type high byte.
    /// </summary>
    public byte GsosFileTypeHigh { get; }

    /// <summary>
    /// Gets the GS/OS storage type high byte.
    /// </summary>
    public byte GsosStorageTypeHigh { get; }

    /// <summary>
    /// Gets the GS/OS file size in blocks high word.
    /// </summary>
    public ushort GsosSizeInBlocksHigh { get; }

    /// <summary>
    /// Gets the GS/OS EOF high byte.
    /// </summary>
    public byte GsosEofHigh { get; }

    /// <summary>
    /// Gets the disk space needed for all files in this archive (set in first entry only).
    /// </summary>
    public uint DiskSpaceNeeded { get; }

    /// <summary>
    /// Gets the operating system type.
    /// </summary>
    public BinaryIIOperatingSystem OperatingSystemType { get; }

    /// <summary>
    /// Gets the native file type (16 bits of OS-specific type data).
    /// </summary>
    public ushort NativeFileType { get; }

    /// <summary>
    /// Gets the phantom file flag.
    /// </summary>
    public byte PhantomFileFlag { get; }

    /// <summary>
    /// Gets the data flags (indicates compressed/encrypted/sparse).
    /// </summary>
    public BinaryIIDataFlags DataFlags { get; }

    /// <summary>
    /// Gets the version number ($00 or $01).
    /// </summary>
    public byte Version { get; }

    /// <summary>
    /// Gets the number of files to follow (including phantoms).
    /// </summary>
    public byte FilesToFollow { get; }

    // Field offsets within the 128-byte header.
    private const int OffsetIDBytes = 0x00;       // 3 bytes: $0A $47 $4C
    private const int OffsetAccessCode = 0x03;    // 1 byte
    private const int OffsetFileType = 0x04;      // 1 byte
    private const int OffsetAuxType = 0x05;       // 2 bytes
    private const int OffsetStorageType = 0x07;   // 1 byte
    private const int OffsetSizeInBlocks = 0x08;  // 2 bytes
    private const int OffsetModDate = 0x0A;       // 2 bytes
    private const int OffsetModTime = 0x0C;       // 2 bytes
    private const int OffsetCreateDate = 0x0E;    // 2 bytes
    private const int OffsetCreateTime = 0x10;    // 2 bytes
    private const int OffsetIdByte = 0x12;        // 1 byte: $02
    private const int OffsetReserved1 = 0x13;     // 1 byte
    private const int OffsetFileLength = 0x14;    // 3 bytes (24-bit)
    private const int OffsetFileName = 0x17;      // 65 bytes
    private const int OffsetReserved2 = 0x58;     // 21 bytes
    private const int OffsetGsosAuxType = 0x6D;   // 2 bytes
    private const int OffsetGsosAccess = 0x6F;    // 1 byte
    private const int OffsetGsosFileType = 0x70;  // 1 byte
    private const int OffsetGsosStorage = 0x71;   // 1 byte
    private const int OffsetGsosBlocks = 0x72;    // 2 bytes
    private const int OffsetGsosEof = 0x74;       // 1 byte
    private const int OffsetDiskSpace = 0x75;     // 4 bytes
    private const int OffsetOsType = 0x79;        // 1 byte
    private const int OffsetNativeType = 0x7A;    // 2 bytes
    private const int OffsetPhantom = 0x7C;       // 1 byte
    private const int OffsetDataFlags = 0x7D;     // 1 byte
    private const int OffsetVersion = 0x7E;       // 1 byte
    private const int OffsetFilesToFollow = 0x7F;  // 1 byte

    /// <summary>
    /// Initializes a new instance of the <see cref="BinaryIIHeader"/> struct.
    /// </summary>
    /// <param name="data">The raw data for the Binary II header.</param>
    /// <exception cref="ArgumentException">Thrown if the data is invalid.</exception>
    public BinaryIIHeader(ReadOnlySpan<byte> data) : this(data, validate: true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BinaryIIHeader"/> struct.
    /// When <paramref name="validate"/> is false, signature and ID byte checks are
    /// skipped (the caller must have already verified via <see cref="IsBinaryII"/>).
    /// </summary>
    internal BinaryIIHeader(ReadOnlySpan<byte> data, bool validate)
    {
        if (data.Length != Size)
        {
            throw new ArgumentException($"Data length must be exactly {Size} bytes.", nameof(data));
        }

        // Structure documented in https://web.archive.org/web/20191230233410/http://apple2online.com/web_documents/ft_e0.8000_binary_ii.pdf
        // and https://ciderpress2.com/formatdoc/Binary2-notes.html

        // These three bytes are always $0A $47 $4C for identification purposes,
        // so programs may recognize Binary II files as they are received.
        IDBytes = new ByteArray3(data.Slice(OffsetIDBytes, ByteArray3.Size));

        if (validate && (data[OffsetIDBytes] != 0x0A || data[OffsetIDBytes + 1] != 0x47 || data[OffsetIDBytes + 2] != 0x4C))
        {
            throw new ArgumentException("Invalid Binary II signature bytes.", nameof(data));
        }

        // ProDOS 8 access byte.
        AccessCode = (FileAccessFlags)data[OffsetAccessCode];

        // ProDOS 8 file type.
        FileType = (FileType)data[OffsetFileType];

        // ProDOS 8 auxiliary type.
        AuxType = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(OffsetAuxType, 2));

        // ProDOS 8 storage type value.
        StorageType = (StorageType)data[OffsetStorageType];

        // The size of the file in 512-byte blocks.
        SizeInBlocks = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(OffsetSizeInBlocks, 2));

        // Date of modification, in ProDOS 8 compressed format.
        ModificationDate = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(OffsetModDate, 2));

        // Time of modification, in ProDOS 8 compressed format.
        ModificationTime = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(OffsetModTime, 2));

        // Date of creation, in ProDOS 8 compressed format.
        CreationDate = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(OffsetCreateDate, 2));

        // Time of creation, in ProDOS 8 compressed format.
        CreationTime = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(OffsetCreateTime, 2));

        // A fourth ID byte. This must always be $02.
        IdByte = data[OffsetIdByte];

        if (validate && IdByte != ExpectedIDByte)
        {
            throw new ArgumentException("Invalid Binary II ID byte.", nameof(data));
        }

        // Reserved, must be set to zero.
        Reserved1 = data[OffsetReserved1];

        // The end-of-file value for the file (low byte first, 24-bit).
        FileLength = (uint)(data[OffsetFileLength] | (data[OffsetFileLength + 1] << 8) | (data[OffsetFileLength + 2] << 16));

        // Pascal string containing the ASCII filename or partial pathname of this
        // file in ProDOS 8 format. The string cannot be longer than 64 characters.
        // Pascal string containing the ASCII value of the native filename.
        // This string may not be longer than 48 characters, and will not be present
        // if the length byte of File Name (+023) is larger than 15 ($0F). If this
        // field is specified, the File Name field must contain a filename, not a
        // partial pathname.
        FileName = new BinaryIIFileName(data.Slice(OffsetFileName, BinaryIIFileName.Size));

        // Reserved. These bytes must be set to zero for future compatibility.
        Reserved2 = new ByteArray21(data.Slice(OffsetReserved2, ByteArray21.Size));

        // The high word of the file's GS/OS auxiliary type.
        GsosAuxTypeHigh = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(OffsetGsosAuxType, 2));

        // The high byte of the file's GS/OS access word.
        GsosAccessHigh = data[OffsetGsosAccess];

        // The high byte of the file's GS/OS file type.
        GsosFileTypeHigh = data[OffsetGsosFileType];

        // The high byte of the file's GS/OS storage type.
        GsosStorageTypeHigh = data[OffsetGsosStorage];

        // The high word of the GS/OS file's size in 512-byte blocks
        GsosSizeInBlocksHigh = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(OffsetGsosBlocks, 2));

        // The high byte of the file's GS/OS EOF value.
        GsosEofHigh = data[OffsetGsosEof];

        //The number of 512-byte disk blocks the files inside the Binary II file
        // will occupy after they've been removed from the Binary II file.
        // (The format of a Binary II file containing multiple files is described
        // later in this Note.) If the number is zero, the creator of the Binary
        // II file didn't bother to calculate the space needed. This value must
        // be placed in the file information header for the first file inside the
        // Binary II file; it can be set to zero in subsequent headers. A downloading
        // program can inspect Disk Space and abort the transfer immediately if
        // there isn't enough free space on the disk.
        DiskSpaceNeeded = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(OffsetDiskSpace, 4));

        // This value indicates the native operating system of the file:
        // $00 ProDOS or SOS
        // $01 DOS 3.3
        // $02 Reserved
        // $03 DOS 3.2 or DOS 3.1
        // $04 Apple II Pascal
        // $05 Macintosh MFS
        // $06 Macintosh HFS
        // $07 Lisa Filing System
        // $08 Apple CP/M
        // $09 Reserved (returned by the GS/OS Character FST)
        // $0A MS-DOS
        // $0B High Sierra (CD-ROM)
        // $0C ISO 9660 (CD-ROM)
        // $0D AppleShare
        // Note this list is slightly different (in the first three entries)
        // from the standard GS/OS file system ID list. A GS/OS
        // communication program should not place a zero in this field
        // unless the file's native file system truly is ProDOS. The file's
        // native file system is returned in the file_sys_id parameter
        // from the GetDirEntry call.
        OperatingSystemType = (BinaryIIOperatingSystem)data[OffsetOsType];

        // This has meaning only if OS Type is non-zero. If so, it is set
        // to the actual file type code assigned to the file by it's native
        // operating system. (Some operating systems, such as MS-DOS
        // and CP/M, do not use file type codes, however.) Contrast this
        // with the File Type at +004, which is the closest equivalent
        // ProDOS file type. The Native File Type is needed to
        // distinguish files which have the same ProDOS file type, but
        // which may have different file types in their native operating
        // system. Note that if the file type code is only one byte long
        // (the usual case), the high-order byte of Native File Type is set
        // to zero.
        NativeFileType = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(OffsetNativeType, 2));

        // This byte indicates whether a receiver of the Binary II file
        // should save the file which follows (flag is zero) or ignore it
        // (flag is non-zero). It is anticipated that some communication
        // programs will use phantom files to pass non-essential
        // explanatory notes or encoded information which would be
        // understood only by a receiver using the same communication
        // program. Such programs must not rely on receiving a
        // phantom file, however, since this would mean they couldn't
        // handle Binary II files created by other communication
        // programs. Phantom Files may also be used to pass extended
        // file attributes when available.
        // The first two bytes in a phantom file must contain an ID code
        // unique to the communication program, or a universal identifier
        // concerning the contents of the phantom file. Developers must
        // obtain ID codes from Gary Little to ensure uniqueness (see the
        // beginning of this Note for his address). Here is a current list
        // of approved ID codes for phantom files used by Apple II
        // communication programs:
        // $00 $00 ASCII text terminated with a zero byte.
        // $00 $01 Point-to-Point
        // $00 $02 Tele-Master Communications System
        // $00 $03 ProTERM
        // $00 $04 Modem MGR
        // $00 $05 CommWorks
        // $00 $06 MouseTalk
        // $01 $00 Option_list data (see later in this Note).
        PhantomFileFlag = data[OffsetPhantom];

        // Bit 7: 1 = file is compressed.
        // Bit 6: 1 = file is encrypted
        // Bits 5-1: Reserved
        // Bit 0: 1 = file is sparse
        // A Binary II downloading program can examine this byte and
        // warn the user that the file must be expanded, decrypted or
        // unpacked. The person uploading a Binary II file may use any
        // convenient method for compressing, encrypting, or packing
        // the file but is responsible for providing instructions on how to
        // restore the file to its original state.
        DataFlags = (BinaryIIDataFlags)data[OffsetDataFlags];

        // This release of Binary II has a version number of $01.
        Version = data[OffsetVersion];

        if (validate && Version > 1)
        {
            throw new ArgumentException($"Unsupported Binary II version: {Version}.", nameof(data));
        }

        // An appealing feature of Binary II is that a single Binary II file
        // can hold multiple disk files, making it easy to keep a group of
        // related files "glued" together when they're sent to a host. This
        // byte contains the number of files in this Binary II file that are
        // behind it. If this is the first file in a Binary II file containing
        // three disk files, this byte would be $02. The second disk file
        // in the same Binary II file would have a value of $01 in this
        // parameter, and the last would have value $00. This count tells
        // the Binary II downloading program how many files are
        // remaining. If any phantom files are included, they must be
        // included in this count.
        FilesToFollow = data[OffsetFilesToFollow];
    }

    /// <summary>
    /// Gets the total size of this entry including the header and file data, padded to 128-byte boundary.
    /// </summary>
    public int TotalEntrySize
    {
        get
        {
            // Header (128 bytes) + file data padded to 128-byte boundary
            int paddedFileLength = ((int)FileLength + 127) & ~127;
            return Size + paddedFileLength;
        }
    }

    /// <summary>
    /// Checks if the given data starts with a Binary II header signature.
    /// </summary>
    /// <param name="data">The data to check.</param>
    /// <returns>True if the data starts with a Binary II signature; otherwise, false.</returns>
    public static bool IsBinaryII(ReadOnlySpan<byte> data)
    {
        // Check length, signature bytes $0A $47 $4C, and ID byte $02 at offset $12.
        return data.Length >= Size
            && data[0] == 0x0A
            && data[1] == 0x47
            && data[2] == 0x4C
            && data[OffsetIdByte] == ExpectedIDByte;
    }
}
