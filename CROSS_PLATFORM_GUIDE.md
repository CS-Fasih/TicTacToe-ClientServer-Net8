# Cross-Platform Deployment Guide

## Complete Guide to Running Tic-Tac-Toe Game on Windows, macOS, and Linux

This comprehensive guide covers how to install, build, and run the Tic-Tac-Toe Client-Server game on all major operating systems.

---

## Table of Contents
1. [Windows Setup](#windows-setup)
2. [macOS Setup](#macos-setup)
3. [Linux Setup](#linux-setup)
4. [Running the Application](#running-the-application)
5. [Network Configuration](#network-configuration)
6. [Troubleshooting](#troubleshooting)
7. [Platform-Specific Notes](#platform-specific-notes)

---

## Prerequisites (All Platforms)

### Required Software
- **.NET SDK 8.0 or higher**
- **Terminal/Command Prompt access**
- **Text editor or IDE** (optional but recommended)
  - Visual Studio Code (cross-platform)
  - Visual Studio (Windows/Mac)
  - JetBrains Rider (cross-platform)

### Recommended Tools
- **SQLite viewer** (optional, for database inspection)
- **Git** (for version control)

---

## Windows Setup

### Step 1: Install .NET SDK

#### Option A: Using Official Installer
1. **Download .NET SDK 8.0:**
   - Visit: https://dotnet.microsoft.com/download/dotnet/8.0
   - Click "Download .NET SDK x64" (or ARM64 for ARM processors)
   - File: `dotnet-sdk-8.0.xxx-win-x64.exe`

2. **Run the Installer:**
   - Double-click the downloaded `.exe` file
   - Follow the installation wizard
   - Accept the license agreement
   - Choose installation location (default recommended)
   - Wait for installation to complete

3. **Verify Installation:**
   - Open **Command Prompt** or **PowerShell**
   - Run:
     ```powershell
     dotnet --version
     ```
   - Expected output: `8.0.xxx`

#### Option B: Using Winget (Windows Package Manager)
```powershell
winget install Microsoft.DotNet.SDK.8
```

#### Option C: Using Chocolatey
```powershell
choco install dotnet-sdk
```

### Step 2: Download/Clone the Project

**Option A: If using Git:**
```powershell
cd C:\Users\YourUsername\Documents
git clone <repository-url>
cd TicTacToeGame
```

**Option B: Manual Download:**
1. Download the project ZIP file
2. Extract to: `C:\Users\YourUsername\Documents\TicTacToeGame`
3. Open Command Prompt/PowerShell

### Step 3: Build the Project

```powershell
cd C:\Users\YourUsername\Documents\TicTacToeGame
dotnet restore
dotnet build
```

Expected output:
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

### Step 4: Run the Application

**Terminal 1 - Server:**
```powershell
dotnet run server
```

**Terminal 2 - Client 1:**
```powershell
dotnet run client
```

**Terminal 3 - Client 2:**
```powershell
dotnet run client
```

### Windows-Specific Tips

#### Opening Multiple Command Prompts/PowerShell:
- **Method 1:** Press `Win + R`, type `cmd` or `powershell`, press Enter (repeat 3 times)
- **Method 2:** Right-click Start → "Terminal" or "PowerShell" (repeat 3 times)
- **Method 3:** Use Windows Terminal with tabs: `Ctrl + Shift + T` for new tab

#### Using Windows Terminal (Recommended):
1. Install from Microsoft Store: "Windows Terminal"
2. Open Windows Terminal
3. Press `Ctrl + Shift + T` to open new tabs
4. Run server in Tab 1, clients in Tabs 2 and 3

#### Database Location on Windows:
```
C:\Users\YourUsername\Documents\TicTacToeGame\bin\Debug\net8.0\TicTacToeGame.db
```

#### Viewing Database on Windows:
1. Download **DB Browser for SQLite**: https://sqlitebrowser.org/
2. Open the database file from the location above
3. Or use command line:
   ```powershell
   # Download sqlite3.exe first
   sqlite3.exe bin\Debug\net8.0\TicTacToeGame.db "SELECT * FROM Users;"
   ```

---

## macOS Setup

### Step 1: Install .NET SDK

#### Option A: Using Official Installer
1. **Download .NET SDK 8.0:**
   - Visit: https://dotnet.microsoft.com/download/dotnet/8.0
   - Choose appropriate installer:
     - **Intel Macs:** `dotnet-sdk-8.0.xxx-osx-x64.pkg`
     - **M1/M2/M3 Macs:** `dotnet-sdk-8.0.xxx-osx-arm64.pkg`

2. **Install:**
   - Double-click the `.pkg` file
   - Follow the installation wizard
   - Enter administrator password when prompted
   - Wait for installation to complete

3. **Verify Installation:**
   - Open **Terminal** (Cmd + Space → type "Terminal")
   - Run:
     ```bash
     dotnet --version
     ```
   - Expected output: `8.0.xxx`

#### Option B: Using Homebrew (Recommended)
```bash
# Install Homebrew if not installed
/bin/bash -c "$(curl -fsSL https://raw.githubusercontent.com/Homebrew/install/HEAD/install.sh)"

# Install .NET SDK
brew install --cask dotnet-sdk
```

### Step 2: Download/Clone the Project

**Using Terminal:**
```bash
cd ~/Documents
# If using Git:
git clone <repository-url>
cd TicTacToeGame

# Or if downloaded as ZIP:
unzip TicTacToeGame.zip
cd TicTacToeGame
```

### Step 3: Build the Project

```bash
cd ~/Documents/TicTacToeGame
dotnet restore
dotnet build
```

### Step 4: Run the Application

**Terminal 1 - Server:**
```bash
dotnet run server
```

**Terminal 2 - Client 1:**
```bash
dotnet run client
```

**Terminal 3 - Client 2:**
```bash
dotnet run client
```

### macOS-Specific Tips

#### Opening Multiple Terminal Windows:
- **Method 1:** `Cmd + N` for new window (repeat 3 times)
- **Method 2:** `Cmd + T` for new tab in same window
- **Method 3:** Right-click Terminal in Dock → New Window

#### Using iTerm2 (Recommended Alternative):
1. Install iTerm2: https://iterm2.com/
2. Or via Homebrew: `brew install --cask iterm2`
3. Split panes: `Cmd + D` (vertical), `Cmd + Shift + D` (horizontal)

#### Database Location on macOS:
```bash
~/Documents/TicTacToeGame/bin/Debug/net8.0/TicTacToeGame.db
```

#### Viewing Database on macOS:
```bash
# Using built-in sqlite3
sqlite3 bin/Debug/net8.0/TicTacToeGame.db "SELECT * FROM Users;"

# Or install DB Browser for SQLite
brew install --cask db-browser-for-sqlite
```

#### Firewall Configuration:
- Go to: System Preferences → Security & Privacy → Firewall
- Click "Firewall Options"
- Add `dotnet` to allowed applications if prompted

---

## Linux Setup

### Step 1: Install .NET SDK

#### Ubuntu / Debian
```bash
# Update package list
sudo apt update

# Install .NET SDK 8.0
sudo apt install dotnet-sdk-8.0
```

**For Ubuntu 24.04 (Noble) and later:**
```bash
# Add Microsoft package repository
wget https://packages.microsoft.com/config/ubuntu/$(lsb_release -rs)/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb

# Install .NET SDK
sudo apt update
sudo apt install dotnet-sdk-8.0
```

#### Fedora / RHEL / CentOS
```bash
# Add Microsoft repository
sudo rpm --import https://packages.microsoft.com/keys/microsoft.asc
sudo wget -O /etc/yum.repos.d/microsoft-prod.repo https://packages.microsoft.com/config/fedora/$(rpm -E %fedora)/prod.repo

# Install .NET SDK
sudo dnf install dotnet-sdk-8.0
```

#### Arch Linux / Manjaro
```bash
# Install from official repositories
sudo pacman -S dotnet-sdk

# Or from AUR
yay -S dotnet-sdk-8.0
```

#### openSUSE
```bash
sudo zypper install dotnet-sdk-8.0
```

#### Verify Installation (All Distros):
```bash
dotnet --version
```

### Step 2: Download/Clone the Project

```bash
cd ~/Downloads
# If using Git:
git clone <repository-url>
cd TicTacToeGame

# Or if downloaded:
unzip TicTacToeGame.zip
cd TicTacToeGame
```

### Step 3: Build the Project

```bash
dotnet restore
dotnet build
```

### Step 4: Run the Application

#### Option A: Manual (3 Terminals)

**Terminal 1 - Server:**
```bash
dotnet run server
```

**Terminal 2 - Client 1:**
```bash
dotnet run client
```

**Terminal 3 - Client 2:**
```bash
dotnet run client
```

#### Option B: Using the Provided Script

```bash
# Make script executable
chmod +x run.sh

# Run interactive menu
./run.sh
```

Select:
- Option 1: Build
- Option 2: Run Server
- (In new terminals) Option 3: Run Client

### Linux-Specific Tips

#### Opening Multiple Terminals:

**GNOME Terminal (Ubuntu/Fedora default):**
- `Ctrl + Alt + T` for new window
- `Ctrl + Shift + T` for new tab

**Konsole (KDE):**
- `Ctrl + Shift + N` for new window
- `Ctrl + Shift + T` for new tab

**Terminator (Recommended for tiling):**
```bash
sudo apt install terminator  # Ubuntu/Debian
# Or: sudo dnf install terminator  # Fedora
```
- `Ctrl + Shift + O` for horizontal split
- `Ctrl + Shift + E` for vertical split

**tmux (Terminal Multiplexer):**
```bash
# Install tmux
sudo apt install tmux  # Ubuntu/Debian

# Start tmux session
tmux

# Split panes
Ctrl+B then %  # Vertical split
Ctrl+B then "  # Horizontal split

# Navigate panes
Ctrl+B then arrow keys
```

#### Database Location on Linux:
```bash
~/Downloads/TicTacToeGame/bin/Debug/net8.0/TicTacToeGame.db
```

#### Viewing Database on Linux:
```bash
# Install SQLite CLI
sudo apt install sqlite3  # Ubuntu/Debian
sudo dnf install sqlite   # Fedora
sudo pacman -S sqlite     # Arch

# Query database
sqlite3 bin/Debug/net8.0/TicTacToeGame.db "SELECT * FROM Users;"

# Or install GUI viewer
sudo apt install sqlitebrowser  # Ubuntu/Debian
```

---

## Running the Application

### Basic Commands (All Platforms)

#### Build the Project:
```bash
dotnet build
```

#### Run as Server:
```bash
# Default port (5000)
dotnet run server

# Custom port
dotnet run server 8080
```

#### Run as Client:
```bash
# Connect to localhost:5000
dotnet run client

# Connect to specific host
dotnet run client 192.168.1.100

# Connect to specific host and port
dotnet run client 192.168.1.100 8080
```

#### Clean Build Artifacts:
```bash
dotnet clean
```

#### Restore NuGet Packages:
```bash
dotnet restore
```

### Game Commands (Same on All Platforms)

#### Login State:
```
REGISTER username password    # Create account
LOGIN username password        # Login to existing account
```

#### Chatting State:
```
!join                         # Join game queue
!scores                       # View leaderboard
Hello everyone!               # Send chat message
quit                          # Disconnect
```

#### Playing State:
```
MOVE row col                  # Make a move (e.g., MOVE 0 0)
!quit                         # Forfeit game
```

---

## Network Configuration

### Local Network Play (Same Computer)

**Server:**
```bash
dotnet run server
```

**Clients:**
```bash
dotnet run client
# or
dotnet run client localhost
# or
dotnet run client 127.0.0.1
```

### LAN Play (Multiple Computers on Same Network)

#### Step 1: Find Server's IP Address

**Windows:**
```powershell
ipconfig
# Look for "IPv4 Address" under your active network adapter
# Example: 192.168.1.100
```

**macOS:**
```bash
ifconfig | grep "inet "
# or
ipconfig getifaddr en0
# Example: 192.168.1.100
```

**Linux:**
```bash
ip addr show
# or
hostname -I
# Example: 192.168.1.100
```

#### Step 2: Start Server
```bash
dotnet run server
# Server starts on 0.0.0.0:5000 (listens on all interfaces)
```

#### Step 3: Configure Firewall

**Windows:**
```powershell
# Allow incoming connections on port 5000
netsh advfirewall firewall add rule name="TicTacToe Server" dir=in action=allow protocol=TCP localport=5000
```

**macOS:**
- System Preferences → Security & Privacy → Firewall → Firewall Options
- Add `dotnet` to allowed applications

**Linux (UFW):**
```bash
sudo ufw allow 5000/tcp
sudo ufw reload
```

**Linux (firewalld):**
```bash
sudo firewall-cmd --permanent --add-port=5000/tcp
sudo firewall-cmd --reload
```

#### Step 4: Connect Clients from Other Computers
```bash
# Replace 192.168.1.100 with your server's IP
dotnet run client 192.168.1.100
```

### Internet Play (Advanced)

**Note:** Requires port forwarding on router and potentially Dynamic DNS.

#### Step 1: Port Forwarding
1. Access router admin panel (usually 192.168.1.1 or 192.168.0.1)
2. Find "Port Forwarding" or "Virtual Server" settings
3. Forward external port 5000 to server's internal IP (port 5000)
4. Apply settings

#### Step 2: Find Public IP
```bash
curl ifconfig.me
# or visit: https://whatismyipaddress.com/
```

#### Step 3: Connect
```bash
dotnet run client YOUR_PUBLIC_IP
```

**Security Warning:** Running a game server on the internet without proper security measures is not recommended for production use.

---

## Troubleshooting

### Common Issues Across All Platforms

#### Issue: "dotnet: command not found"
**Solution:**
- Verify .NET SDK is installed: Check installation steps for your OS
- **Windows:** Add to PATH: `C:\Program Files\dotnet\`
- **macOS/Linux:** Restart terminal or run: `source ~/.bashrc` or `source ~/.zshrc`

#### Issue: "Build failed" or "Package restore failed"
**Solution:**
```bash
# Clear NuGet cache
dotnet nuget locals all --clear

# Restore packages
dotnet restore

# Clean and rebuild
dotnet clean
dotnet build
```

#### Issue: "Address already in use" or "Port 5000 is busy"
**Solution:**
```bash
# Use a different port
dotnet run server 8080

# Connect client to new port
dotnet run client localhost 8080
```

**Or kill process using port 5000:**

**Windows:**
```powershell
netstat -ano | findstr :5000
taskkill /PID <process_id> /F
```

**macOS/Linux:**
```bash
lsof -i :5000
kill -9 <process_id>
# or
sudo killall dotnet
```

#### Issue: "Connection refused"
**Solution:**
- Ensure server is running first
- Check firewall settings
- Verify correct IP address and port
- Ensure both machines are on same network (for LAN play)

#### Issue: "Database locked" or "Database is busy"
**Solution:**
```bash
# Close all instances of the application
# Delete database file
rm bin/Debug/net8.0/TicTacToeGame.db  # Linux/macOS
del bin\Debug\net8.0\TicTacToeGame.db  # Windows

# Restart application (database will be recreated)
```

### Platform-Specific Issues

#### Windows: Execution Policy Error
**Error:** "cannot be loaded because running scripts is disabled"

**Solution:**
```powershell
Set-ExecutionPolicy -Scope CurrentUser -ExecutionPolicy RemoteSigned
```

#### macOS: "cannot be opened because the developer cannot be verified"
**Solution:**
```bash
# Remove quarantine attribute
xattr -d com.apple.quarantine dotnet
```

#### Linux: Permission Denied
**Solution:**
```bash
# Make script executable
chmod +x run.sh

# Or run with bash
bash run.sh
```

---

## Platform-Specific Notes

### Windows

**Pros:**
- Visual Studio integration
- Windows Terminal with tabs
- Easy installer

**Cons:**
- Firewall prompts may appear
- Case-insensitive file system (shouldn't affect this project)

**Best Practices:**
- Use Windows Terminal or PowerShell 7+
- Install Windows Subsystem for Linux (WSL2) for Linux-like experience
- Use Visual Studio Code or Visual Studio

### macOS

**Pros:**
- Unix-based (similar to Linux)
- Excellent terminal support
- Homebrew package manager

**Cons:**
- May require Xcode Command Line Tools
- Gatekeeper security may prompt warnings

**Best Practices:**
- Use Homebrew for package management
- Use iTerm2 for better terminal experience
- Install Xcode Command Line Tools: `xcode-select --install`

### Linux

**Pros:**
- Native .NET support
- Best performance
- Advanced terminal tools (tmux, screen)
- Provided `run.sh` script works out of the box

**Cons:**
- Distribution-specific package managers
- May need manual .NET installation

**Best Practices:**
- Use package manager for installations
- Use `tmux` or `screen` for session management
- Take advantage of the `run.sh` script

---

## Performance Comparison

| Platform | Build Time | Runtime Performance | Database Performance |
|----------|-----------|---------------------|---------------------|
| Windows  | ~2-3 sec  | Excellent           | Good                |
| macOS    | ~2-3 sec  | Excellent           | Excellent           |
| Linux    | ~1-2 sec  | Excellent           | Excellent           |

**Note:** Performance differences are negligible for this application.

---

## Database File Locations Summary

| Platform | Default Database Path |
|----------|-----------------------|
| **Windows** | `C:\Users\{Username}\...\TicTacToeGame\bin\Debug\net8.0\TicTacToeGame.db` |
| **macOS** | `/Users/{Username}/.../TicTacToeGame/bin/Debug/net8.0/TicTacToeGame.db` |
| **Linux** | `/home/{username}/.../TicTacToeGame/bin/Debug/net8.0/TicTacToeGame.db` |

The database location is determined by:
```csharp
Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TicTacToeGame.db")
```

This ensures the database is always created in the application's binary directory, regardless of where the command is executed from.

---

## Quick Start Commands Summary

### Windows (PowerShell/CMD)
```powershell
# Build
cd C:\Users\YourUser\TicTacToeGame
dotnet build

# Run Server
dotnet run server

# Run Client (in new terminal)
dotnet run client
```

### macOS (Terminal)
```bash
# Build
cd ~/Documents/TicTacToeGame
dotnet build

# Run Server
dotnet run server

# Run Client (in new terminal)
dotnet run client
```

### Linux (Terminal)
```bash
# Build
cd ~/Downloads/TicTacToeGame
dotnet build

# Run Server
dotnet run server

# Run Client (in new terminal)
dotnet run client

# Or use the script
./run.sh
```

---

## Testing Cross-Platform Compatibility

### Test Scenario: Windows Server, Linux Client

**Windows (Server):**
```powershell
# Find Windows IP
ipconfig
# Note IPv4: 192.168.1.100

dotnet run server
```

**Linux (Client):**
```bash
dotnet run client 192.168.1.100
```

### Test Scenario: macOS Server, Windows Client

**macOS (Server):**
```bash
# Find macOS IP
ipconfig getifaddr en0
# Output: 192.168.1.101

dotnet run server
```

**Windows (Client):**
```powershell
dotnet run client 192.168.1.101
```

**Result:** Works seamlessly! The network protocol is platform-independent.

---

## Development Tools Recommendations

### Cross-Platform IDEs
1. **Visual Studio Code** (Recommended)
   - Windows: Download from https://code.visualstudio.com/
   - macOS: `brew install --cask visual-studio-code`
   - Linux: `sudo snap install code --classic`

2. **JetBrains Rider**
   - Full-featured .NET IDE
   - Available on all platforms
   - Free for students

### Platform-Specific IDEs
- **Windows:** Visual Studio 2022 Community (Free)
- **macOS:** Visual Studio for Mac

### Terminal Emulators
- **Windows:** Windows Terminal (Microsoft Store)
- **macOS:** iTerm2 (https://iterm2.com/)
- **Linux:** Terminator, Tilix, or Alacritty

---

## Advanced: Creating Portable Executables

### Self-Contained Deployment (No .NET Runtime Required)

**For Windows:**
```bash
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
# Output: bin/Release/net8.0/win-x64/publish/TicTacToeGame.exe
```

**For macOS (Intel):**
```bash
dotnet publish -c Release -r osx-x64 --self-contained true -p:PublishSingleFile=true
# Output: bin/Release/net8.0/osx-x64/publish/TicTacToeGame
```

**For macOS (Apple Silicon):**
```bash
dotnet publish -c Release -r osx-arm64 --self-contained true -p:PublishSingleFile=true
# Output: bin/Release/net8.0/osx-arm64/publish/TicTacToeGame
```

**For Linux:**
```bash
dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true
# Output: bin/Release/net8.0/linux-x64/publish/TicTacToeGame
```

### Running Published Executables

**Windows:**
```powershell
.\bin\Release\net8.0\win-x64\publish\TicTacToeGame.exe server
```

**macOS/Linux:**
```bash
./bin/Release/net8.0/linux-x64/publish/TicTacToeGame server
```

---

## Summary

This Tic-Tac-Toe Client-Server game is **fully cross-platform compatible**:

✅ **Windows:** Full support with PowerShell, CMD, or Windows Terminal  
✅ **macOS:** Full support with Terminal or iTerm2  
✅ **Linux:** Full support with bash and provided `run.sh` script  
✅ **Network:** Cross-platform network play works seamlessly  
✅ **Database:** SQLite works identically on all platforms  
✅ **Build:** Same build commands and output on all platforms  

**The application uses:**
- `Path.Combine()` for cross-platform file paths
- `AppDomain.CurrentDomain.BaseDirectory` for portable database location
- .NET 8.0 cross-platform runtime
- Standard TCP sockets (platform-independent networking)

**You can:**
- Build on one platform, run on another
- Mix platforms (Windows server, Linux clients, macOS clients)
- Deploy as self-contained executables for distribution
- Use the same commands and gameplay on all platforms

---

## Need Help?

- **Documentation:** Check README.md, QUICKSTART.md, and ARCHITECTURE.md
- **Commands:** See CHEATSHEET.md for quick reference
- **.NET Issues:** https://docs.microsoft.com/dotnet/
- **Platform Support:** https://github.com/dotnet/core/blob/main/release-notes/8.0/supported-os.md

---

**Happy Gaming on Any Platform! 🎮 🪟 🍎 🐧**
