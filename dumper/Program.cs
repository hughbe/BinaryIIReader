using Spectre.Console;
using Spectre.Console.Cli;
using BinaryIIReader;

public sealed class Program
{
    public static int Main(string[] args)
    {
        var app = new CommandApp<ExtractCommand>();
        app.Configure(config =>
        {
            config.SetApplicationName("binaryii-dumper");
            config.ValidateExamples();
        });

        return app.Run(args);
    }
}

sealed class ExtractSettings : CommandSettings
{
    [CommandArgument(0, "<input>")]
    public required string Input { get; init; }

    [CommandOption("-o|--output")]
    public string? Output { get; init; }
}

sealed class ExtractCommand : AsyncCommand<ExtractSettings>
{
    public override async Task<int> ExecuteAsync(CommandContext context, ExtractSettings settings, CancellationToken cancellationToken)
    {
        var input = new FileInfo(settings.Input);
        if (!input.Exists)
        {
            AnsiConsole.MarkupLine($"[red]Input file not found[/]: {input.FullName}");
            return -1;
        }

        var outputPath = settings.Output ?? Path.GetFileNameWithoutExtension(input.Name);
        var outputDir = new DirectoryInfo(outputPath);
        if (!outputDir.Exists)
        {
            outputDir.Create();
        }

        await using var stream = input.OpenRead();
        var archive = new BinaryIIArchive(stream);

        AnsiConsole.MarkupLine($"[cyan]Archive:[/] {input.Name}");
        AnsiConsole.MarkupLine($"[cyan]Total Entries:[/] {archive.Count}");
        AnsiConsole.MarkupLine($"[cyan]Output Directory:[/] {outputDir.FullName}");
        AnsiConsole.WriteLine();

        await AnsiConsole.Progress()
            .StartAsync(async ctx =>
            {
                var task = ctx.AddTask("[green]Extracting files[/]", maxValue: archive.Count);

                int entryIndex = 0;
                foreach (var entry in archive.Entries)
                {
                    var fileName = SanitizeName(entry.Header.FileName.ToString());

                    if (string.IsNullOrEmpty(fileName))
                    {
                        fileName = $"entry_{entryIndex}";
                    }

                    AnsiConsole.MarkupLine($"[yellow]Extracting:[/] {fileName}");
                    
                    // Show file metadata
                    var header = entry.Header;
                    AnsiConsole.MarkupLine($"  [dim]OS Type:[/] {header.OperatingSystemType}");
                    AnsiConsole.MarkupLine($"  [dim]Type:[/] 0x{header.FileType:X2}  [dim]Aux:[/] 0x{header.AuxType:X4}  [dim]Storage:[/] {header.StorageType}");
                    AnsiConsole.MarkupLine($"  [dim]File Length:[/] {header.FileLength} bytes");
                    AnsiConsole.MarkupLine($"  [dim]Files to Follow:[/] {header.FilesToFollow}");

                    if (header.DataFlags != 0)
                    {
                        AnsiConsole.MarkupLine($"  [dim]Data Flags:[/] {header.DataFlags}");
                    }

                    // Extract file data
                    var data = entry.GetData();
                    var dataPath = Path.Combine(outputDir.FullName, fileName);
                    await File.WriteAllBytesAsync(dataPath, data, cancellationToken);
                    AnsiConsole.MarkupLine($"  [dim]Data:[/] {dataPath} ({FormatSize(data.Length)})");

                    task.Increment(1);
                    entryIndex++;
                }
            });

        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine($"[green]Extraction complete[/]: {outputDir.FullName}");
        return 0;
    }

    private static string FormatSize(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB" };
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len = len / 1024;
        }
        return $"{len:0.##} {sizes[order]}";
    }

    private static string SanitizeName(string name)
    {
        var invalidChars = Path.GetInvalidFileNameChars();
        foreach (var invalidChar in invalidChars)
        {
            name = name.Replace(invalidChar, '_');
        }

        return name;
    }
}
