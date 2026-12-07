using System;
using System.Windows.Forms;
using BookmarkManager.WinForms.Services;

namespace Bookmark.WinForms.Forms
{
    public partial class frmAddGroup : Form
    {
        private const int MaxLength = 80;
        private readonly GroupService _groupService;

        private readonly ErrorProvider _errorProvider = new()
        {
            BlinkStyle = ErrorBlinkStyle.NeverBlink
        };

        public frmAddGroup(GroupService groupService)
        {
            _groupService = groupService;

            InitializeComponent();

            txtGroupName.MaxLength = MaxLength;

            AcceptButton = btnAddGroup;
            CancelButton = btnCancel;
            btnCancel.DialogResult = DialogResult.Cancel;

            btnAddGroup.Click += btnAddGroup_Click;
            txtGroupName.TextChanged += (_, _) => _errorProvider.SetError(txtGroupName, "");
        }

        private async void btnAddGroup_Click(object? sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            btnAddGroup.Enabled = false;
            try
            {
                // novo grupo vai para o fim da lista
                var grupos = await _groupService.ListAllAsync();
                var sequence = grupos.Count == 0 ? 1 : grupos.Max(g => g.Sequence) + 1;

                await _groupService.SaveAsync(id: 0, name: txtGroupName.Text, sequence: sequence);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar o grupo: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAddGroup.Enabled = true;
            }
        }

        private bool ValidarCampos()
        {
            var nome = txtGroupName.Text.Trim();
            string? erro = null;

            if (string.IsNullOrWhiteSpace(nome))
                erro = "Informe o nome do grupo.";
            else if (nome.Length < 2)
                erro = "O nome deve ter pelo menos 2 caracteres.";
            else if (nome.Length > MaxLength)
                erro = $"O nome deve ter no máximo {MaxLength} caracteres.";

            if (erro is not null)
            {
                _errorProvider.SetError(txtGroupName, erro);
                txtGroupName.Focus();
                txtGroupName.SelectAll();
                return false;
            }

            _errorProvider.SetError(txtGroupName, "");
            return true;
        }

    }
}