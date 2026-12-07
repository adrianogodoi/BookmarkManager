using Bookmark.WinForms.Domain;
using BookmarkManager.WinForms.Domain;
using BookmarkManager.WinForms.Services;

namespace Bookmark.WinForms.Forms
{
    public partial class frmAddBookmark : Form
    {
        private readonly BookmarkService _bookmarkService;
        private GroupModel _group;

        private readonly ErrorProvider _errorProvider = new()
        {
            BlinkStyle = ErrorBlinkStyle.NeverBlink
        };

        public frmAddBookmark(BookmarkService bookmarkService, GroupModel group)
        {
            _bookmarkService = bookmarkService;
            _group = group;

            InitializeComponent();

            AcceptButton = btnAddBookmark;
            CancelButton = btnCancel;
            btnCancel.DialogResult = DialogResult.Cancel;

            txtGroupName.Text = _group.Name;

            // mesmos limites das colunas do banco
            txtTitile.MaxLength = 200;
            txtUrl.MaxLength = 1000;
            txtDescription.MaxLength = 1000;

            txtTitile.TextChanged += (_, _) => _errorProvider.SetError(txtTitile, "");
        }

        private bool ValidarCampos()
        {
            var nome = txtTitile.Text.Trim();
            string? erro = null;

            if (string.IsNullOrWhiteSpace(nome))
                erro = "Informe o titulo do favorito.";
            else if (nome.Length < 2)
                erro = "O nome deve ter pelo menos 2 caracteres.";
            else if (nome.Length > txtTitile.MaxLength)
                erro = $"O nome deve ter no máximo {txtTitile.MaxLength} caracteres.";

            if (erro is not null)
            {
                _errorProvider.SetError(txtTitile, erro);
                txtTitile.Focus();
                txtTitile.SelectAll();
                return false;
            }

            _errorProvider.SetError(txtTitile, "");
            return true;
        }

        private async void btnAddBookmark_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            var bookmark = new BookmarkModel
            {
                Title = txtTitile.Text,
                Url = txtUrl.Text,
                Description = txtDescription.Text,
                GroupId = _group.Id
            };

            btnAddBookmark.Enabled = false;
            try
            {
                await _bookmarkService.SaveAsync(bookmark);
                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex) // validação do serviço (ex.: URL inválida)
            {
                MessageBox.Show(ex.Message, "Novo bookmark", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar o bookmark: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAddBookmark.Enabled = true;
            }
        }
    }
}