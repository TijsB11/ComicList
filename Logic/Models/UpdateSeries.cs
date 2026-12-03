using System;
using System.Collections.Generic;
using System.Text;

namespace Logic.Models
{
    public class UpdateSeries
    {
        public int SeriesId { get; set; }
        public bool Connected { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public string? Genre { get; set; }
        public int? Rating { get; set; }
        public string? Cover { get; set; }

        public UpdateSeries(int seriesId, bool connected, string title, string? description, string? genre, string? cover)
        {
            this.SeriesId = seriesId;
            this.Connected = connected;
            this.Title = title;
            this.Description = description;
            this.Genre = genre;
            this.Cover = cover;
        }
    }
}
