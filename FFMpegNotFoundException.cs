class FFMpegNotFoundException : Exception {
    string customMessage;
    public FFMpegNotFoundException() { }
    public FFMpegNotFoundException(string message) : base(message)
    {
        this.customMessage = message;
    }
}
