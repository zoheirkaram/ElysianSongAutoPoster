using Azure;
using Azure.Data.Tables;

namespace ElysianSongAutoPoster.Entities
{
    public class Song : ITableEntity
    {
        public string PartitionKey { get; set; } = "PlaylistSongs";
        public string RowKey { get; set; } = Guid.NewGuid().ToString();
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
        public required string SongName { get; set; }
        public required string Artist { get; set; }
        public required string VideoId { get; set; }
        public DateTime? PublishedAt { get; set; }
    }
}
