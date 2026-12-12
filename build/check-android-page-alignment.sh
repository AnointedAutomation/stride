#!/usr/bin/env bash
# Checks that every Android native library under deps/ is aligned for 16 KB memory pages, which Google Play requires.
#
# Usage: build/check-android-page-alignment.sh
# Exits 0 and prints the number of libraries when every LOAD segment of every library is aligned to at least 16384
# bytes. Exits 1 and lists the libraries that are below it, or when it finds no library at all: a moved folder must
# not pass silently.
set -euo pipefail

# The page size of Android 15 devices with 16 KB pages, and the least alignment Google Play accepts.
readonly minimum=16384

command -v readelf >/dev/null || { echo "::error::readelf is missing: install binutils."; exit 1; }

root=$(cd "$(dirname "$0")/.." && pwd)
mapfile -t libraries < <(find "$root/deps" -type f -name '*.so' -path '*Android*' | sort)

if [[ ${#libraries[@]} -eq 0 ]]; then
  echo "::error::No Android .so file under deps/: the folder moved, or the check no longer looks for it."
  exit 1
fi

failed=0
for library in "${libraries[@]}"; do
  path=${library#"$root/"}
  worst=
  segments=0
  while read -r align; do
    ((segments += 1))
    if ((align < minimum)) && [[ -z $worst || $align -lt $worst ]]; then
      worst=$align
    fi
  done < <(readelf -lW "$library" | awk '$1 == "LOAD" { print $NF }')

  if ((segments == 0)); then
    printf '::error::%s: no LOAD segment.\n' "$path"
    ((failed += 1))
  elif [[ -n $worst ]]; then
    printf '::error::%s: LOAD alignment 0x%x, below 0x%x.\n' "$path" "$worst" "$minimum"
    ((failed += 1))
  fi
done

if ((failed > 0)); then
  printf '::error::%d of %d Android libraries are not 16 KB page aligned.\n' "$failed" "${#libraries[@]}"
  exit 1
fi

printf '%d Android libraries are 16 KB page aligned.\n' "${#libraries[@]}"
