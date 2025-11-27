Command to test:

dotnet build \
  "/Users/devsweet/jgore-dev/sweet5/apps/sweet-client/maui/SweetMauiApp/SweetMauiApp.csproj" \
  "-t:Build;Run" \
  -p:GenerateFullPaths=true \
  -p:Configuration=Release \
  -f net10.0-ios \
  -p:RuntimeIdentifier=ios-arm64 \
  -p:_DeviceName=00008101-000A18A92E85001E

dotnet build \
  "MauiTestingApp/MauiTestingApp.csproj" \
  "-t:Build;Run" \
  -p:GenerateFullPaths=true \
  -p:Configuration=Release \
  -f net10.0-ios \
  -p:RuntimeIdentifier=ios-arm64 \
  -p:_DeviceName=00008101-000A18A92E85001E