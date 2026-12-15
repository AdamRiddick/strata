#!/bin/sh
set -eu

if [ "$#" -eq 0 ]; then
  printf 'Usage: %s <project.csproj> [project.csproj ...]\n' "$0" >&2
  exit 2
fi

export Configuration="${Configuration:-Release}"
report_root="${STRATA_LICENCE_REPORT_DIR:-${TMPDIR:-/tmp}}"
mkdir -p "$report_root"

jq -e 'type == "array" and length > 0 and all(.[]; type == "string" and length > 0)' \
  .config/allowed-dependency-licences.json >/dev/null
dotnet tool restore

for project in "$@"; do
  dotnet restore "$project" --locked-mode
  assets_file=$(dotnet msbuild "$project" -getProperty:ProjectAssetsFile)
  report_dir=$(mktemp -d "$report_root/$(basename "$project" .csproj).XXXXXXXX")
  jq -e '.targets | select(type == "object" and length > 0)' "$assets_file" \
    > "$report_dir/dependency-graph.json"
  dotnet tool run nuget-license -i "$project" --include-transitive \
    --allowed-license-types .config/allowed-dependency-licences.json \
    --output JsonPretty --file-output "$report_dir/dependency-licences.json"
  jq -e --slurpfile graph "$report_dir/dependency-graph.json" '
    def resolved:
      [$graph[0][] | to_entries[] | select(.value.type == "package")
        | .key | split("/") | [(.[0] | ascii_downcase), .[1]]] | unique;
    def scanned:
      [.[] | [(.PackageId | ascii_downcase), .PackageVersion]] | unique;
    type == "array"
    and all(.[]; ((.ValidationErrors // []) | length == 0) and
      (.License | type == "string" and length > 0))
    and ((resolved - scanned) | length == 0)
  ' "$report_dir/dependency-licences.json" >/dev/null
  printf 'Licence reports: %s\n' "$report_dir"
done
