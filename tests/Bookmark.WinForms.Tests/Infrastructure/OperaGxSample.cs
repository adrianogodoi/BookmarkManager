namespace Bookmark.WinForms.Tests.Infrastructure;

/// <summary>Arquivo "Bookmarks" do Opera GX (formato Chromium) usado nos testes.</summary>
public static class OperaGxSample
{
    /// <summary>
    /// Conteúdo:
    /// - Barra de favoritos: Google (solto), FTP (solto, URL não http),
    ///   pasta Dev (GitHub) e Dev/Docs (item sem nome)
    /// - Speed Dial: YouTube, dentro da "página" do Speed Dial
    /// - Lixeira: Lixo (deve ser ignorado)
    /// </summary>
    public const string Json = """
        {
          "checksum": "0123456789abcdef",
          "roots": {
            "bookmark_bar": {
              "id": "1", "name": "Barra de favoritos", "type": "folder",
              "children": [
                { "id": "5", "type": "url", "name": "Google", "url": "https://google.com/" },
                { "id": "6", "type": "folder", "name": "Dev", "children": [
                  { "id": "7", "type": "url", "name": "GitHub", "url": "https://github.com/" },
                  { "id": "8", "type": "folder", "name": "Docs", "children": [
                    { "id": "9", "type": "url", "name": "", "url": "https://learn.microsoft.com/" }
                  ] }
                ] },
                { "id": "10", "type": "url", "name": "FTP", "url": "ftp://files.example.com/" }
              ]
            },
            "other": { "id": "2", "name": "Outros", "type": "folder", "children": [] },
            "custom_root": {
              "speedDial": {
                "id": "3", "name": "Speed Dial", "type": "folder",
                "children": [
                  { "id": "20", "type": "folder", "name": "Página",
                    "meta_info": { "speed_dial_root_folder_guid": "abc" },
                    "children": [
                      { "id": "21", "type": "url", "name": "YouTube", "url": "https://youtube.com/" }
                    ] }
                ]
              },
              "trash": {
                "id": "4", "name": "Lixeira", "type": "folder",
                "children": [
                  { "id": "30", "type": "url", "name": "Lixo", "url": "https://lixo.example.com/" }
                ]
              }
            }
          },
          "version": 1
        }
        """;

    /// <summary>Maior "id" do arquivo acima.</summary>
    public const long MaiorId = 30;
}
