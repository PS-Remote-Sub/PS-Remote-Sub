#!/usr/bin/env bash
# Publishes a Debug build, wraps it in a .app (so TCC permissions and Info.plist keys apply) and runs it.
set -euo pipefail

repo=$(cd "$(dirname "$0")/../.." && pwd)
cd "$repo"

# Build for this Mac's chip (arm64 or x86_64).
rid=osx-arm64
[ "$(uname -m)" = "x86_64" ] && rid=osx-x64

dotnet publish src/PSRemoteSub.App -f net10.0 -r "$rid" -c Debug -o artifacts/mac-dev/publish
tools/mac/make-app.sh artifacts/mac-dev/publish artifacts/mac-dev 0.0.0-dev
open -W "artifacts/mac-dev/PS Remote Sub.app"
