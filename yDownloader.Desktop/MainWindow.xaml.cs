using System.IO;
using System.Windows;
using System.Windows.Controls;
using yDownloader.Application.Services;
using yDownloader.Domain.DTO;
using yDownloader.Domain.Entities;
using yDownloader.Domain.Enum;
using yDownloader.Domain.Models;

namespace yDownloader.Desktop;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private FolderPath _folderPath;
    private VideoResolution videoResolution;
    private AudioBitrate audioBitrate;
    private MediaType mediaType;
    private DownloadedHistory? history;
    public MainWindow()
    {
        InitializeComponent();
        LoadDownloadedFiles();
        var downloadsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
        _folderPath = new FolderPath { FolderName = "Downloads", Path = downloadsPath };
        RadioBtnVideo.Checked += RadioBtnVideo_Checked;
        RadioBtnAudio.Checked += RadioBtnAudio_Checked;
    }

    private void LoadDownloadedFiles()
    {
        try
        {
            history = new DownloadedFileService().GetDownloadedHistory();
            DownloadedFilesGrid.ItemsSource = history?.DownloadedFiles;
        }
        catch (Exception)
        {
            history = null;
            DownloadedFilesGrid.ItemsSource = null;
        }
    }

    private void HomeNavButton_Click(object sender, RoutedEventArgs e)
    {
        HomePage.Visibility = Visibility.Visible;
        DownloadsPage.Visibility = Visibility.Collapsed;
        HomeNavButton.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(252, 232, 232));
        HomeNavButton.Foreground = (System.Windows.Media.Brush)FindResource("Accent");
        DownloadsNavButton.ClearValue(BackgroundProperty);
        DownloadsNavButton.ClearValue(ForegroundProperty);
    }

    private void DownloadsNavButton_Click(object sender, RoutedEventArgs e)
    {
        LoadDownloadedFiles();
        HomePage.Visibility = Visibility.Collapsed;
        DownloadsPage.Visibility = Visibility.Visible;
        DownloadsNavButton.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(252, 232, 232));
        DownloadsNavButton.Foreground = (System.Windows.Media.Brush)FindResource("Accent");
        HomeNavButton.ClearValue(BackgroundProperty);
        HomeNavButton.ClearValue(ForegroundProperty);
    }

    private async void BtnDownload_Click(object sender, RoutedEventArgs e)
    {
        var link = TextBoxLink.Text;
        if (string.IsNullOrWhiteSpace(link))
        {
            MessageBox.Show("É necessário informar link");
            return;
        }
        
        GetVideoQualityOpt();
        GetAudioQualityOpt();
        GetMediaOpt();
        
        BtnDownload.IsEnabled = false;
        BtnDownload.Content = "Baixando...";
        LoadingPanel.Visibility = Visibility.Visible;

        try
        {
            ResultFile result = await FileService.GetFileAsync(link, _folderPath.Path, mediaType, videoResolution, audioBitrate);

            if (result.isValid == true)
            {
                LoadDownloadedFiles();
            }

            string historicoMsg = 
                result.operationResult.Success == false ? "\n\nNão foi possível salvar histórico!" : "";

            MessageBox.Show($"Download concluído:\n{result.DownloadedPath + " " + historicoMsg}", "yDownloader", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Falha no download", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            BtnDownload.IsEnabled = true;
            BtnDownload.Content = "↓    Baixar agora";
            LoadingPanel.Visibility = Visibility.Collapsed;
        }
    }
    private void GetMediaOpt()
    {
        mediaType = RadioBtnVideo.IsChecked == true ? MediaType.Video : MediaType.Audio;
    }
    private void GetAudioQualityOpt()
    {
        var selected = AudioQualityOptions.Children
            .Cast<RadioButton>()
            .FirstOrDefault(x => x.IsChecked == true);
        var quality = (selected?.Content as TextBlock)?.Text;

        audioBitrate = quality switch
        {
            "128Kbps" => AudioBitrate.Kbps128,
            "320Kbps" => AudioBitrate.Kbps320,
            _ => AudioBitrate.Kbps192
        };
    }
    private void GetVideoQualityOpt()
    {
        var selected = VideoQualityOptions.Children
            .Cast<RadioButton>()
            .FirstOrDefault(x => x.IsChecked == true);
        var quality = (selected?.Content as TextBlock)?.Text;

        videoResolution = quality switch
        {
            "480p" => VideoResolution.P480,
            "1080p" => VideoResolution.P1080,
            _ => VideoResolution.P720
        };
    }
    private void RadioBtnVideo_Checked(object sender, RoutedEventArgs e)
    {
        VideoQualityOptions.Visibility = Visibility.Visible;
        AudioQualityOptions.Visibility = Visibility.Collapsed;
    }
    private void RadioBtnAudio_Checked(object sender, RoutedEventArgs e)
    {
        VideoQualityOptions.Visibility = Visibility.Collapsed;
        AudioQualityOptions.Visibility = Visibility.Visible;
    }
    private void BtnAlterarPath_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new Microsoft.Win32.OpenFolderDialog
        {
            Title = "Selecione a pasta para salvar os downloads",
            Multiselect = false
        };

        if (dialog.ShowDialog() == true)
        {
            _folderPath = new FolderPath
            { 
                FolderName = Path.GetFileName(dialog.FolderName.TrimEnd('\\', '/')),
                Path = dialog.FolderName
            };

            TextBoxPath.Text = _folderPath.FolderName;
        }
    }
}
