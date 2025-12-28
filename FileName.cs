using System;
using System.Collections.Generic;
using System.CommandLine;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.IO;

var bundleCommand = new Command("bundle", "Bundle source code files into a zip");
var rspCommand = new Command("create-rsp", "Create response file");
var language = new Argument<string>("language", "Programming languages or 'all'");
var output = new Option<string>("--output", "Output bundle file name (full path or just the name)");
var note = new Option<bool>("--note", "Include source code as a comment in the bundle");
var author = new Option<string>("--author", "Name of the author");
var remove = new Option<bool>("--remove-empty-lines", "Remove empty lines from the code");
var sort = new Option<string>("--sort",getDefaultValue: () => "name", "Sort files by name or type (default is by name)");

var extensions = new Dictionary<string, string[]>
{
    { "csharp", new[] { ".cs" } },
    { "java", new[] { ".java" } },
    { "python", new[] { ".py" } }
};

language.AddValidator(result =>
{
   var value = result.GetValueOrDefault<string>();

   if (value == "all")
       return;

   var langs = value.Split(',');

   foreach (var lang in langs)
    {
       if (!extensions.ContainsKey(lang.ToLower()))
        {
           result.ErrorMessage =$"❌ השפה '{lang}' אינה נתמכת. " +$"שפות נתמכות: {string.Join(", ", extensions.Keys)}";
           return;
        }
    }
});

output.AddValidator(result =>
{
    var value = result.GetValueOrDefault<string>();

    if (!string.IsNullOrWhiteSpace(value) &&
        !value.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
    {
        result.ErrorMessage = "❌ קובץ הפלט חייב להסתיים ב־.zip";
    }
});

sort.AddValidator(result =>
{
    var value = result.GetValueOrDefault<string>();

    if (!string.IsNullOrWhiteSpace(value) &&
        value != "name" && value != "type")
    {
        result.ErrorMessage = "❌ --sort חייב להיות 'name' או 'type'";
    }
});


bundleCommand.AddArgument(language);
bundleCommand.AddOption(output);
bundleCommand.AddOption(note);
bundleCommand.AddOption(author);
bundleCommand.AddOption(remove);
bundleCommand.AddOption(sort);

bundleCommand.SetHandler( (
    string language,
    string output,
    bool note,
    string author,
    bool remove,
    string sort) =>
{
var files = Directory.GetFiles(
Directory.GetCurrentDirectory(),"*.*",SearchOption.AllDirectories);
 var allowedExtensions = language == "all"
     ? extensions.Values.SelectMany(x => x).ToList()
     : language.Split(',').SelectMany(l => extensions[l.ToLower()]).ToList();

    files = files
        .Where(f => allowedExtensions.Contains(Path.GetExtension(f)))
        .ToArray();

    files = sort == "type"
        ? files.OrderBy(f => Path.GetExtension(f)).ToArray()
        : files.OrderBy(f => Path.GetFileName(f)).ToArray();

    var zipPath = output ?? "bundle.zip";
    using var zip = ZipFile.Open(zipPath, ZipArchiveMode.Create);
    var sb = new StringBuilder();

    if (!string.IsNullOrEmpty(author))
    {
        sb.AppendLine($"// Author: {author}");
    }

    foreach (var file in files)
    {
        if (note)
            sb.AppendLine($"// Source: {file}");
        var lines = File.ReadAllLines(file);
        if (remove)
            lines = lines.Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();
        foreach (var line in lines)
            sb.AppendLine(line);
    }
    var entry = zip.CreateEntry("bundle.txt");
    using var writer = new StreamWriter(entry.Open());
    writer.Write(sb.ToString());
    Console.WriteLine("Bundle created successfully");
}, language,
    output,
    note,
    author,
    remove,
    sort);

rspCommand.SetHandler(() =>
{
    Console.WriteLine("create-rsp started working");

    Console.Write("Languages (all / csharp,java,python): ");
    var language = Console.ReadLine();

    Console.Write("Output file name (e.g. bundle.zip): ");
    var output = Console.ReadLine();

    Console.Write("Include source notes? (y/n): ");
    var note = Console.ReadLine();

    Console.Write("Author name (leave empty if none): ");
    var author = Console.ReadLine();

    Console.Write("Remove empty lines? (y/n): ");
    var remove = Console.ReadLine();

    Console.Write("Sort by (name/type) [default: name]: ");
    var sort = Console.ReadLine();

    var command = new StringBuilder();
    command.Append($"bundle {language}");

    if (!string.IsNullOrWhiteSpace(output))
        command.Append($" --output \"{output}\"");

    if (note?.ToLower() == "y")
        command.Append(" --note");

    if (!string.IsNullOrWhiteSpace(author))
        command.Append($" --author \"{author}\"");

    if (remove?.ToLower() == "y")
        command.Append(" --remove-empty-lines");

    if (!string.IsNullOrWhiteSpace(sort))
        command.Append($" --sort {sort}");

    File.WriteAllText("bundle.rsp", command.ToString());

    Console.WriteLine();
    Console.WriteLine("bundle.rsp created with the following content:");
    Console.WriteLine(command.ToString());
});




var rootCommand = new RootCommand("Code bundler CLI");
rootCommand.AddCommand(bundleCommand);
rootCommand.AddCommand(rspCommand);

await rootCommand.InvokeAsync(args);




