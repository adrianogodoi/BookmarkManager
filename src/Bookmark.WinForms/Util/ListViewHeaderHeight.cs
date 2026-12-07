using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Bookmark.WinForms.Util;

/// <summary>
/// Altera a altura do cabeçalho de um ListView (modo Details),
/// interceptando a mensagem HDM_LAYOUT do controle nativo.
/// </summary>
public sealed class ListViewHeaderHeight : NativeWindow
{
    private const int LVM_GETHEADER = 0x101F;
    private const int HDM_LAYOUT = 0x1205;

    // mantém o subclass vivo enquanto o ListView existir
    private static readonly ConditionalWeakTable<ListView, ListViewHeaderHeight> _instancias = new();

    private readonly int _height;

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT { public int Left, Top, Right, Bottom; }

    [StructLayout(LayoutKind.Sequential)]
    private struct WINDOWPOS
    {
        public IntPtr hwnd, hwndInsertAfter;
        public int x, y, cx, cy;
        public uint flags;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct HDLAYOUT { public IntPtr prc, pwpos; }

    private ListViewHeaderHeight(int height)
    {
        _height = height;
    }

    public static void Apply(ListView listView, int height)
    {
        var instancia = new ListViewHeaderHeight(height);
        _instancias.AddOrUpdate(listView, instancia);

        void Attach()
        {
            var header = SendMessage(listView.Handle, LVM_GETHEADER, IntPtr.Zero, IntPtr.Zero);
            if (header == IntPtr.Zero)
                return;

            if (instancia.Handle != IntPtr.Zero)
                instancia.ReleaseHandle();

            instancia.AssignHandle(header);

            // força o ListView a recalcular o layout do cabeçalho (gera HDM_LAYOUT)
            listView.BeginInvoke(() => ForcarRelayout(listView));
        }

        if (listView.IsHandleCreated)
            Attach();

        listView.HandleCreated += (_, _) => Attach();
        listView.HandleDestroyed += (_, _) =>
        {
            if (instancia.Handle != IntPtr.Zero)
                instancia.ReleaseHandle();
        };
    }

    private static void ForcarRelayout(ListView listView)
    {
        // um WM_SIZE faz o ListView reposicionar o cabeçalho
        var tamanho = listView.Size;
        listView.Size = new Size(tamanho.Width + 1, tamanho.Height);
        listView.Size = tamanho;
        listView.Invalidate(true);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == HDM_LAYOUT)
        {
            base.WndProc(ref m);

            var layout = Marshal.PtrToStructure<HDLAYOUT>(m.LParam);
            var pos = Marshal.PtrToStructure<WINDOWPOS>(layout.pwpos);
            var rect = Marshal.PtrToStructure<RECT>(layout.prc);

            pos.cy = _height;
            rect.Top = _height;

            Marshal.StructureToPtr(pos, layout.pwpos, false);
            Marshal.StructureToPtr(rect, layout.prc, false);

            m.Result = (IntPtr)1;
            return;
        }

        base.WndProc(ref m);
    }
}