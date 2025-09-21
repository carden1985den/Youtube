class YoutubeExecutor
{
    private ICommand YoutubeCommand;
    public void SetCommand(ICommand youtubeCommand)
    {
        YoutubeCommand = youtubeCommand;
    }
    public async void ExecuteGetInfo()
    {
        YoutubeCommand.GetInfo();
    }
    public void ExecuteDownload()
    {
        YoutubeCommand.Download();
    }
}
