using System.CommandLine;

class Program
{
    private static readonly WebOptimizerService service = new WebOptimizerService();

    static async Task<int> Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var rootCommand = new RootCommand("CLI for WebOptimizer Minification");

        var bundleCommand = new Command("bundle", "Creates css/js bundles");
        bundleCommand.AddCommand(CreateBundleCommand("css", "Process CSS bundle"));
        bundleCommand.AddCommand(CreateBundleCommand("js", "Process JS bundle"));

        rootCommand.AddCommand(bundleCommand);

        return await rootCommand.InvokeAsync(args);
    }

    private static Command CreateBundleCommand(string bundleType, string description)
    {
        var outputOption = new Option<string>(
            aliases: ["--output", "-o"],
            description: "Output file path for the bundle"
        )
        { IsRequired = true };

        var sourcesOption = new Option<string[]>(
            aliases: ["--sources", "-s"],
            description: "Array of source files for the bundle"
        )
        { IsRequired = true };

        var command = new Command(bundleType, description)
        {
            outputOption,
            sourcesOption
        };

        command.SetHandler(async (string output, string[] sources) =>
        {
            Console.WriteLine($"Processing {bundleType.ToUpper()} bundle...");
            await ProcessBundles(output, sources, bundleType);
        }, outputOption, sourcesOption);

        return command;
    }

    private static async Task ProcessBundles(string output, string[] sources, string bundleType)
    {
        if (bundleType == "css")
        {
            await service.ProcessCssBundles(sources, output);
        }
        else if (bundleType == "js")
        {
            await service.ProcessJsBundles(sources, output);
        }
    }
}
