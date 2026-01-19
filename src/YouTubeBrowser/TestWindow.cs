using System.Windows;

namespace YouTubeBrowser
{
    public partial class TestWindow : Window
    {
        public TestWindow()
        {
            Title = "Test Window";
            Width = 400;
            Height = 300;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            
            var button = new System.Windows.Controls.Button
            {
                Content = "Test Button",
                Width = 100,
                Height = 30
            };
            
            Content = button;
        }
    }
}