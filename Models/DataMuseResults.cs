namespace WordFinderApp.Models
{
    public class DataMuseResults
    {
        public string Word { get; set; } = string.Empty;
        public int Score { get; set; } = default;
        public List<string> Tags { get; set; } = [];
    }
}
