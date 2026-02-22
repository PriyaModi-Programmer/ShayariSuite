namespace ShayariSuite.Models
{
    public class PoemRequest
    {
        public string Topic { get; set; }
        public string Mood { get; set; }
    }

    public class PoemResponse
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime GeneratedAt { get; set; }
    }
}
