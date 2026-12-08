#nullable disable
namespace temdeglel
{
    public partial class Form1 : Form
    {
        private MenuStrip menu;
        private ToolStrip tool;
        private StatusStrip status;
        private ToolStripStatusLabel lblReady, lblRow, lblCol;
        private int counter = 0;

        public Form1()
        {
            InitializeComponent();
            Text = "Тэмдэглэлийн дэвтэр";
            Size = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            IsMdiContainer = true;
            BuildMenu();
            BuildToolbar();
            BuildStatus();
            MainMenuStrip = menu;
            NewDoc();
        }
        private void Form1_Load(object sender, EventArgs e) { }

        private ToolStripMenuItem Item(string text, EventHandler click = null, Keys keys = Keys.None)
        {
            var it = new ToolStripMenuItem(text);
            if (click != null) it.Click += click;
            if (keys != Keys.None) it.ShortcutKeys = keys;
            return it;
        }

        private void BuildMenu()
        {
            menu = new MenuStrip();
            var file = Item("Файл");
            file.DropDownItems.Add(Item("Шинэ", (s, e) => NewDoc(), Keys.Control | Keys.N));
            file.DropDownItems.Add(Item("Нээх", OpenDoc, Keys.Control | Keys.O));
            file.DropDownItems.Add(Item("Хадгалах", SaveDoc, Keys.Control | Keys.S));
            file.DropDownItems.Add(new ToolStripSeparator());
            file.DropDownItems.Add(Item("Гарах", (s, e) => Close()));

            var edit = Item("Засвар");
            edit.DropDownItems.Add(Item("Таслах", (s, e) => Box()?.Cut(), Keys.Control | Keys.X));
            edit.DropDownItems.Add(Item("Хуулах", (s, e) => Box()?.Copy(), Keys.Control | Keys.C));
            edit.DropDownItems.Add(Item("Буулгах", (s, e) => Box()?.Paste(), Keys.Control | Keys.V));
            edit.DropDownItems.Add(Item("Бүгдийг сонгох", (s, e) => Box()?.SelectAll(), Keys.Control | Keys.A));

            var view = Item("Үзэх");
            view.DropDownItems.Add(Item("Фонт...", ChooseFont));

            var web = Item("Вэб Апп");
            web.DropDownItems.Add(Item("Google нээх", (s, e) =>
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://www.google.com") { UseShellExecute = true })));

            var win = Item("Цонх");
            win.DropDownItems.Add(Item("Давхарлах", (s, e) => LayoutMdi(MdiLayout.Cascade)));
            win.DropDownItems.Add(Item("Хэвтээ", (s, e) => LayoutMdi(MdiLayout.TileHorizontal)));
            win.DropDownItems.Add(Item("Босоо", (s, e) => LayoutMdi(MdiLayout.TileVertical)));
            win.DropDownItems.Add(Item("Бүгдийг хаах", (s, e) => { foreach (var c in MdiChildren) c.Close(); }));

            var help = Item("Тусламж");
            help.DropDownItems.Add(Item("About", (s, e) => new AboutForm().ShowDialog(this)));

            var other = Item("Бусад");
            menu.Items.AddRange(new ToolStripItem[] { file, edit, view, web, win, help, other });
            win.Name = "winMenu";
            menu.MdiWindowListItem = win;
            Controls.Add(menu);
        }

        private void BuildToolbar()
        {
            tool = new ToolStrip();
            tool.Items.Add(Btn("Шинэ", (s, e) => NewDoc()));
            tool.Items.Add(Btn("Нээх", OpenDoc));
            tool.Items.Add(Btn("Хадгалах", SaveDoc));
            tool.Items.Add(new ToolStripSeparator());
            tool.Items.Add(Btn("Таслах", (s, e) => Box()?.Cut()));
            tool.Items.Add(Btn("Хуулах", (s, e) => Box()?.Copy()));
            tool.Items.Add(Btn("Буулгах", (s, e) => Box()?.Paste()));
            tool.Items.Add(new ToolStripSeparator());
            tool.Items.Add(Btn("Фонт", ChooseFont));
            Controls.Add(tool);
        }

        private ToolStripButton Btn(string text, EventHandler click)
        {
            var b = new ToolStripButton(text) { DisplayStyle = ToolStripItemDisplayStyle.Text };
            b.Click += click;
            return b;
        }

        private void BuildStatus()
        {
            status = new StatusStrip();
            lblReady = new ToolStripStatusLabel("Ready") { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
            lblRow = new ToolStripStatusLabel("Мөр: 1") { AutoSize = false, Width = 100 };
            lblCol = new ToolStripStatusLabel("Багана: 1") { AutoSize = false, Width = 100 };
            status.Items.AddRange(new ToolStripItem[] { lblReady, lblRow, lblCol });
            Controls.Add(status);
        }

        // ===== Баримт =====
        private RichTextBox Box() => (ActiveMdiChild as ChildDoc)?.Box;

        private void NewDoc()
        {
            counter++;
            var c = new ChildDoc("Тэмдэглэл" + counter) { MdiParent = this };
            c.WindowState = FormWindowState.Maximized;
            c.Show();
        }

        public void UpdatePos(int row, int col)
        {
            lblRow.Text = "Мөр: " + row;
            lblCol.Text = "Багана: " + col;
        }

        private void OpenDoc(object s, EventArgs e)
        {
            using var d = new OpenFileDialog { Filter = "Текст (*.txt)|*.txt|Бүгд (*.*)|*.*" };
            if (d.ShowDialog() != DialogResult.OK) return;
            var c = new ChildDoc(Path.GetFileName(d.FileName)) { MdiParent = this };
            c.Box.Text = File.ReadAllText(d.FileName);
            c.Show();
        }

        private void SaveDoc(object s, EventArgs e)
        {
            var b = Box();
            if (b == null) return;
            using var d = new SaveFileDialog { Filter = "Текст (*.txt)|*.txt" };
            if (d.ShowDialog() == DialogResult.OK) File.WriteAllText(d.FileName, b.Text);
        }

        private void ChooseFont(object s, EventArgs e)
        {
            var b = Box();
            if (b == null) return;
            using var d = new FontDialog { Font = b.Font };
            if (d.ShowDialog() == DialogResult.OK) b.Font = d.Font;
        }
    }

    // ===== Дэд цонх (мөрийн дугаартай) =====
    public class ChildDoc : Form
    {
        public RichTextBox Box;
        private TextBox nums;

        public ChildDoc(string title)
        {
            Text = title;
            nums = new TextBox
            {
                Dock = DockStyle.Left,
                Width = 40,
                ReadOnly = true,
                Multiline = true,
                BackColor = Color.FromArgb(235, 245, 235),
                BorderStyle = BorderStyle.None,
                TextAlign = HorizontalAlignment.Right,
                Font = new Font("Consolas", 11)
            };
            Box = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                Font = new Font("Consolas", 11),
                AcceptsTab = true,
                WordWrap = false
            };
            Controls.Add(Box);
            Controls.Add(nums);
            Box.TextChanged += (s, e) => UpdateNums();
            Box.SelectionChanged += (s, e) => UpdatePos();
            Box.VScroll += (s, e) => UpdateNums();
            Activated += (s, e) => UpdatePos();
            UpdateNums();
        }

        private void UpdateNums()
        {
            int lines = Math.Max(1, Box.Lines.Length);
            nums.Text = string.Join("\r\n", Enumerable.Range(1, lines));
        }

        private void UpdatePos()
        {
            int idx = Box.SelectionStart;
            int row = Box.GetLineFromCharIndex(idx);
            int col = idx - Box.GetFirstCharIndexFromLine(row);
            (MdiParent as Form1)?.UpdatePos(row + 1, col + 1);
        }
    }

    // ===== About цонх =====
    public class AboutForm : Form
    {
        public AboutForm()
        {
            Text = "About";
            ClientSize = new Size(480, 260);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            BackColor = Color.Teal;
            ForeColor = Color.White;

            Controls.Add(new Label { Text = "Тэмдэглэлийн дэвтэр", Font = new Font("Segoe UI", 18), Left = 40, Top = 30, AutoSize = true });
            Controls.Add(new Label { Text = "Version  1.0", Font = new Font("Segoe UI", 11), Left = 40, Top = 90, AutoSize = true });
            Controls.Add(new Label { Text = "Оюутан: Б.Мөнгөнцоож, M.IT24D004", Font = new Font("Segoe UI", 11), Left = 40, Top = 125, AutoSize = true });
            Controls.Add(new Label { Text = "All rights reserved", Font = new Font("Segoe UI", 11), Left = 40, Top = 160, AutoSize = true });

            var ok = new Button { Text = "OK", Left = 370, Top = 200, Width = 80, Height = 32, DialogResult = DialogResult.OK, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Controls.Add(ok);
            AcceptButton = ok;
        }
    }
}