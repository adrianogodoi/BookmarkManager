using BookmarkManager.WinForms.Services;
using BookmarkManager.WinForms.Services.Import;

namespace Bookmark.WinForms.Forms
{
    public partial class frmExportBookmark : Form
    {
        private readonly GroupService _groupService;
        private readonly BookmarkService _bookmarkService;

        public frmExportBookmark(GroupService groupService, BookmarkService bookmarkService)
        {
            _groupService = groupService;
            _bookmarkService = bookmarkService;
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void btnImport_Click(object sender, EventArgs e)
        {
            if (cmbBrowser.Text.Equals("Opera GX"))
            {
                await ExportarOperaGX();
                return;
            }
        }

        public async Task ExportarOperaGX()
        {
            var resposta = MessageBox.Show(
        "Exportar os bookmarks para o Opera GX?\n\n" +
        $"Eles serão colocados na pasta \"{OperaGxBookmarkWriter.PastaRaiz}\" da Barra de favoritos.\n" +
        "O Opera GX precisa estar fechado. Um backup do arquivo de favoritos será criado antes.",
        "Exportar para o Opera GX",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (resposta != DialogResult.Yes)
                return;

            Cursor = Cursors.WaitCursor;
            try
            {
                var exportador = new BookmarkExportService(_groupService, _bookmarkService);
                var r = await exportador.ExportOperaGxAsync();

                MessageBox.Show(
                    $"Exportação concluída.\n\n" +
                    $"Pastas criadas: {r.PastasCriadas}\n" +
                    $"Bookmarks exportados: {r.BookmarksExportados}\n" +
                    $"Ignorados (já existiam no Opera): {r.Ignorados}\n\n" +
                    $"Backup: {r.Backup}",
                    "Exportar para o Opera GX", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex) // Opera aberto
            {
                MessageBox.Show(ex.Message, "Exportar para o Opera GX",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro na exportação: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                this.Close();
            }
        }
    }
}
