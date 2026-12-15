using System.Text.Json;
using System.Windows;
using yDownloader.Domain.Models;
using yDownloader.Domain.Result;

namespace yDownloader.Application.Services
{
    public class DownloadedFileService
    {
        private readonly string FOLDER_DOWNLOADED_HISTORY_PATH;
        private readonly string FILE_DOWNLOADED_HISTORY_PATH;

        public DownloadedFileService()
        {
            FOLDER_DOWNLOADED_HISTORY_PATH = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "yDownloader");

            FILE_DOWNLOADED_HISTORY_PATH = Path.Combine(
                FOLDER_DOWNLOADED_HISTORY_PATH,
                "DownloadedHistory.json"
            );
        }

        public async Task<OperationResult> SaveFileHistory(string PathFile)
        {
            FileInfo file = new(@$"{PathFile}");

            if (!file.Exists)
            {
                return new OperationResult { Message = "Erro ao salvar histórico de download!\n\nArquivo não encontrado.", Success = false };
            }
                
            DownloadedFile downloadedFile = new(file);

            DownloadedHistory? getDownloadedHistory = GetDownloadedHistory();
            DownloadedHistory history = getDownloadedHistory == null ? new DownloadedHistory() : getDownloadedHistory;

            history.DownloadedFiles.Add(downloadedFile);
            
            string json = JsonSerializer.Serialize(history, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            try
            {
                if (!Directory.Exists(FOLDER_DOWNLOADED_HISTORY_PATH))
                {
                    Directory.CreateDirectory(FOLDER_DOWNLOADED_HISTORY_PATH);
                }

                File.WriteAllText(FILE_DOWNLOADED_HISTORY_PATH, json);

                return new OperationResult { Message = "Histórico salvo com sucesso!", Success = true };
            }
            catch (Exception)
            {
                return new OperationResult { Message = "Erro ao salvar histórico de download!\n\nArquivo não encontrado.", Success = false };
            }
        }
        public DownloadedHistory? GetDownloadedHistory()
        {
            if (!File.Exists(FILE_DOWNLOADED_HISTORY_PATH))
                return null;

            string json = File.ReadAllText(FILE_DOWNLOADED_HISTORY_PATH);

            if (string.IsNullOrWhiteSpace(json))
                return null;

            try
            {
                return JsonSerializer.Deserialize<DownloadedHistory>(json);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
