#!/usr/bin/env bash
# Checks that every NuGet package in a folder ships README.md at the package root and names it in
# its .nuspec, which is what nuget.org needs to show a package page.
set -euo pipefail

if [ "$#" -ne 1 ]; then
  echo "usage: $0 <folder-of-nupkg>" >&2
  exit 1
fi

folder=$1
shopt -s nullglob
packages=("$folder"/*.nupkg)
if [ "${#packages[@]}" -eq 0 ]; then
  echo "error: no .nupkg file in $folder" >&2
  exit 1
fi

for package in "${packages[@]}"; do
  name=$(basename "$package")
  if ! unzip -l "$package" | awk '{ print $4 }' | grep -qx 'README.md'; then
    echo "error: $name has no README.md at the package root" >&2
    exit 1
  fi
  if ! unzip -p "$package" '*.nuspec' | grep -q '<readme>README.md</readme>'; then
    echo "error: $name has no <readme>README.md</readme> in its .nuspec" >&2
    exit 1
  fi
done

echo "ok: ${#packages[@]} package(s) in $folder ship README.md"
