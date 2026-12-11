using yDownloader.Domain.Enum;

namespace yDownloader.Domain.Entities
{
    public class MediaFile
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public decimal Size { get; set; }
        public byte Bytes { get; set; }
        public AudioBitrate? AudioBitrate { get; set; }
        public MediaFormat MediaFormat { get; set; }
        public MediaType MediaType { get; set; }
        public VideoResolution? VideoResolution { get; set; }

    }
}
