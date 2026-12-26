<p align="center">
  <img src="HashMe.png" width="100" alt="HashMe Logo">
</p>

<h1 align="center">HashMe</h1>

<p align="center">
  A simple, lightweight SHA-256 file hashing utility for Windows.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet">
  <img src="https://img.shields.io/badge/Platform-Windows-blue">
  <img src="https://img.shields.io/badge/Version-1.0.0-green">
  <img src="https://img.shields.io/badge/Architecture-x64-orange">
</p>

## Overview

HashMe makes generating SHA-256 file hashes quick and easy. Simply drag and drop your files into the application to calculate their hashes.

No installation, complicated settings, or command-line knowledge required.

## ✨ Features

- **Drag and Drop** — Add single or multiple files at once.
- **SHA-256 Hashing** — Generate SHA-256 checksums for any file type.
- **Session History** — Retain all filenames and hashes until the application closes.
- **Clipboard Support** — Easily copy hashes and filenames.
- **Background Processing** — Calculate hashes without freezing the interface.
- **Minimalist Design** — Clean, intuitive, and easy to use.
- **Portable** — Single executable with no installation required.
- **Offline** — No internet connection required.

## 📥 Download

1. Navigate to the **Releases** section of this repository.
2. Download the latest `HashMe.exe`.
3. Launch the application.

The .NET runtime is included in the executable.

## 🚀 How to Use

1. Launch `HashMe.exe`.
2. Drag and drop one or more files into the application, or click **Add files**.
3. Wait for the SHA-256 hashes to be calculated.
4. Copy your results as needed.

### Tips

- Double-click a hash to copy it individually.
- Select multiple rows and click **Copy selected** to copy filenames and hashes.
- Hover over a filename to display its full file path.
- Add additional files without losing previous results.
- Close the application to clear the session history.

## 📋 System Requirements

| Requirement | Specification |
|-------------|---------------|
| Operating System | Windows 10 / 11 |
| Architecture | x64 |
| .NET Runtime | Included |
| Installation | Not required |
| Internet Connection | Not required |

## 🔒 Privacy

HashMe processes all files locally on your computer.

- No file uploads
- No data collection
- No telemetry
- No saved hash history
- No modifications to source files

All session results are cleared when the application closes.

## 🛠️ Built With

- C#
- .NET 10
- Windows Forms
- System.Security.Cryptography

## 💻 Building from Source

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10)
- Windows x64

### Run

```powershell
dotnet run
```

### Build

```powershell
dotnet build -c Release
```

### Publish Self-Contained Executable

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -o publish
```

The compiled executable will be located in the `publish` directory.

## 📁 Project Structure

```text
HashMe/
├── Program.cs       # Application source code
├── HashMe.csproj    # Project configuration
├── HashMe.ico       # Application icon
├── HashMe.png       # Application logo
└── README.md        # Documentation
```

## 📝 Changelog

### v1.0.0
- Initial public release.
- SHA-256 file hashing.
- Multiple file drag-and-drop support.
- Clipboard functionality.
- Session history.
- Background file processing.
- Self-contained Windows executable.

## 🐛 Issues & Suggestions

Found a bug or have a feature request? Feel free to open an issue in this repository.

---

<p align="center">
  If you find HashMe useful, consider giving the repository a ⭐
</p>
