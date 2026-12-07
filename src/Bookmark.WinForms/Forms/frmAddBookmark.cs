using Bookmark.WinForms.Domain;
using BookmarkManager.WinForms.Domain;
using BookmarkManager.WinForms.Services;

namespace Bookmark.WinForms.Forms
{
    public partial class frmAddBookmark : Form
    {
        private const int MaxLength = 80;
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

            txtTitile.MaxLength = MaxLength;

            AcceptButton = btnAddBookmark;
            CancelButton = btnCancel;
            btnCancel.DialogResult = DialogResult.Cancel;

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

        private async void btnAddBookmark_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            var bookmark = new BookmarkModel();

            bookmark.Id = 0;
            bookmark.Title = txtTitile.Text;
            bookmark.Url = "http://www.globo.com";
            bookmark.GroupId = _group.Id;

            var criado = await _bookmarkService.SaveAsync(bookmark);

            DialogResult = DialogResult.OK;
        }
    }
}