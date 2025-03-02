using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using WebOptimizer;

public class WebOptimizerService
{
    public async Task ProcessCssBundles(string[] sources, string output)
    {
        await ProcessBundlesInternal(sources, output, p => p.AddCssBundle(output, sources));
    }

    public async Task ProcessJsBundles(string[] sources, string output)
    {
        await ProcessBundlesInternal(sources, output, p => p.AddJavaScriptBundle(output, sources));
    }

    private async Task ProcessBundlesInternal(string[] sources, string output, Func<IAssetPipeline, IAsset> assetPipeline)
    {
        string workingDirectory = Directory.GetCurrentDirectory();

        var builder = WebApplication.CreateBuilder();

        builder.Services.AddWebOptimizer(pipeline =>
        {
            var asset = assetPipeline.Invoke(pipeline);
            asset.UseFileProvider(new PhysicalFileProvider(workingDirectory));
        });

        var app = builder.Build();
        var pipeline = app.Services.GetRequiredService<IAssetPipeline>();

        var httpContext = new DefaultHttpContext { RequestServices = app.Services };

        var options = new WebOptimizerOptions();

        string outputPath = Path.Combine(workingDirectory, output).Replace(Path.DirectorySeparatorChar, '/');
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
        var minifiedContent = await ProcessAssets(pipeline, output, httpContext, options);
        if (!string.IsNullOrEmpty(minifiedContent))
        {
            File.WriteAllText(outputPath, minifiedContent);
            Console.WriteLine($"✅ Minified: {outputPath}");
        }
        else
        {
            Console.WriteLine($"⚠️ Failed to minify: {output}");
        }
    }

    protected async Task<string> ProcessAssets(IAssetPipeline pipeline, string route, HttpContext httpContext, IWebOptimizerOptions options)
    {
        if (pipeline.TryGetAssetFromRoute(route, out var asset))
        {
            var content = await asset.ExecuteAsync(httpContext, options);
            return System.Text.Encoding.UTF8.GetString(content);
        }
        return string.Empty;
    }
}
