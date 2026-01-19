# YouTube Browser

A modern .NET 8 WPF application with Material Design UI that provides a multi-tab web browser specifically designed for browsing YouTube through a configurable proxy server.

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=dotnet)
![WPF](https://img.shields.io/badge/WPF-Windows-0078D6?style=flat&logo=windows)
![WebView2](https://img.shields.io/badge/WebView2-Browser-4285F4?style=flat&logo=microsoftedge)

## ✨ Features

- **🎨 Material Design UI** - Modern, clean interface with Material Design components
- **📱 Multi-tab Browsing** - Individual WebView2 instances per tab
- **🌐 WebView2 Engine** - Modern Chromium-based browser engine
- **🔗 Proxy Support** - Configurable proxy server via `appsettings.json`
- **⚡ Navigation Controls** - Material Design icons with tooltips and keyboard shortcuts
- **🎯 Smart Tab Icons** - Icons change based on content (YouTube, Google, Web)
- **📍 Enhanced Address Bar** - With hints and search functionality
- **🎪 Dynamic Theming** - Dark theme with Red/Amber color scheme
- **📊 Status Bar** - Material Design styled status information

## 📋 Requirements

- **.NET 8 SDK** or later
- **Windows 10/11**
- **WebView2 Runtime** (automatically installed with recent Windows updates)
- **Proxy Server** (optional - Squid proxy Docker setup included)

## 🚀 Quick Start

### 1. Clone the Repository

```powershell
git clone https://github.com/your-username/YouTubeBrowser.git
cd YouTubeBrowser
```

### 2. Configure Proxy (Optional)

Edit `src/YouTubeBrowser/appsettings.json` to set your proxy server:

```json
{
  "ProxySettings": {
    "Url": "http://localhost:8080"
  },
  "ApplicationSettings": {
    "DefaultUrl": "https://www.youtube.com"
  }
}
```

### 3. Build and Run

```powershell
cd src/YouTubeBrowser
dotnet restore
dotnet build
dotnet run
```

## 🐳 Docker Proxy Setup

A Squid proxy server configuration is included for easy proxy setup:

```powershell
cd src/docker
docker-compose up -d
```

This will start a Squid proxy on port `1521`.

## 📁 Project Structure

```
YoutubeBrowser/
├── src/
│   ├── YouTubeBrowser/          # Main WPF application
│   │   ├── MainWindow.xaml      # Main window UI (XAML)
│   │   ├── MainWindow.xaml.cs   # Main window logic
│   │   ├── App.xaml             # Application resources
│   │   ├── AppSettings.cs       # Configuration model
│   │   ├── appsettings.json     # Application configuration
│   │   └── Resources/           # Application resources
│   └── docker/
│       ├── docker-compose.yml   # Docker Compose for Squid proxy
│       └── squid.conf           # Squid proxy configuration
└── README.md
```

## 🔧 Configuration

### appsettings.json

| Setting | Description | Default |
|---------|-------------|---------|
| `ProxySettings.Url` | Proxy server URL | `http://localhost:8080` |
| `ApplicationSettings.DefaultUrl` | Default URL on new tabs | `https://www.youtube.com` |

## 📦 Dependencies

| Package | Version | Purpose |
|---------|---------|---------|
| Microsoft.Web.WebView2 | 1.0.2151.40 | Chromium-based browser engine |
| MaterialDesignThemes | 4.9.0 | Material Design UI components |
| MaterialDesignColors | 2.1.4 | Material Design color palettes |
| Microsoft.Extensions.Configuration | 8.0.0 | Configuration support |
| Microsoft.Extensions.Configuration.Json | 8.0.0 | JSON configuration provider |

## 🎮 Usage

1. **Launch the application** - Opens with YouTube in the first tab
2. **New Tab** - Click the "New Tab" button to create additional tabs
3. **Navigation** - Use Back, Forward, Refresh, and Home buttons
4. **Address Bar** - Enter URLs directly and press Enter or click "Go"
5. **Close Tab** - Click "Close Tab" (at least one tab must remain open)

### Keyboard Shortcuts

Navigation controls include tooltips showing available keyboard shortcuts.

## 🧪 Testing Proxy Connection

A proxy tester utility is included:

```powershell
cd src/YouTubeBrowser
dotnet run --project ProxyTester.csproj
```

## 🎨 Material Design Components

The application uses the following Material Design elements:

- **ColorZone** - Modern toolbar and status bar
- **Cards** - Content sections with elevation
- **PackIcons** - Vector icons for navigation
- **Material Buttons** - Styled action buttons
- **Enhanced TextBox** - Address bar with hints and icons
- **TabControl** - Material Design styled tabs

## 📄 License

This project is provided as-is for educational and personal use.

## 🤝 Contributing

Contributions are welcome! Please feel free to submit issues and pull requests.
