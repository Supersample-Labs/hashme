using System.Security.Cryptography;

namespace HashMe;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new HashWindow());
    }
}

internal sealed class HashWindow : Form
{
    private static readonly Color Ink = Color.FromArgb(22, 39, 61);
    private static readonly Color Accent = Color.FromArgb(0, 108, 100);
    private readonly DataGridView results = new();
    private readonly Label status = new();
    private readonly Button copy = new();
    private readonly Queue<(string Path, DataGridViewRow Row)> pending = new();
    private readonly CancellationTokenSource closing = new();
    private bool busy;
    private int completed, failed;

    public HashWindow()
    {
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "HashMe";
        Icon = new Icon(typeof(HashWindow), "HashMe.ico");
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1040, 560);
        MinimumSize = new Size(680, 400);
        BackColor = Color.White;
        ForeColor = Ink;
        Font = new Font("Segoe UI", 10);

        var header = new Panel { Dock = DockStyle.Top, Height = 92, BackColor = Ink };
        header.Controls.Add(new Label {
            Text = "HashMe", AutoSize = true, Location = new Point(18, 10),
            Font = new Font("Segoe UI", 19, FontStyle.Bold), ForeColor = Color.White
        });
        header.Controls.Add(new Label {
            Text = "Drop files anywhere to add them to this session.", AutoSize = true,
            Location = new Point(21, 52), ForeColor = Color.FromArgb(205, 225, 236)
        });
        var browse = new Button {
            Text = "+  Add files", BackColor = Color.FromArgb(111, 234, 206),
            ForeColor = Ink, FlatStyle = FlatStyle.Flat, Size = new Size(124, 38),
            Location = new Point(header.Width - 146, 27), Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        browse.FlatAppearance.BorderSize = 0;
        browse.Click += (_, _) => {
            using var dialog = new OpenFileDialog { Multiselect = true, Title = "Add files" };
            if (dialog.ShowDialog(this) == DialogResult.OK) AddFiles(dialog.FileNames);
        };
        header.Controls.Add(browse);

        var footer = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Color.FromArgb(244, 247, 250) };
        status.AutoSize = true;
        status.Location = new Point(20, 20);
        copy.Text = "Copy selected";
        copy.Size = new Size(144, 36);
        copy.Location = new Point(footer.Width - 166, 12);
        copy.Anchor = AnchorStyles.Right | AnchorStyles.Top;
        copy.FlatStyle = FlatStyle.Flat;
        copy.ForeColor = Color.White;
        copy.BackColor = Accent;
        copy.FlatAppearance.BorderSize = 0;
        copy.Click += (_, _) => CopyRows(false);
        footer.Controls.AddRange([status, copy]);

        results.Dock = DockStyle.Fill;
        results.BackgroundColor = Color.White;
        results.BorderStyle = BorderStyle.None;
        results.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        results.GridColor = Color.FromArgb(232, 237, 242);
        results.RowHeadersVisible = false;
        results.AllowUserToAddRows = results.AllowUserToDeleteRows = results.AllowUserToResizeRows = false;
        results.ReadOnly = true;
        results.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        results.EnableHeadersVisualStyles = false;
        results.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        results.ColumnHeadersHeight = 40;
        results.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle {
            BackColor = footer.BackColor, ForeColor = Ink, Font = new Font(Font, FontStyle.Bold),
            Padding = new Padding(14, 0, 0, 0)
        };
        results.DefaultCellStyle = new DataGridViewCellStyle {
            Padding = new Padding(14, 0, 0, 0), ForeColor = Ink,
            SelectionBackColor = Color.FromArgb(218, 246, 240), SelectionForeColor = Ink
        };
        results.RowTemplate.Height = 38;
        results.Columns.Add(new DataGridViewTextBoxColumn {
            HeaderText = "File name", MinimumWidth = 200, AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
            SortMode = DataGridViewColumnSortMode.NotSortable
        });
        var mono = new Font("Consolas", 10);
        results.Columns.Add(new DataGridViewTextBoxColumn {
            HeaderText = "SHA-256", Width = TextRenderer.MeasureText(new string('A', 64), mono).Width + 48,
            DefaultCellStyle = new DataGridViewCellStyle { Font = mono, ForeColor = Accent },
            SortMode = DataGridViewColumnSortMode.NotSortable
        });
        results.SelectionChanged += (_, _) => copy.Enabled = results.SelectedRows.Count > 0;
        results.CellDoubleClick += (_, e) => {
            if (e.RowIndex >= 0 && e.ColumnIndex == 1) CopyRows(true);
        };
        results.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
        copy.Enabled = false;
        Controls.AddRange([results, header, footer]);
        EnableDrops(this);
        UpdateStatus();
        FormClosed += (_, _) => closing.Cancel();
    }

    private void EnableDrops(Control control)
    {
        control.AllowDrop = true;
        control.DragEnter += (_, e) => e.Effect = e.Data?.GetDataPresent(DataFormats.FileDrop) == true
            ? e.AllowedEffect & DragDropEffects.Copy : DragDropEffects.None;
        control.DragDrop += (_, e) => {
            if (e.Data?.GetData(DataFormats.FileDrop) is string[] files) AddFiles(files);
        };
        foreach (Control child in control.Controls) EnableDrops(child);
    }

    private async void AddFiles(string[] files)
    {
        foreach (var path in files)
        {
            var row = results.Rows[results.Rows.Add(Path.GetFileName(path), "Queued")];
            row.Cells[0].ToolTipText = path;
            pending.Enqueue((path, row));
        }
        UpdateStatus();
        if (busy) return;
        busy = true;
        var token = closing.Token;
        try
        {
            while (pending.TryDequeue(out var item))
            {
                var cell = item.Row.Cells[1];
                cell.Value = "Hashing...";
                try
                {
                    var hash = await Task.Run(() => ComputeHash(item.Path, token), token);
                    if (token.IsCancellationRequested) return;
                    cell.Value = hash;
                    completed++;
                }
                catch (OperationCanceledException) when (token.IsCancellationRequested) { return; }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or
                    ArgumentException or NotSupportedException or CryptographicException)
                {
                    if (token.IsCancellationRequested) return;
                    cell.Value = "Error - " + ex.Message;
                    cell.Style.ForeColor = Color.Firebrick;
                    failed++;
                }
                UpdateStatus();
            }
        }
        finally { busy = false; }
    }

    private static async Task<string> ComputeHash(string path, CancellationToken token)
    {
        if (Directory.Exists(path)) throw new IOException("Drop individual files instead of folders.");
        await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read,
            65536, FileOptions.Asynchronous | FileOptions.SequentialScan);
        return Convert.ToHexString(await SHA256.HashDataAsync(stream, token));
    }

    private void UpdateStatus()
    {
        var remaining = results.Rows.Count - completed - failed;
        status.Text = results.Rows.Count == 0 ? "No files added" : $"{completed:N0} hashed"
            + (remaining > 0 ? $"    {remaining:N0} remaining" : "")
            + (failed > 0 ? $"    {failed:N0} failed" : "");
    }

    private void CopyRows(bool hashesOnly)
    {
        var lines = results.SelectedRows.Cast<DataGridViewRow>().OrderBy(row => row.Index)
            .Where(row => !hashesOnly || row.Cells[1].Value is string { Length: 64 } value && !value.StartsWith("Error"))
            .Select(row => (hashesOnly ? "" : $"{row.Cells[0].Value}\t") + row.Cells[1].Value);
        var content = string.Join(Environment.NewLine, lines);
        if (content.Length == 0) return;
        try { Clipboard.SetText(content); }
        catch (System.Runtime.InteropServices.ExternalException)
        {
            MessageBox.Show(this, "The clipboard is busy. Try copying again.", Text);
        }
    }
}
