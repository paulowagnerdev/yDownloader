namespace yDownloader.Domain.Models
{
    public class DownloadedHistory
    {
        public List<DownloadedFile> DownloadedFiles { get; set; } = new();
    }
}
