#!/usr/bin/env bash
set -euo pipefail

INSTALL_DIR="$HOME/.local/bin"
CHANNEL="stable"
INSTALL_TARGET_SET=false

for ARG in "$@"; do
	case "$ARG" in
	--help | -h)
		echo "Usage: $0 [--dev] [--system|<install_dir>]"
		echo "  default: latest stable release into $HOME/.local/bin"
		echo "  --dev: latest development build (replaces the installed version)"
		echo "  --system: /usr/local/bin (may require sudo)"
		exit 0
		;;
	--dev)
		CHANNEL="dev"
		continue
		;;
	--system)
		ARG="/usr/local/bin"
		;;
	-*)
		echo "Unknown option: $ARG" >&2
		exit 1
		;;
	esac
	if [[ "$INSTALL_TARGET_SET" == true ]]; then
		echo "Specify only one install directory or --system." >&2
		exit 1
	fi
	INSTALL_TARGET_SET=true
	INSTALL_DIR="$ARG"
done

REPO="cantti/tagselecta"

if ! mkdir -p "$INSTALL_DIR" 2>/dev/null; then
	echo "Cannot create install dir: $INSTALL_DIR"
	if [[ "$INSTALL_DIR" == "/usr/local/bin" ]]; then
		echo "Try: sudo bash install.sh --system"
	fi
	exit 1
fi

OS=$(uname -s | tr '[:upper:]' '[:lower:]')

case "$OS" in
linux)
	OS="linux"
	;;
darwin)
	OS="osx"
	;;
*)
	echo "Unsupported OS: $OS"
	exit 1
	;;
esac

ARCH=$(uname -m)

case "$ARCH" in
x86_64 | amd64)
	ARCH="x64"
	;;
arm64 | aarch64)
	ARCH="arm64"
	;;
*)
	echo "Unsupported architecture: $ARCH"
	exit 1
	;;
esac

# Expected asset format: tagselecta-<os>-<arch>.zip
ASSET_PREFIX="tagselecta-$OS-$ARCH"
echo "Detected platform: $OS-$ARCH"
echo "Looking for asset prefix: $ASSET_PREFIX"

API_URL="https://api.github.com/repos/$REPO/releases/latest"
if [[ "$CHANNEL" == "dev" ]]; then
	API_URL="https://api.github.com/repos/$REPO/releases/tags/dev"
fi
echo "Fetching latest $CHANNEL release for $REPO..."
JSON=$(curl -fsSL "$API_URL")

# Select correct binary asset
DOWNLOAD_URL=$(echo "$JSON" | grep "browser_download_url" | cut -d '"' -f 4 | grep "$ASSET_PREFIX" || true)

if [[ -z "$DOWNLOAD_URL" ]]; then
	echo "No matching asset found for platform: $ASSET_PREFIX"
	exit 1
fi

FILENAME=$(basename "$DOWNLOAD_URL")
TMPDIR=$(mktemp -d)

echo "Downloading $FILENAME ..."
curl -fL "$DOWNLOAD_URL" -o "$TMPDIR/$FILENAME"

echo "Extracting..."
unzip -q "$TMPDIR/$FILENAME" -d "$TMPDIR"

echo "Installing into $INSTALL_DIR..."

# Find the binary inside the extracted folder
BINARY_PATH=$(find "$TMPDIR" -type f -maxdepth 3 -name "tagselecta" | head -n 1)

if [[ -z "$BINARY_PATH" ]]; then
	echo "Error: Could not find the tagselecta binary in the archive."
	exit 1
fi

echo "Installing tagselecta → $INSTALL_DIR/tagselecta"
if [[ ! -w "$INSTALL_DIR" ]]; then
	echo "Install dir is not writable: $INSTALL_DIR"
	if [[ "$INSTALL_DIR" == "/usr/local/bin" ]]; then
		echo "Try: sudo bash install.sh --system"
	fi
	exit 1
fi

cp "$BINARY_PATH" "$INSTALL_DIR/tagselecta"
chmod +x "$INSTALL_DIR/tagselecta"

echo "Installation complete. Files installed into: $INSTALL_DIR"
