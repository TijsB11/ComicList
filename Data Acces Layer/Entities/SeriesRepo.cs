using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

using Data_Access.Data;
using System.Reflection.Metadata;
using System.ComponentModel.DataAnnotations;

namespace Data_Access.Entities
{
    public class SeriesRepo
    {
        [Key] public int SeriesId { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public string? Genre { get; set; }
        public int? Rating { get; set; }
        public string? Cover { get; set; }

        public SeriesRepo(int seriesId, string title, string? description, string? genre, int? rating, string? cover)
        {
            this.SeriesId = seriesId;
            this.Title = title;
            this.Description = description;
            this.Genre = genre;
            this.Rating = rating;
            this.Cover = cover;
        }
    }
}
