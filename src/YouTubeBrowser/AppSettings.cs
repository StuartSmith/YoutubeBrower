namespace YouTubeBrowser
{
    public class AppSettings
    {
        public ProxySettings ProxySettings { get; set; } = new();
        public ApplicationSettings ApplicationSettings { get; set; } = new();
    }

    public class ProxySettings
    {
        public string Url { get; set; } = "http://hsnicx-kaf01:1521/";
    }

    public class ApplicationSettings
    {
        public string DefaultUrl { get; set; } = "https://www.youtube.com";
    }
}