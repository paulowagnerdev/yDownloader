# yDownloader

Aplicativo desktop para Windows que permite baixar vídeos em MP4 ou extrair áudio em MP3 a partir de um link.

![Tela inicial do yDownloader](docs/images/ydownloader.png)

## Recursos

- Escolha entre vídeo MP4 e áudio MP3.
- Selecione a resolução do vídeo: 480p, 720p ou 1080p.
- Selecione a qualidade do áudio: 128, 192 ou 320 Kbps.
- Escolha a pasta onde salvar os arquivos; por padrão, é usada a pasta Downloads.
- Consulte a lista de downloads recentes no aplicativo.

Os arquivos são salvos diretamente no computador.

## Instalação

O instalador será disponibilizado na seção **Releases** deste repositório.

## Tecnologias

- C# e .NET 8
- WPF
- yt-dlp
- FFmpeg e FFprobe

## Compilar o projeto

É necessário ter o SDK do .NET 8 instalado. Abra o terminal na pasta do projeto e execute:

```powershell
dotnet build .\yDownloader.sln --configuration Release
```

## Uso responsável

Use o aplicativo somente para baixar conteúdos que você tem autorização para salvar. Respeite os direitos autorais e os termos dos serviços de origem.

O yDownloader utiliza ferramentas de terceiros. Consulte os avisos e as licenças correspondentes antes de redistribuir o aplicativo.
