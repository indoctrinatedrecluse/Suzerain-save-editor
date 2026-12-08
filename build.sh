#!/bin/bash
# ==============================================================================
# Suzerain Save Editor - Windows Build Script (Cygwin/Git Bash)
# ==============================================================================
# Dependencies needed to run this script:
# 1. .NET 11 SDK (Must be installed manually from Microsoft)
# 2. .NET MAUI Workload (Will be installed by this script if missing)
# ==============================================================================

signing_mode="${1:-nosign}"
if [ "$signing_mode" != "sign" ] && [ "$signing_mode" != "nosign" ]; then
    echo "Usage: ./build.sh [sign|nosign]"
    exit 1
fi

case "$(uname -s 2>/dev/null)" in
    CYGWIN*|MINGW*|MSYS*) ;;
    *) echo "This script publishes the Windows x64 app. Run it from Windows using PowerShell, Git Bash, or Cygwin." >&2; exit 1 ;;
esac

echo "====================================="
echo "Starting Build for Suzerain Save Editor ($signing_mode)"
echo "====================================="

# Check if dotnet is installed
if ! command -v dotnet &> /dev/null
then
    echo ".NET SDK is not installed or not in PATH. Please install .NET 11 SDK."
    exit 1
fi

# Check for MAUI workload
echo "Checking for MAUI workload..."
if ! dotnet workload list | grep -qE '^[[:space:]]*maui-windows[[:space:]]'; then
    echo "Windows MAUI workload not found. Installing..."
    if ! dotnet workload install maui-windows; then
        echo "Failed to install MAUI workload."
        exit 1
    fi
else
    echo "MAUI workload is already installed."
fi

# Restore NuGet packages first to generate the assets file
echo "Restoring NuGet packages..."
if ! dotnet restore; then
    echo "Failed to restore packages."
    exit 1
fi

# Clean previous build artifacts
echo "Cleaning previous build..."
if ! dotnet clean; then
    echo "Failed to clean the project."
    exit 1
fi

# Publish the single-file executable
echo "Publishing the application (Release mode, Windows x64)..."
# The publish command will implicitly run restore again, which is expected.
dotnet publish -f net11.0-windows10.0.19041.0 -c Release
if [ $? -ne 0 ]; then
    echo "Failed to publish the application."
    exit 1
fi

publish_path="bin/Release/net11.0-windows10.0.19041.0/win-x64/publish"
executable_path="$publish_path/SuzerainSaveEditor.exe"

if [ "$signing_mode" = "sign" ] && command -v pwsh &> /dev/null; then
    export CODE_SIGNING_GENERATE_SELF_SIGNED=true
    if ! pwsh -File "./sign-windows-executable.ps1" -ExecutablePath "$executable_path"; then
        echo "Code signing failed."
        exit 1
    fi
elif [ "$signing_mode" = "sign" ]; then
    echo "PowerShell is unavailable; cannot create a self-signed build."
    exit 1
else
    echo "Code signing disabled."
fi

echo "====================================="
echo "Build complete! The executable is located at:"
echo "bin/Release/net11.0-windows10.0.19041.0/win-x64/publish/SuzerainSaveEditor.exe"
echo "====================================="
