using System.Diagnostics;
using yDownloader.Domain.DTO;
using yDownloader.Domain.Enum;

namespace yDownloader.Application.Services;

public static class FileService
{
    public static async Task<ResultFile> GetFileAsync(string link, string path, MediaType mediaType, VideoResolution videoResolution, AudioBitrate audioBitrate)
    {
        if (!Uri.TryCreate(link, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException("Informe um link HTTP ou HTTPS válido.", nameof(link));
        }

        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Selecione a pasta onde o arquivo será salvo.", nameof(path));

        path = Path.GetFullPath(path.Trim());

        var baseDirectory = AppContext.BaseDirectory;
        var ytDlpPath = Path.Combine(baseDirectory, "tools", "yt-dlp.exe");
        var ffmpegDirectory = Path.Combine(baseDirectory, "Resources");
        var ffmpegPath = Path.Combine(ffmpegDirectory, "ffmpeg.exe");
        var ffprobePath = Path.Combine(ffmpegDirectory, "ffprobe.exe");

        if (!File.Exists(ytDlpPath))
            throw new FileNotFoundException("O yt-dlp.exe não foi encontrado na pasta Tools do aplicativo.", ytDlpPath);

        if (!File.Exists(ffmpegPath))
            throw new FileNotFoundException("O FFmpeg não foi encontrado na pasta local do aplicativo.", ffmpegPath);

        if (!File.Exists(ffprobePath))
            throw new FileNotFoundException("O FFprobe não foi encontrado na pasta local do aplicativo.", ffprobePath);

        Directory.CreateDirectory(path);

        var startInfo = new ProcessStartInfo
        {
            FileName = ytDlpPath,
            WorkingDirectory = path,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        startInfo.ArgumentList.Add("--no-playlist");
        startInfo.ArgumentList.Add("--newline");
        startInfo.ArgumentList.Add("--ffmpeg-location");
        startInfo.ArgumentList.Add(ffmpegDirectory);
        startInfo.ArgumentList.Add("--print");
        startInfo.ArgumentList.Add("after_move:filepath");
        startInfo.ArgumentList.Add("--output");
        startInfo.ArgumentList.Add(Path.Combine(path, "%(title)S.%(ext)s"));

        if (mediaType == MediaType.Audio)
        {
            startInfo.ArgumentList.Add("--extract-audio");
            startInfo.ArgumentList.Add("--audio-format");
            startInfo.ArgumentList.Add("mp3");
            startInfo.ArgumentList.Add("--audio-quality");
            startInfo.ArgumentList.Add(audioBitrate switch
            {
                AudioBitrate.Kbps128 => "128K",
                AudioBitrate.Kbps320 => "320K",
                _ => "192K"
            });
        }
        else
        {
            var height = videoResolution switch
            {
                VideoResolution.P480 => 480,
                VideoResolution.P1080 => 1080,
                _ => 720
            };

            startInfo.ArgumentList.Add("--format");
            startInfo.ArgumentList.Add($"bestvideo[height<={height}]+bestaudio/best[height<={height}]");
            startInfo.ArgumentList.Add("--merge-output-format");
            startInfo.ArgumentList.Add("mp4");
        }

        startInfo.ArgumentList.Add(uri.AbsoluteUri);

        using var process = new Process { StartInfo = startInfo };
        process.Start();

        var outputTask = process.StandardOutput.ReadToEndAsync();
        var errorTask = process.StandardError.ReadToEndAsync();

        await process.WaitForExitAsync();

        var output = await outputTask;
        var error = await errorTask;

        if (process.ExitCode != 0)
            throw new InvalidOperationException(string.IsNullOrWhiteSpace(error) ? "O yt-dlp não conseguiu baixar este conteúdo." : error.Trim());

        string downloadedPath = output
            .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries)
            .LastOrDefault()?.Trim();

        if (string.IsNullOrWhiteSpace(downloadedPath) || !File.Exists(downloadedPath))
            throw new InvalidOperationException("O download terminou, mas o arquivo de saída não foi localizado.");

        await new DownloadedFileService().SaveFileHistory(downloadedPath);

        return new ResultFile {DownloadedPath = downloadedPath, isValid = true};
    }
}
