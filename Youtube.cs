using YoutubeExplode;
using YoutubeExplode.Converter;

class Youtube
{
    private YoutubeClient client;
    private string videoUrl { get; set; }
    public Youtube(string videoUrl)
    {
        client = new YoutubeClient();
        this.videoUrl = videoUrl;
    }

    public void GetInfo()
    {
        var videoInfo = client.Videos.GetAsync(videoUrl);
        videoInfo.AsTask().Wait();

        Console.WriteLine("Title: {0} \r\n\nDescription: {1}", videoInfo.Result.Title, videoInfo.Result.Description);
    }
    public void Download()
    {
        string downloadDirectory = "download";
        var downloadPath = Path.Combine(downloadDirectory, "video.mp4");

        if (Directory.Exists(downloadDirectory) == false)
           Directory.CreateDirectory(downloadDirectory);

        var ffmpegPath = Path.Combine("utilities", "ffmpeg.exe");
        if (File.Exists(ffmpegPath) == false)
            throw new FFMpegNotFoundException("ffmpeg not found") { };

        try
        {
            var result = client.Videos.DownloadAsync(
                videoUrl,
                downloadPath,
                configure => configure
                .SetPreset(ConversionPreset.UltraFast)
                .SetFFmpegPath(ffmpegPath)
                );
            result.AsTask().Wait();

            Console.WriteLine("Download complete...");
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}
