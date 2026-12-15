using yDownloader.Domain.Result;

namespace yDownloader.Domain.DTO
{
    public class ResultFile
    {
        public string DownloadedPath { get; set; }
        public bool isValid { get; set; }
        public OperationResult operationResult { get; set; }
    }
}
