using Bookmark.WinForms.Domain;
using Bookmark.WinForms.Forms;
using Bookmark.WinForms.Util;
using BookmarkManager.WinForms.Domain;
using BookmarkManager.WinForms.Services;
using BookmarkManager.WinForms.Services.Import;

namespace BookmarkManager.WinForms.Forms;

public partial class MainForm : Form
{
    private readonly BookmarkService _bookmarkService;
    private readonly GroupService _groupService;
    private GroupModel? _groupModelSelected;
    private BookmarkModel? _bookmarkModelSelected;

    public MainForm(GroupService groupService, BookmarkService bookmarkService)
    {
        _bookmarkService = bookmarkService;
        _groupService = groupService;

        InitializeComponent();
        ConfigurarCabecalhoTreeView();
        ConfigurarListView();
        ConfigurarToolStrip();
        ConfigurarTreeView();
    }

    private async void MainForm_Load(object sender, EventArgs e)
    {
        Configuration();
        await CarregarGruposAsync(); // também carrega os bookmarks
    }

    public void Configuration()
    {
        Text = "Revisão de Arquitetura - Bookmarks";
        Width = 600;
        Height = 400;
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
    }

    #region Configuração visual

    private void ConfigurarListView()
    {
        lvBookmark.View = View.Details;
        lvBookmark.FullRowSelect = true;
        lvBookmark.MultiSelect = false;
        lvBookmark.HideSelection = false;
        lvBookmark.GridLines = false;
        lvBookmark.ShowItemToolTips = true;

        // Cabeçalho desenhado manualmente (padding lateral); linhas com desenho padrão
        lvBookmark.OwnerDraw = true;
        lvBookmark.DrawColumnHeader += LvBookmark_DrawColumnHeader;
        lvBookmark.DrawItem += (_, e) => e.DrawDefault = true;
        lvBookmark.DrawSubItem += (_, e) => e.DrawDefault = true;

        int iconSize = (int)Math.Round(20 * DeviceDpi / 96f);
        var iconColor = lvBookmark.ForeColor;

        var imageList = new ImageList
        {
            ImageSize = new Size(iconSize, iconSize),
            ColorDepth = ColorDepth.Depth32Bit
        };

        CreateIcon(imageList, "link", "\uE71B", iconSize, iconColor);

        lvBookmark.SmallImageList?.Dispose();
        lvBookmark.SmallImageList = imageList; // no modo Details o ListView usa o SmallImageList

        // Altura do cabeçalho (padding vertical) — precisa vir antes de criar as colunas
        ListViewHeaderHeight.Apply(lvBookmark, (int)Math.Round(36 * DeviceDpi / 96f));

        lvBookmark.Columns.Clear();
        lvBookmark.Columns.Add("Título", 300);
        lvBookmark.Columns.Add("URL", 350);
        lvBookmark.Columns.Add("Grupo", 150);
        lvBookmark.Columns.Add("Criado em", 200);
        lvBookmark.Columns.Add("Atualizado em", 200);
    }

    private void ConfigurarCabecalhoTreeView()
    {
        const int paddingHorizontal = 10;
        int alturaCabecalho = (int)Math.Round(36 * DeviceDpi / 96f); // mesma altura do header do lvBookmark

        var container = treeGroups.Parent!;

        var cabecalho = new Panel
        {
            Dock = DockStyle.Top,
            Height = alturaCabecalho,
            BackColor = SystemColors.Control
        };

        var titulo = new Label
        {
            Text = "Grupos",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(paddingHorizontal - 3, 0, 0, 0), // o Label já tem ~3px de margem interna
            Font = new Font(treeGroups.Font, FontStyle.Bold),
            ForeColor = treeGroups.ForeColor
        };

        // linha inferior, igual à do header do ListView
        cabecalho.Paint += (_, e) =>
        {
            using var linha = new Pen(SystemColors.ControlDark);
            e.Graphics.DrawLine(linha, 0, cabecalho.Height - 1, cabecalho.Width, cabecalho.Height - 1);
        };
        titulo.Paint += (_, e) =>
        {
            using var linha = new Pen(SystemColors.ControlDark);
            e.Graphics.DrawLine(linha, 0, titulo.Height - 1, titulo.Width, titulo.Height - 1);
        };

        cabecalho.Controls.Add(titulo);
        container.Controls.Add(cabecalho);

        // o controle com Dock = Fill precisa ficar na frente para ocupar só o espaço que sobra
        treeGroups.Dock = DockStyle.Fill;
        treeGroups.BringToFront();

        // respiro lateral dentro da árvore
        container.Padding = new Padding(0);
        treeGroups.BorderStyle = BorderStyle.None;
        treeGroups.Indent = (int)Math.Round(20 * DeviceDpi / 96f);
    }

    private void LvBookmark_DrawColumnHeader(object? sender, DrawListViewColumnHeaderEventArgs e)
    {
        const int paddingHorizontal = 10;

        // fundo
        using (var fundo = new SolidBrush(SystemColors.Control))
            e.Graphics.FillRectangle(fundo, e.Bounds);

        // texto com recuo
        var areaTexto = new Rectangle(
            e.Bounds.X + paddingHorizontal,
            e.Bounds.Y,
            e.Bounds.Width - paddingHorizontal * 2,
            e.Bounds.Height);

        using var fonte = new Font(lvBookmark.Font, FontStyle.Bold);

        TextRenderer.DrawText(e.Graphics, e.Header?.Text, fonte, areaTexto, lvBookmark.ForeColor,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

        // separador entre colunas e linha inferior
        using var linha = new Pen(SystemColors.ControlDark);
        e.Graphics.DrawLine(linha, e.Bounds.Right - 1, e.Bounds.Top + 6, e.Bounds.Right - 1, e.Bounds.Bottom - 6);
        e.Graphics.DrawLine(linha, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
    }

    private void ConfigurarTreeView()
    {
        int iconSize = (int)Math.Round(20 * DeviceDpi / 96f);
        var iconColor = treeGroups.ForeColor;

        var imageList = new ImageList
        {
            ImageSize = new Size(iconSize, iconSize),
            ColorDepth = ColorDepth.Depth32Bit
        };

        CreateIcon(imageList, "folder", "\uE8B7", iconSize, iconColor);
        CreateIcon(imageList, "folderOpen", "\uE838", iconSize, iconColor);

        treeGroups.ImageList?.Dispose();
        treeGroups.ImageList = imageList;
        treeGroups.ItemHeight = iconSize + 6;
        treeGroups.HideSelection = false;
    }

    private void ConfigurarToolStrip()
    {
        const int buttonSize = 48;
        var buttonColor = ForeColor;

        toolStrip1.ImageScalingSize = new Size(buttonSize, buttonSize);

        var btnNewGroup = CreateButton("\uE8F4", "Novo grupo", buttonSize, buttonColor);
        var btnAddBookmark = CreateButton("\uE710", "Novo bookmark", buttonSize, buttonColor);
        var btnUpdate = CreateButton("\uE70F", "Editar", buttonSize, buttonColor);
        var btnDelete = CreateButton("\uE74D", "Excluir", buttonSize, buttonColor);
        var btnAtualizar = CreateButton("\uE72C", "Atualizar", buttonSize, buttonColor);
        var btnImport = CreateButton("\uE896", "Importar", buttonSize, buttonColor);
        var btnExport = CreateButton("\uE898", "Exportar", buttonSize, buttonColor);
        var btnImportarAtalhos = CreateButton("\uE838", "Importar atalhos de páginas web", buttonSize, buttonColor);
        var btnExportarAtalhos = CreateButton("\uE8B7", "Exportar para atalhos na Área de Trabalho", buttonSize, buttonColor);

        btnNewGroup.Click += btnAddGroup_Click;
        btnAddBookmark.Click += btnAddBookmark_Click;
        btnUpdate.Click += btnUpdate_Click;
        btnDelete.Click += btnDelete_Click;
        btnImport.Click += btnImport_Click;
        btnExport.Click += btnExport_Click;
        btnImportarAtalhos.Click += btnImportarAtalhos_Click;
        btnExportarAtalhos.Click += btnExportarAtalhos_Click;

        btnAtualizar.Click += async (_, _) => await CarregarGruposAsync();

        toolStrip1.Items.AddRange(new ToolStripItem[]
        {
            btnNewGroup,
            btnAddBookmark,
            btnUpdate,
            btnDelete,
            new ToolStripSeparator(),
            btnImport,
            btnExport,
            btnImportarAtalhos,
            btnExportarAtalhos,
            btnAtualizar
        });
    }

    private static ToolStripButton CreateButton(string glyph, string dica, int tamanho, Color cor)
    {
        return new ToolStripButton
        {
            Image = IconHelper.FromGlyph(glyph, cor, tamanho),
            Padding = new Padding(5),
            DisplayStyle = ToolStripItemDisplayStyle.Image,
            ToolTipText = dica
        };
    }

    private static void CreateIcon(ImageList imageList, string key, string glyph, int size, Color color)
    {
        if (imageList.Images.ContainsKey(key))
            imageList.Images.RemoveByKey(key);

        imageList.Images.Add(key, IconHelper.FromGlyph(glyph, color, size));
    }

    #endregion

    #region Carga de dados

    /// <summary>
    /// Recarrega os grupos e mantém selecionado o grupo informado
    /// (ou o que já estava selecionado). Também recarrega os bookmarks.
    /// </summary>
    private async Task CarregarGruposAsync(int? selecionarId = null)
    {
        string NodeTodos = "todos";
        var idParaSelecionar = selecionarId ?? _groupModelSelected?.Id;
        TreeNode? nodeParaSelecionar = null;
        TreeNode? nodeTodos = null;

        try
        {
            var grupos = await _groupService.ListAllAsync();

            treeGroups.BeginUpdate();
            treeGroups.Nodes.Clear();

            // Nó "Todos": Tag nulo => lista todos os bookmarks
            nodeTodos = new TreeNode("Todos")
            {
                Tag = null,
                Name = NodeTodos,
                ImageKey = "all",
                SelectedImageKey = "all"
            };
            treeGroups.Nodes.Add(nodeTodos);

            foreach (var grupo in grupos.OrderBy(g => g.Sequence))
            {
                var node = new TreeNode(grupo.Name)
                {
                    Tag = grupo,
                    Name = grupo.Id.ToString(),
                    ImageKey = "folder",
                    SelectedImageKey = "folderOpen"
                };

                treeGroups.Nodes.Add(node);

                if (grupo.Id == idParaSelecionar)
                    nodeParaSelecionar = node;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao carregar grupos: {ex.Message}", "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            treeGroups.EndUpdate();
        }

        // Sem grupo para selecionar (ou ele foi excluído) => seleciona "Todos"
        var alvo = nodeParaSelecionar ?? nodeTodos;

        if (alvo is not null && treeGroups.SelectedNode != alvo)
        {
            // dispara o AfterSelect, que atualiza _groupModelSelected e carrega os bookmarks
            treeGroups.SelectedNode = alvo;
        }
        else
        {
            _groupModelSelected = alvo?.Tag as GroupModel;
            await CarregarBookmarksAsync();
        }
    }

    private async Task CarregarBookmarksAsync(int? selecionarId = null)
    {
        try
        {
            var bookmarks = await _bookmarkService.ListAllAsync(_groupModelSelected?.Id);

            lvBookmark.BeginUpdate();
            lvBookmark.Items.Clear();
            _bookmarkModelSelected = null;

            foreach (var bm in bookmarks)
            {
                var item = new ListViewItem(bm.Title)
                {
                    Tag = bm,
                    Name = bm.Id.ToString(),
                    ToolTipText = bm.Description,
                    ImageKey = "link"
                };

                item.SubItems.Add(bm.Url);
                item.SubItems.Add(bm.Group?.Name);
                // gravadas em UTC; exibe no fuso local
                item.SubItems.Add(bm.CreatedAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm"));
                item.SubItems.Add(bm.UpdatedAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm"));

                lvBookmark.Items.Add(item);

                if (bm.Id == selecionarId)
                    item.Selected = true;   // dispara o SelectedIndexChanged
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao carregar bookmarks: {ex.Message}", "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            lvBookmark.EndUpdate();
        }
    }

    #endregion

    #region Adicionar

    private async void btnAddGroup_Click(object? sender, EventArgs e)
    {
        using var form = new frmAddGroup(_groupService);

        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        await CarregarGruposAsync();
    }

    private async void btnExportarAtalhos_Click(object? sender, EventArgs e)
    {
        var destino = WebShortcutWriter.PastaPadrao;

        var resposta = MessageBox.Show(
            $"Criar atalhos de todos os bookmarks em:\n\n{destino}\n\n" +
            "Cada grupo terá sua própria pasta. Atalhos já existentes não serão duplicados.",
            "Exportar atalhos",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (resposta != DialogResult.Yes)
            return;

        Cursor = Cursors.WaitCursor;
        try
        {
            var exportador = new BookmarkExportService(_groupService, _bookmarkService);
            var r = await exportador.ExportShortcutsAsync(destino);

            MessageBox.Show(
                $"Exportação concluída.\n\n" +
                $"Pastas criadas: {r.PastasCriadas}\n" +
                $"Atalhos criados: {r.AtalhosCriados}\n" +
                $"Ignorados (já existiam ou inválidos): {r.Ignorados}",
                "Exportar atalhos", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // abre a pasta no Explorer
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = r.PastaPrincipal,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro na exportação: {ex.Message}", "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private async void btnAddBookmark_Click(object? sender, EventArgs e)
    {
        if (_groupModelSelected is null)
        {
            MessageBox.Show("Selecione um grupo antes de adicionar um bookmark.", "Novo bookmark",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var form = new frmAddBookmark(_bookmarkService, _groupModelSelected);

        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        await CarregarBookmarksAsync();
    }

    #endregion

    private async void btnImport_Click(object? sender, EventArgs e)
    {
        using var form = new frmImportBookmark(_groupService, _bookmarkService);

        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        await CarregarGruposAsync();
    }

    private void btnExport_Click(object? sender, EventArgs e)
    {
        using var form = new frmExportBookmark(_groupService, _bookmarkService);
        form.ShowDialog(this);
    }

    #region Editar

    private async void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (treeGroups.Focused)
            await EditarGrupoAsync();
        else if (lvBookmark.Focused)
            await EditarBookmarkAsync();
        else
            MessageBox.Show("Selecione um grupo ou um bookmark para editar.", "Editar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private async Task EditarGrupoAsync()
    {
        if (_groupModelSelected is null)
        {
            MessageBox.Show("Selecione um grupo para editar.", "Editar grupo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var form = new frmEditGroup(_groupService, _groupModelSelected);

        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        await CarregarGruposAsync(form.GroupAtualizado?.Id);
        treeGroups.Focus();
    }

    private async Task EditarBookmarkAsync()
    {
        if (_bookmarkModelSelected is null)
        {
            MessageBox.Show("Selecione um bookmark para editar.", "Editar bookmark",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var bookmarkId = _bookmarkModelSelected.Id;

        using var form = new frmEditBookmark(_groupService, _bookmarkService, _bookmarkModelSelected);

        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        await CarregarBookmarksAsync(bookmarkId);
        lvBookmark.Focus();
    }

    #endregion

    #region Excluir

    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        if (treeGroups.Focused)
            await ExcluirGrupoAsync();
        else if (lvBookmark.Focused)
            await ExcluirBookmarkAsync();
        else
            MessageBox.Show("Selecione um grupo ou um bookmark para excluir.", "Excluir",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private async Task ExcluirGrupoAsync()
    {
        if (_groupModelSelected is null)
        {
            MessageBox.Show("Selecione um grupo para excluir.", "Excluir grupo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (!Confirmar($"Deseja realmente excluir o grupo \"{_groupModelSelected.Name}\"?"))
            return;

        try
        {
            await _groupService.DeleteAsync(_groupModelSelected.Id);

            _groupModelSelected = null;
            await CarregarGruposAsync();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Não foi possível excluir",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao excluir o grupo: {ex.Message}", "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task ExcluirBookmarkAsync()
    {
        if (_bookmarkModelSelected is null)
        {
            MessageBox.Show("Selecione um bookmark para excluir.", "Excluir bookmark",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (!Confirmar($"Deseja realmente excluir o bookmark \"{_bookmarkModelSelected.Title}\"?"))
            return;

        try
        {
            await _bookmarkService.DeleteAsync(_bookmarkModelSelected.Id);
            await CarregarBookmarksAsync();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Não foi possível excluir",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao excluir o bookmark: {ex.Message}", "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnImportarAtalhos_Click(object? sender, EventArgs e)
    {
        using var dialogo = new FolderBrowserDialog
        {
            Description = "Escolha a pasta com os atalhos de páginas web (subpastas também serão lidas)",
            UseDescriptionForTitle = true,
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
        };

        if (dialogo.ShowDialog(this) != DialogResult.OK)
            return;

        Cursor = Cursors.WaitCursor;
        try
        {
            var importador = new BookmarkImportService(_groupService, _bookmarkService);
            var r = await importador.ImportShortcutsAsync(dialogo.SelectedPath);

            await CarregarGruposAsync();

            MessageBox.Show(
                $"Importação concluída.\n\n" +
                $"Grupos criados: {r.GruposCriados}\n" +
                $"Bookmarks importados: {r.BookmarksImportados}\n" +
                $"Ignorados (duplicados ou inválidos): {r.Ignorados}",
                "Importar atalhos", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

    private bool Confirmar(string mensagem)
    {
        return MessageBox.Show(
            $"{mensagem}\n\nEsta ação não pode ser desfeita.",
            "Confirmar exclusão",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    }

    #endregion

    #region Eventos de seleção

    private async void treeGroups_AfterSelect(object sender, TreeViewEventArgs e)
    {
        _groupModelSelected = e.Node?.Tag as GroupModel;
        await CarregarBookmarksAsync();
    }

    private void lvBookmark_SelectedIndexChanged(object sender, EventArgs e)
    {
        _bookmarkModelSelected = lvBookmark.SelectedItems.Count > 0
            ? lvBookmark.SelectedItems[0].Tag as BookmarkModel
            : null;
    }

    #endregion

    private void sairToolStripMenuItem_Click(object sender, EventArgs e)
    {
        this.Close();
    }

    private async void lvBookmark_MouseDoubleClick(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left && lvBookmark.HitTest(e.Location).Item is not null)
            await EditarBookmarkAsync();
    }
}