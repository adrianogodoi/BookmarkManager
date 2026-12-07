using Bookmark.WinForms.Domain;
using BookmarkManager.WinForms.Domain;
using BookmarkManager.WinForms.Services;

namespace Bookmark.WinForms.Forms
{
    public partial class frmEditBookmark : Form
    {
        private readonly BookmarkService _bookmarkService;
        private readonly GroupService _groupService;
        private BookmarkModel _bookmarkToUpdate;

        private readonly ErrorProvider _errorProvider = new()
        {
            BlinkStyle = ErrorBlinkStyle.NeverBlink
        };

        public frmEditBookmark(GroupService groupService, BookmarkService bookmarkService, BookmarkModel bookmarkToUpdate)
        {
            _bookmarkService = bookmarkService;
            _groupService = groupService;
            _bookmarkToUpdate = bookmarkToUpdate;

            InitializeComponent();

            AcceptButton = btnUpdateBookmark;
            CancelButton = btnCancel;

            // mesmos limites das colunas do banco
            txtTitile.MaxLength = 200;
            txtUrl.MaxLength = 1000;
            txtDescription.MaxLength = 1000;
            btnCancel.DialogResult = DialogResult.Cancel;

            txtTitile.TextChanged += (_, _) => _errorProvider.SetError(txtTitile, "");
            LoadBookmark();
        }

        public async void LoadBookmark()
        {
            txtTitile.Focus();
            txtTitile.Text = _bookmarkToUpdate.Title;
            txtUrl.Text = _bookmarkToUpdate.Url;
            txtDescription.Text = _bookmarkToUpdate.Description;

            await CarregarGruposAsync();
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


        private async void btnUpdateBookmark_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            if (cboGroup.SelectedValue is not int groupId)
            {
                MessageBox.Show("Selecione um grupo.", "Editar bookmark",  MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboGroup.Focus();
                return;
            }

            // trabalha numa cópia: se salvar falhar, o item da lista não fica alterado
            var bookmark = new BookmarkModel
            {
                Id = _bookmarkToUpdate.Id,
                Title = txtTitile.Text,
                Url = txtUrl.Text,
                Description = txtDescription.Text,
                GroupId = groupId
            };

            btnUpdateBookmark.Enabled = false;
            try
            {
                await _bookmarkService.SaveAsync(bookmark);
                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex) // validação do serviço (ex.: URL inválida)
            {
                MessageBox.Show(ex.Message, "Editar bookmark", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar o bookmark: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnUpdateBookmark.Enabled = true;
            }
        }

        private async Task CarregarGruposAsync()
        {
            try
            {
                var grupos = await _groupService.ListAllAsync();

                cboGroup.DisplayMember = nameof(GroupModel.Name); // texto exibido
                cboGroup.ValueMember = nameof(GroupModel.Id);     // valor usado para salvar
                cboGroup.DataSource = grupos.OrderBy(g => g.Sequence).ToList();

                cboGroup.SelectedValue = _bookmarkToUpdate.GroupId;       // grupo atual
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar grupos: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}