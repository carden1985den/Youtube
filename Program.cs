
class Program
{
    static void Main()
    {
        string videoUrl = "https://youtube.com/watch?v=u_yIGGhubZs";
                      
        var youtube = new Youtube(videoUrl);
        var youtubeCommand = new YoutubeCommand(youtube);
        
        var youtubeExecutor = new YoutubeExecutor();
        youtubeExecutor.SetCommand(youtubeCommand);

        try
        {
            //receiving video info
            youtubeExecutor.ExecuteGetInfo();
            //download video
            youtubeExecutor.ExecuteDownload();
        }
        catch (FFMpegNotFoundException ex) 
        {
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
