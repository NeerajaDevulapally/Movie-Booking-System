using System;
using System.Collections.Generic;
using System.Text;

namespace MovieBooking.Models
{
    internal class Movies
    {
        public int MovieId { get; set; }
        public string? Title { get; set; }
        public string? Language { get; set; }
        public string? Genre { get; set; }
        public DateOnly ReleaseDate { get; set; }
        public string? Director { get; set; }
        public string? Male_Lead { get; set; }
        public string? Female_Lead { get; set; }

        public Movies(string title, string language, string genre, DateOnly releaseDate, string director, string male_Lead, string female_Lead)
        {
            Title = title;
            Language = language;
            Genre = genre;
            ReleaseDate = releaseDate;
            Director = director;
            Male_Lead = male_Lead;
            Female_Lead = female_Lead;
        }
        public Movies() { }
        public override string ToString()
        {
            return $"{MovieId, -5} {Title,-15} {Language, -10} {Genre, -10} {ReleaseDate, -12} {Director, -20} {Male_Lead, -20} {Female_Lead, -20}";
        }
    }
}
