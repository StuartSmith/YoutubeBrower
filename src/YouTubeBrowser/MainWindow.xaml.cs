using Microsoft.Extensions.Configuration;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace YouTubeBrowser
{
    public class BrowserTab
    {
        public TabItem TabItem { get; set; } = null!;
        public WebView2 WebView { get; set; } = null!;
        public string Title { get; set; } = "New Tab";
        public string Url { get; set; } = "";
    }

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly List<BrowserTab> _tabs = new();
        private CoreWebView2Environment? _webView2Environment;
        private readonly AppSettings _appSettings;

        public MainWindow()
        {
            InitializeComponent();
            
            // Load configuration
            _appSettings = LoadConfiguration();
            
            Loaded += MainWindow_Loaded;
            Closing += Window_Closing;
        }

        private AppSettings LoadConfiguration()
        {
            try
            {
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();

                var settings = new AppSettings();
                configuration.Bind(settings);
                return settings;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading configuration: {ex.Message}\nUsing default settings.", 
                    "Configuration Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                
                // Return default settings if configuration fails
                return new AppSettings();
            }
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await InitializeEnvironment();
            await CreateNewTab(_appSettings.ApplicationSettings.DefaultUrl);
        }

        private async Task InitializeEnvironment()
        {
            try
            {
                _webView2Environment = await CoreWebView2Environment.CreateAsync(
                    browserExecutableFolder: null,
                    userDataFolder: null,
                    options: new CoreWebView2EnvironmentOptions()
                    {
                        AdditionalBrowserArguments = $"--proxy-server={_appSettings.ProxySettings.Url}"
                    });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing WebView2 environment: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task<BrowserTab> CreateNewTab(string url = "")
        {
            if (_webView2Environment == null)
                throw new InvalidOperationException("WebView2 environment not initialized");

            var webView = new WebView2();
            var tabItem = new TabItem();
            
            var browserTab = new BrowserTab
            {
                TabItem = tabItem,
                WebView = webView,
                Title = "Loading...",
                Url = url
            };

            // Set up the tab item with the title as header (the style will handle the close button)
            tabItem.Header = "Loading...";
            tabItem.Content = webView;
            tabItem.Tag = browserTab; // Store reference for close button

            // Add to collections
            _tabs.Add(browserTab);
            TabControl.Items.Add(tabItem);
            TabControl.SelectedItem = tabItem;

            try
            {
                // Initialize WebView2
                await webView.EnsureCoreWebView2Async(_webView2Environment);

                // Set up event handlers
                webView.CoreWebView2.NavigationStarting += (s, e) => WebView2_NavigationStarting(browserTab, e);
                webView.CoreWebView2.NavigationCompleted += (s, e) => WebView2_NavigationCompleted(browserTab, e);
                webView.CoreWebView2.DocumentTitleChanged += (s, e) => WebView2_DocumentTitleChanged(browserTab);

                // Navigate to URL
                if (!string.IsNullOrEmpty(url))
                {
                    webView.CoreWebView2.Navigate(url);
                }
                else
                {
                    webView.CoreWebView2.Navigate(_appSettings.ApplicationSettings.DefaultUrl);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing WebView2: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }

            UpdateUI();
            return browserTab;
        }

        private BrowserTab? GetCurrentTab()
        {
            if (TabControl.SelectedItem is TabItem selectedTabItem)
            {
                return _tabs.FirstOrDefault(t => t.TabItem == selectedTabItem);
            }
            return null;
        }

        private void UpdateUI()
        {
            var currentTab = GetCurrentTab();
            
            // Update navigation buttons
            if (currentTab?.WebView.CoreWebView2 != null)
            {
                BackButton.IsEnabled = currentTab.WebView.CoreWebView2.CanGoBack;
                ForwardButton.IsEnabled = currentTab.WebView.CoreWebView2.CanGoForward;
                AddressBar.Text = currentTab.Url;
            }
            else
            {
                BackButton.IsEnabled = false;
                ForwardButton.IsEnabled = false;
                AddressBar.Text = "";
            }

            // Update tab count
            TabCountText.Text = $"Tabs: {_tabs.Count}";
            
            // Update close tab button
            CloseTabButton.IsEnabled = _tabs.Count > 1;
        }

        private void WebView2_NavigationStarting(BrowserTab tab, CoreWebView2NavigationStartingEventArgs e)
        {
            tab.Url = e.Uri;
            StatusText.Text = $"Navigating to {e.Uri}...";
            
            if (GetCurrentTab() == tab)
            {
                AddressBar.Text = e.Uri;
            }
        }

        private void WebView2_NavigationCompleted(BrowserTab tab, CoreWebView2NavigationCompletedEventArgs e)
        {
            if (e.IsSuccess)
            {
                StatusText.Text = "Navigation completed";
            }
            else
            {
                StatusText.Text = $"Navigation failed: {e.WebErrorStatus}";
            }

            UpdateUI();
        }

        private void WebView2_DocumentTitleChanged(BrowserTab tab)
        {
            var title = tab.WebView.CoreWebView2.DocumentTitle;
            if (string.IsNullOrEmpty(title))
                title = "YouTube Browser";
            
            tab.Title = title;
            
            // Update the tab header text
            tab.TabItem.Header = title.Length > 20 ? title.Substring(0, 20) + "..." : title;
            
            if (GetCurrentTab() == tab)
            {
                this.Title = $"{title} - YouTube Browser with Proxy";
            }
        }

        // Event handlers for UI controls
        private async void NewTabButton_Click(object sender, RoutedEventArgs e)
        {
            await CreateNewTab();
        }

        private void CloseTab(BrowserTab tabToClose)
        {
            if (tabToClose != null && _tabs.Count > 1)
            {
                // Dispose WebView2
                tabToClose.WebView.Dispose();
                
                // Remove from collections
                TabControl.Items.Remove(tabToClose.TabItem);
                _tabs.Remove(tabToClose);
                
                UpdateUI();
            }
        }

        // New event handler for individual tab close buttons
        private void TabCloseButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                // Find the TabItem that contains this button
                var tabItem = FindParent<TabItem>(button);
                if (tabItem?.Tag is BrowserTab browserTab)
                {
                    CloseTab(browserTab);
                }
            }
        }

        // Helper method to find parent control
        private T? FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            var parent = VisualTreeHelper.GetParent(child);
            while (parent != null)
            {
                if (parent is T parentOfType)
                    return parentOfType;
                parent = VisualTreeHelper.GetParent(parent);
            }
            return null;
        }

        private void CloseTabButton_Click(object sender, RoutedEventArgs e)
        {
            var currentTab = GetCurrentTab();
            if (currentTab != null)
            {
                CloseTab(currentTab);
            }
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateUI();
            
            var currentTab = GetCurrentTab();
            if (currentTab != null)
            {
                this.Title = $"{currentTab.Title} - YouTube Browser with Proxy";
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var currentTab = GetCurrentTab();
            if (currentTab?.WebView.CoreWebView2?.CanGoBack == true)
            {
                currentTab.WebView.CoreWebView2.GoBack();
            }
        }

        private void ForwardButton_Click(object sender, RoutedEventArgs e)
        {
            var currentTab = GetCurrentTab();
            if (currentTab?.WebView.CoreWebView2?.CanGoForward == true)
            {
                currentTab.WebView.CoreWebView2.GoForward();
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            var currentTab = GetCurrentTab();
            currentTab?.WebView.CoreWebView2?.Reload();
        }

        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            var currentTab = GetCurrentTab();
            if (currentTab?.WebView.CoreWebView2 != null)
            {
                currentTab.WebView.CoreWebView2.Navigate(_appSettings.ApplicationSettings.DefaultUrl);
                AddressBar.Text = _appSettings.ApplicationSettings.DefaultUrl;
            }
        }

        private void GoButton_Click(object sender, RoutedEventArgs e)
        {
            NavigateToUrl();
        }

        private void AddressBar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                NavigateToUrl();
            }
        }

        private void NavigateToUrl()
        {
            string url = AddressBar.Text.Trim();
            var currentTab = GetCurrentTab();
            
            if (!string.IsNullOrEmpty(url) && currentTab?.WebView.CoreWebView2 != null)
            {
                // Add https:// if no protocol is specified
                if (!url.StartsWith("http://") && !url.StartsWith("https://"))
                {
                    url = "https://" + url;
                }

                try
                {
                    currentTab.WebView.CoreWebView2.Navigate(url);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error navigating to URL: {ex.Message}", "Navigation Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void Window_Closing(object? sender, CancelEventArgs e)
        {
            // Dispose all WebView2 instances
            foreach (var tab in _tabs)
            {
                tab.WebView?.Dispose();
            }
        }
    }
}