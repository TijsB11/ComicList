namespace ComicList.Models
{
    public class UserSeries
    {
        public DateTime LastUpdatedAt { get; set; }
        public string Website { get; set; }
        public int ChaptersRead { get; set; }
        public string Notes { get; set; }
        public int UserRating { get; set; }
        public List<Tag> Tags { get; set; }

        public UserSeries(string website, int chaptersRead, string notes, int userRating, List<Tag> tags)
        {
            Website = website;
            ChaptersRead = chaptersRead;
            Notes = notes;
            UserRating = userRating;
            Tags = tags;
        }
    }
}
