using Bookmark.WinForms.Domain;
using BookmarkManager.WinForms.Domain;
using BookmarkManager.WinForms.Services;

namespace Bookmark.WinForms.Forms
{
    public partial class frmEditBookmark : Form
    {
        private const int MaxLength = 80;
        private readonly BookmarkService _bookmarkService;
        private BookmarkModel _bookmarkToUpdate;

        private readonly ErrorProvider _errorProvider = new()
        {
            BlinkStyle = ErrorBlinkStyle.NeverBlink
        };

        public frmEditBookmark(BookmarkService bookmarkService, BookmarkModel bookmarkToUpdate)
        {
            _bookmarkService = bookmarkService;
            _bookmarkToUpdate = bookmarkToUpdate;

            InitializeComponent();

            txtTitile.MaxLength = MaxLength;

            AcceptButton = btnUpdateBookmark;
            CancelButton = btnCancel;
            btnCancel.DialogResult = DialogResult.Cancel;

            txtTitile.TextChanged += (_, _) => _errorProvider.SetError(txtTitile, "");

            txtTitile.Text = _bookmarkToUpdate.Title;
        }

        private bool ValidarCampos()
        {
            var nome = txtTitile.Text.Trim();
            string? erro = null;

            if (string.IsNullOrWhiteSpace(nome))
                erro = "Informe o titulo do favorito.";
            else if (nome.Length < 2)
                erro = "O nome deve ter pelo menos 2 caracteres.";
            else if (nome.Length > MaxLength)
                erro = $"O nome deve ter no máximo {MaxLength} caracteres.";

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


        private async void btnUpdateBookmark_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            _bookmarkToUpdate.Title = txtTitile.Text;

            var criado = await _bookmarkService.SaveAsync(_bookmarkToUpdate);

            DialogResult = DialogResult.OK;
        }
    }
}