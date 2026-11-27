#!/usr/bin/env bash
# Creates GitHub issues for lines FROM..TO of manifest.tsv, skipping slugs already in created.tsv.
# Usage: bash create_batch.sh FROM TO   (1-based, inclusive)
set -u
cd "$(dirname "$0")"
GH="/c/Program Files/GitHub CLI/gh.exe"
touch created.tsv
sed -n "${1},${2}p" manifest.tsv | while IFS=$'\t' read -r slug title; do
    if grep -q "^${slug}"$'\t' created.tsv; then
        echo "skip ${slug} (already created)"
        continue
    fi
    url=$("$GH" issue create --title "$title" --body-file "$slug.md" --label "AjsAgent created this" --label "enhancement" 2>&1 | tail -1)
    case "$url" in
        https://github.com/*/issues/*) printf '%s\t%s\t%s\n' "$slug" "${url##*/}" "$title" >> created.tsv; echo "#${url##*/} $title" ;;
        *) echo "FAILED ${slug}: $url"; exit 1 ;;
    esac
done
