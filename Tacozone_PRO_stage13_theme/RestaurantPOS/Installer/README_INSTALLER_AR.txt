Stage 10 - Installer

1) Publish:
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true -o publish

2) Inno Setup:
- افتح Installer\RestaurantPOS.iss
- تأكد أن publish موجود داخل RestaurantPOS\publish
- Compile -> RestaurantPOS_Setup.exe
