namespace MockMe.API.Settings
{
    public record BupaSettings
    {
        public string BaseUrl { get; init; }
        public int Cache { get; init; }
    }
}
