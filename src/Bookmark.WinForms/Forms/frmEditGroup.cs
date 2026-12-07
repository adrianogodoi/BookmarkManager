using System;
using System.Windows.Forms;
using Bookmark.WinForms.Domain;
using BookmarkManager.WinForms.Services;

namespace Bookmark.WinForms.Forms
{
    public partial class frmEditGroup : Form
    {
        private const int MaxLength = 80;
        private readonly GroupService _groupService;
        private readonly GroupModel _group;

        private readonly ErrorProvider _errorProvider = new()
        {
            BlinkStyle = ErrorBlinkStyle.NeverBlink
        };

        // Grupo já atualizado, para quem abriu o formulário
        public GroupModel? GroupAtualizado { get; private set; }

        public frmEditGroup(GroupService groupService, GroupModel group)
        {
            _groupService = groupService;
            _group = group;

            InitializeComponent();

            Text = "Editar grupo";
            txtGroupName.MaxLength = MaxLength;
            txtGroupName.Text = _group.Name;   // carrega o nome atual

            AcceptButton = btnUpdateGroup;
            CancelButton = btnCancel;
            btnCancel.DialogResult = DialogResult.Cancel;

            btnUpdateGroup.Click += btnUpdateGroup_Click;
            txtGroupName.TextChanged += (_, _) => _errorProvider.SetError(txtGroupName, "");

            Shown += (_, _) => txtGroupName.SelectAll();
        }

        private async void btnUpdateGroup_Click(object? sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            var nome = txtGroupName.Text.Trim();

            // Se nada mudou, só fecha
            if (nome == _group.Name)
            {
                DialogResult = DialogResult.Cancel;
                return;
            }

            btnUpdateGroup.Enabled = false;

            try
            {
                GroupAtualizado = await _groupService.SaveAsync(
                    id: _group.Id,
                    name: nome,
                    sequence: _group.Sequence);

                DialogResult = DialogResult.OK;
            }
            catch (InvalidOperationException ex) // regra de negócio, por exemplo nome duplicado
            {
                _errorProvider.SetError(txtGroupName, ex.Message);
                txtGroupName.Focus();
                txtGroupName.SelectAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar o grupo: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnUpdateGroup.Enabled = true;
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