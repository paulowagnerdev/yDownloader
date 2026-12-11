using yDownloader.Domain.DTO;
using System.Text.Json.Serialization;

namespace yDownloader.Domain.Models
{
    public class DownloadedFile
    {
        public string NameFile { get; set; }
        public FolderPath FolderPath { get; set; }
        public string MediaType { get; set; }
        public string MediaFormat { get; set; }
        public DateTime DownloadedDate { get; set; }

        [JsonConstructor]
        public DownloadedFile(string nameFile, FolderPath folderPath, string mediaType, string mediaFormat, DateTime downloadedDate)
        {
            NameFile = nameFile;
            FolderPath = folderPath;
            MediaType = mediaType;
            MediaFormat = mediaFormat;
            DownloadedDate = downloadedDate;
        }
        public DownloadedFile(FileInfo file)
        {
            if (file == null || !file.Exists)
                throw new FileNotFoundException("Arquivo não encontrado.");

            NameFile = file.Name;
            FolderPath = new FolderPath {Path = file.DirectoryName, FolderName = Path.GetFileName(file.DirectoryName)};
            MediaFormat = file.Extension;
            DownloadedDate = file.LastWriteTime;
            MediaType = "application/octet-stream";
        }

    }
}
