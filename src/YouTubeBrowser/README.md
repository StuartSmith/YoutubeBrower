# YouTube Browser with Proxy - Material Design Edition

A modern .NET 8 WPF application with Material Design UI that provides a multi-tab web browser specifically configured to browse YouTube through a proxy server.

## Features

- **🎨 Material Design UI** - Modern, clean interface with Material Design components
- **📱 Multi-tab browsing** with individual WebView2 instances per tab
- **🌐 Built-in web browser** using WebView2
- **🔗 Proxy support** - Configured to use http://localhost:8080 as proxy
- **⚡ Enhanced navigation controls** with Material Design icons and tooltips
- **🎯 Smart tab icons** - Icons change based on content (YouTube, Google, Web)
- **📍 Advanced address bar** with hints and search functionality
- **🎪 Dynamic theming** - Dark theme with Red/Amber color scheme
- **📊 Enhanced status bar** with Material Design styling
- **⌨️ Keyboard shortcuts** support (tooltips show shortcuts)

### Material Design Components Used:
- **ColorZone** for modern toolbar and status bar
- **Cards** with elevation for content sections  
- **PackIcons** for beautiful vector icons
- **Material Design buttons** with proper styling
- **Enhanced TextBox** with hints and icons
- **TabControl** with Material Design styling

## Requirements

- .NET 8 SDK
- Windows 10/11
- WebView2 Runtime (automatically installed with recent Windows updates)
- A proxy server running on localhost:8080

## Dependencies

- **Microsoft.Web.WebView2** - Modern web browser engine
- **MaterialDesignThemes** - Material Design components for WPF
- **MaterialDesignColors** - Color palettes for Material Design

## Building and Running

1. Open a terminal in the project directory
2. Restore dependencies:
   ```powershell
   dotnet restore YouTubeBrowser.csproj
   ```
3. Build the project:
   ```powershell
   dotnet build YouTubeBrowser.csproj
   ```
4. Run the application:
   ```powershell
   dotnet run --project YouTubeBrowser.csproj
   ```

## Testing Proxy Configuration

A proxy tester utility is included to verify your proxy server is working:

1. Build the tester:
   ```powershell
   dotnet build ProxyTester.csproj
   ```
2. Run the tester:
   ```powershell
   dotnet run --project ProxyTester.csproj
   ```

This will test if your proxy server on localhost:8080 is responding correctly.

## Proxy Configuration

The application is pre-configured to use `http://localhost:8080` as the proxy server. Make sure your proxy server is running on this address before starting the application.

To change the proxy configuration, modify the `PROXY_URL` constant in `MainWindow.xaml.cs`.

## Usage

1. **Start your proxy server** on localhost:8080
2. **Test the proxy** (optional but recommended):
   ```powershell
   dotnet run --project ProxyTester.csproj
   ```
3. **Launch the YouTube browser**:
   ```powershell
   dotnet run --project YouTubeBrowser.csproj
   ```
4. The browser will automatically open with one tab navigated to YouTube
5. **Create new tabs** using the "New Tab" button
6. **Switch between tabs** by clicking on tab headers
7. **Close tabs** using the "Close Tab" button (at least one tab must remain open)
8. Use the navigation controls (Back, Forward, Refresh, Home) - they work on the currently active tab
9. Enter custom URLs in the address bar and press Enter or click "Go"

### Material Design Features:
- **🎨 Dark Theme**: Modern dark theme with red primary and amber accent colors
- **📱 Responsive Layout**: Clean, organized interface with proper spacing and elevation
- **⚡ Icon-based Navigation**: Vector icons for all navigation controls with tooltips
- **🎯 Smart Tab Headers**: Icons automatically change based on website content
- **📍 Enhanced Address Bar**: Material Design text field with search and web icons
- **🎪 Color Zones**: Primary/secondary color zones for visual hierarchy
- **📊 Material Cards**: Elevated content areas for better visual separation
- **🔧 Tool Tips**: Helpful tooltips showing keyboard shortcuts

### Multi-Tab Features:
- **Independent browsing**: Each tab maintains its own browsing history and state
- **Proxy support**: All tabs use the same proxy configuration
- **Dynamic tab titles**: Tab headers update automatically based on page titles
- **Resource management**: WebView2 instances are properly disposed when tabs are closed
- **Smart icons**: Tab icons change based on content (YouTube = YouTube icon, Google = Google icon, etc.)

## Project Structure

- `YouTubeBrowser.csproj` - Main WPF application project
- `MainWindow.xaml` - UI layout definition
- `MainWindow.xaml.cs` - Main window logic and WebView2 configuration
- `App.xaml` / `App.xaml.cs` - Application entry point
- `ProxyTester.csproj` - Console utility to test proxy connectivity
- `ProxyTesterProgram.cs` - Proxy testing logic

## Troubleshooting

### Application won't start
- Ensure .NET 8 is installed
- Check that WebView2 runtime is installed
- Try running `dotnet --version` to verify .NET 8 is available

### Proxy not working
- Run the proxy tester to verify your proxy server is running
- Check that your proxy server is listening on 127.0.0.1:8080
- Verify your proxy server supports HTTP CONNECT method for HTTPS sites

### WebView2 errors
- Update Windows to get the latest WebView2 runtime
- Try running the application as administrator
- Check Windows Event Viewer for detailed error messages

## Notes

- The application uses WebView2 which provides a modern Chromium-based browsing experience
- All web traffic will be routed through the configured proxy
- The proxy setting applies to all navigation within the application
- HTTPS sites (like YouTube) require your proxy to support the CONNECT method