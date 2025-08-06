using Spectre.Console;
using System.CommandLine;

namespace PocConsole;

internal class Program
{
    static async Task Main(string[] args)
    {
        var inputOption = new Option<DirectoryInfo?>("--input", "-i")
        {
            Description = "Input folder"
        };

        var outputOption = new Option<DirectoryInfo?>("--output", "-o")
        {
            Description = "Output folder"
        };

        var solutionNameOption = new Option<string?>("--solution-name", "-s")
        {
            Description = "Solution name"
        };

        var includeTestsOption = new Option<bool>("--include-unit-tests", "-t")
        {
            Description = "Include unit tests if specified"
        };

        var root = new RootCommand("Create Vertical Slice Architecture solution")
        {
            inputOption,
            outputOption,
            solutionNameOption,
            includeTestsOption
        };

        root.SetAction(parseResult => ShowConfiguration(
            parseResult.GetValue(inputOption),
            parseResult.GetValue(outputOption),
            parseResult.GetValue(solutionNameOption),
            parseResult.GetValue(includeTestsOption)));

        await root.Parse(args).InvokeAsync();
    }

    internal static void ShowConfiguration(DirectoryInfo? input, DirectoryInfo? output, string? solutionName, bool includeTests)
    {
        bool areRequiredFoldersSet = input != null && output != null;

        if (input == null)
        {
            var inputPath = AnsiConsole.Ask<string>("Enter [green]input folder[/]:");
            input = new DirectoryInfo(inputPath);
        }

        if (output == null)
        {
            var outputPath = AnsiConsole.Ask<string>("Enter [green]output folder[/]:");
            output = new DirectoryInfo(outputPath);
        }

        if (areRequiredFoldersSet)
        {
            solutionName ??= output.Name;
        }
        else if (solutionName == null)
        {
            var defaultName = output.Name;
            solutionName = AnsiConsole.Ask<string>(
                $"Enter [green]solution name[/] (default: {defaultName}):", defaultName);
        }

        if (!areRequiredFoldersSet)
        {
            var choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Include [green]unit tests[/]?")
                .AddChoices("No", "Yes"));

            includeTests = choice == "Yes";
        }

        AnsiConsole.MarkupLine($"\n[bold yellow]Configuration:[/]");
        AnsiConsole.MarkupLine($"[blue]Input:[/] {input.FullName}");
        AnsiConsole.MarkupLine($"[blue]Output:[/] {output.FullName}");
        AnsiConsole.MarkupLine($"[blue]Solution Name:[/] {solutionName}");
        AnsiConsole.MarkupLine($"[blue]Include Unit Tests:[/] {(includeTests ? "Yes" : "No")}");
    }
}
