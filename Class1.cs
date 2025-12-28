//using System.CommandLine;
//using System.CommandLine.Invocation;

//var bundleOption = new Option<FileInfo>("--output", "bundle");
//var bundleCommand = new Command("--language", "C#, java, python");
//bundleCommand.AddOption(bundleOption);
//bundleCommand.SetHandler((output) =>
//{
//    File.Create(output.FullName);
//    Console.WriteLine("is run");
//}, bundleOption);

//var rootCommand = new RootCommand();
//rootCommand.AddCommand(bundleCommand);

//rootCommand.InvokeAsync(args);




