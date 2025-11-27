# File Selector Issue
Trying to select a file using FilePicker.Default.PickAsync() on an iOS app. When running in debug mode, this works fine. When running compiled using the release configuration, the picker opens, but then silently fails - no obvious error, try catch doesn't run.

This was working on an earlier RC/beta version of .NET 10 but unsure which.

Was also testing an issue with geolocation so this is in this repo.

# Build command used in testing

dotnet build \
  "MauiTestingApp/MauiTestingApp.csproj" \
  "-t:Build;Run" \
  -p:GenerateFullPaths=true \
  -p:Configuration=Release \
  -f net10.0-ios \
  -p:RuntimeIdentifier=ios-arm64 \
  -p:_DeviceName=00008101-000A18A92E85001E
