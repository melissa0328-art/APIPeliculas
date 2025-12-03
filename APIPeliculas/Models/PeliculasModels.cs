namespace APIPeliculas.Models
{
    public class PeliculasModels
    {
        public string Id { get; set; } = "";
        public string Title { get; set; } = "";
        public string OriginalTitle { get; set; } = "";
        public string OriginalTitleRomanised { get; set; } = "";
        public string Image { get; set; } = "";
        public string MovieBanner { get; set; } = "";
        public string Description { get; set; } = "";
        public string Director { get; set; } = "";
        public string Producer { get; set; } = "";
        public string ReleaseDate { get; set; } = "";
        public string RunningTime { get; set; } = "";
        public string RtScore { get; set; } = "";
        public List<string>? People { get; set; }
        public List<string>? Species { get; set; }
        public List<string>? Locations { get; set; }
        public List<string>? Vehicles { get; set; }
        public string Url { get; set; } = "";
    }
}
