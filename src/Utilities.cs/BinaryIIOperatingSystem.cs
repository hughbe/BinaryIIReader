using System;

namespace BinaryIIReader.Utilities;

/// <summary>
/// Operating system identifier used in the Binary II header's
/// operating system type byte.
/// </summary>
public enum BinaryIIOperatingSystem : byte
{
    /// <summary>
    /// ProDOS or SOS (value $00).
    /// </summary>
    ProDOSorSOS = 0x00,

    /// <summary>
    /// DOS 3.3 (value $01).
    /// </summary>
    Dos33 = 0x01,

    /// <summary>
    /// Reserved (value $02).
    /// </summary>
    Reserved02 = 0x02,

    /// <summary>
    /// DOS 3.2 or DOS 3.1 (value $03).
    /// </summary>
    Dos32Or31 = 0x03,

    /// <summary>
    /// Apple II Pascal (value $04).
    /// </summary>
    AppleIIPascal = 0x04,

    /// <summary>
    /// Macintosh MFS (value $05).
    /// </summary>
    MacMfs = 0x05,

    /// <summary>
    /// Macintosh HFS (value $06).
    /// </summary>
    MacHfs = 0x06,

    /// <summary>
    /// Lisa Filing System (value $07).
    /// </summary>
    Lisa = 0x07,

    /// <summary>
    /// Apple CP/M (value $08).
    /// </summary>
    AppleCpm = 0x08,

    /// <summary>
    /// Reserved / returned by the GS/OS Character FST (value $09).
    /// </summary>
    Reserved09 = 0x09,

    /// <summary>
    /// MS-DOS (value $0A).
    /// </summary>
    MsDos = 0x0A,

    /// <summary>
    /// High Sierra (CD-ROM) (value $0B).
    /// </summary>
    HighSierra = 0x0B,

    /// <summary>
    /// ISO 9660 (CD-ROM) (value $0C).
    /// </summary>
    Iso9660 = 0x0C,

    /// <summary>
    /// AppleShare (value $0D).
    /// </summary>
    AppleShare = 0x0D,

    /// <summary>
    /// Unknown/other (not defined in the spec).
    /// </summary>
    Unknown = 0xFF
}
