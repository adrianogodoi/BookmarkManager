using BookmarkManager.WinForms.Services;
using BookmarkManager.WinForms.Services.Import;

namespace Bookmark.WinForms.Forms
{
    public partial class frmImportBookmark : Form
    {
        private readonly GroupService _groupService;
        private readonly BookmarkService _bookmarkService;

        public frmImportBookmark(GroupService groupService, BookmarkService bookmarkService)
        {
            _groupService = groupService;
            _bookmarkService = bookmarkService;
            InitializeComponent();
        }

        private void frmImportBookmark_Load(object sender, EventArgs e)
        {

        }

        private async void btnImport_Click(object sender, EventArgs e)
        {
           if(cmbBrowser.Text.Equals("Opera GX")){
                await ImportOperaGX();
                return;
            }
        }

        public async Task ImportOperaGX()
        {
            var resposta = MessageBox.Show(
              "Importar os favoritos do Opera GX para o banco?\n\nURLs já cadastradas serão ignoradas.",
              "Importar do Opera GX",
              MessageBoxButtons.YesNo,
              MessageBoxIcon.Question);

            if (resposta != DialogResult.Yes)
                return;

            Cursor = Cursors.WaitCursor;
            try
            {
                var importador = new BookmarkImportService(_groupService, _bookmarkService);
                var r = await importador.ImportOperaGxAsync();

                MessageBox.Show(
                    $"Importação concluída.\n\n" +
                    $"Grupos criados: {r.GruposCriados}\n" +
                    $"Bookmarks importados: {r.BookmarksImportados}\n" +
                    $"Ignorados (duplicados ou inválidos): {r.Ignorados}",
                    "Importar do Opera GX", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // OK faz a tela principal recarregar os grupos e bookmarks
                DialogResult = DialogResult.OK;
            }
            catch (FileNotFoundException ex)
            {
                MessageBox.Show($"{ex.Message}\n\n{ex.FileName}", "Importar do Opera GX",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro na importação: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
