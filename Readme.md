
Para executar migrations acesse src\BookmarkManager.WinForms e execute o comando abaixo:

dotnet ef migrations remove --project Bookmark.WinForms.csproj --startup-project Bookmark.WinForms.csproj

dotnet ef migrations add AddNotesToBookmark --project Bookmark.WinForms.csproj --startup-project Bookmark.WinForms.csproj