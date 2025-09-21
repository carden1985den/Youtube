class YoutubeCommand : ICommand
{
    private Youtube YoutubeClient { get; set; }
    public YoutubeCommand(Youtube youtubeClient)
    {
        YoutubeClient = youtubeClient;
    }
    public void Download()
    {
        YoutubeClient.Download();
    }
    public void GetInfo()
    {
        YoutubeClient.GetInfo();
    }
}
