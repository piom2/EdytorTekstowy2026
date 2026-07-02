namespace EdytorTekstowy2026
{
    partial class OknoEdytora
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OknoEdytora));
            TextBox1 = new TextBox();
            OpenFileDialog1 = new OpenFileDialog();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            noweToolStripMenuItem = new ToolStripMenuItem();
            otwórzToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator = new ToolStripSeparator();
            zapiszToolStripMenuItem = new ToolStripMenuItem();
            zapiszAsToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            printToolStripMenuItem = new ToolStripMenuItem();
            podglądwydrukuToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            zakończToolStripMenuItem = new ToolStripMenuItem();
            edytujToolStripMenuItem = new ToolStripMenuItem();
            cofnijToolStripMenuItem = new ToolStripMenuItem();
            redoToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator3 = new ToolStripSeparator();
            wytnijToolStripMenuItem = new ToolStripMenuItem();
            copyToolStripMenuItem = new ToolStripMenuItem();
            pasteToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator4 = new ToolStripSeparator();
            wybierzwszystkoToolStripMenuItem = new ToolStripMenuItem();
            narzędziaToolStripMenuItem = new ToolStripMenuItem();
            customizeToolStripMenuItem = new ToolStripMenuItem();
            optionsToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            zawartośćToolStripMenuItem = new ToolStripMenuItem();
            indexToolStripMenuItem = new ToolStripMenuItem();
            wyszukajToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator5 = new ToolStripSeparator();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            OpenFileDialog2 = new OpenFileDialog();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // TextBox1
            // 
            TextBox1.Location = new Point(-2, 27);
            TextBox1.Multiline = true;
            TextBox1.Name = "TextBox1";
            TextBox1.ScrollBars = ScrollBars.Both;
            TextBox1.Size = new Size(773, 332);
            TextBox1.TabIndex = 0;
            // 
            // OpenFileDialog1
            // 
            OpenFileDialog1.FileName = "OpenFileDialog1";
            OpenFileDialog1.Title = "Odczyt";
            OpenFileDialog1.FileOk += WhenOpenOdczytOK;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, edytujToolStripMenuItem, narzędziaToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(802, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { noweToolStripMenuItem, otwórzToolStripMenuItem, toolStripSeparator, zapiszToolStripMenuItem, zapiszAsToolStripMenuItem, toolStripSeparator1, printToolStripMenuItem, podglądwydrukuToolStripMenuItem, toolStripSeparator2, zakończToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "&File";
            // 
            // noweToolStripMenuItem
            // 
            noweToolStripMenuItem.Image = (Image)resources.GetObject("noweToolStripMenuItem.Image");
            noweToolStripMenuItem.ImageTransparentColor = Color.Magenta;
            noweToolStripMenuItem.Name = "noweToolStripMenuItem";
            noweToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            noweToolStripMenuItem.Size = new Size(167, 22);
            noweToolStripMenuItem.Text = "&Nowe";
            noweToolStripMenuItem.Click += noweToolStripMenuItem_Click;
            // 
            // otwórzToolStripMenuItem
            // 
            otwórzToolStripMenuItem.Image = (Image)resources.GetObject("otwórzToolStripMenuItem.Image");
            otwórzToolStripMenuItem.ImageTransparentColor = Color.Magenta;
            otwórzToolStripMenuItem.Name = "otwórzToolStripMenuItem";
            otwórzToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            otwórzToolStripMenuItem.Size = new Size(167, 22);
            otwórzToolStripMenuItem.Text = "&Otwórz";
            otwórzToolStripMenuItem.Click += otwórzToolStripMenuItem_Click;
            // 
            // toolStripSeparator
            // 
            toolStripSeparator.Name = "toolStripSeparator";
            toolStripSeparator.Size = new Size(164, 6);
            // 
            // zapiszToolStripMenuItem
            // 
            zapiszToolStripMenuItem.Image = (Image)resources.GetObject("zapiszToolStripMenuItem.Image");
            zapiszToolStripMenuItem.ImageTransparentColor = Color.Magenta;
            zapiszToolStripMenuItem.Name = "zapiszToolStripMenuItem";
            zapiszToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            zapiszToolStripMenuItem.Size = new Size(167, 22);
            zapiszToolStripMenuItem.Text = "&Zapisz";
            zapiszToolStripMenuItem.Click += zapiszToolStripMenuItem_Click;
            // 
            // zapiszAsToolStripMenuItem
            // 
            zapiszAsToolStripMenuItem.Name = "zapiszAsToolStripMenuItem";
            zapiszAsToolStripMenuItem.Size = new Size(167, 22);
            zapiszAsToolStripMenuItem.Text = "Zapisz &As";
            zapiszAsToolStripMenuItem.Click += zapiszAsToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(164, 6);
            // 
            // printToolStripMenuItem
            // 
            printToolStripMenuItem.Enabled = false;
            printToolStripMenuItem.Image = (Image)resources.GetObject("printToolStripMenuItem.Image");
            printToolStripMenuItem.ImageTransparentColor = Color.Magenta;
            printToolStripMenuItem.Name = "printToolStripMenuItem";
            printToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.P;
            printToolStripMenuItem.Size = new Size(167, 22);
            printToolStripMenuItem.Text = "&Print";
            // 
            // podglądwydrukuToolStripMenuItem
            // 
            podglądwydrukuToolStripMenuItem.Enabled = false;
            podglądwydrukuToolStripMenuItem.Image = (Image)resources.GetObject("podglądwydrukuToolStripMenuItem.Image");
            podglądwydrukuToolStripMenuItem.ImageTransparentColor = Color.Magenta;
            podglądwydrukuToolStripMenuItem.Name = "podglądwydrukuToolStripMenuItem";
            podglądwydrukuToolStripMenuItem.Size = new Size(167, 22);
            podglądwydrukuToolStripMenuItem.Text = "&Podgląd wydruku";
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(164, 6);
            // 
            // zakończToolStripMenuItem
            // 
            zakończToolStripMenuItem.Name = "zakończToolStripMenuItem";
            zakończToolStripMenuItem.Size = new Size(167, 22);
            zakończToolStripMenuItem.Text = "&Zakończ";
            zakończToolStripMenuItem.Click += zakończToolStripMenuItem_Click;
            // 
            // edytujToolStripMenuItem
            // 
            edytujToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { cofnijToolStripMenuItem, redoToolStripMenuItem, toolStripSeparator3, wytnijToolStripMenuItem, copyToolStripMenuItem, pasteToolStripMenuItem, toolStripSeparator4, wybierzwszystkoToolStripMenuItem });
            edytujToolStripMenuItem.Enabled = false;
            edytujToolStripMenuItem.Name = "edytujToolStripMenuItem";
            edytujToolStripMenuItem.Size = new Size(52, 20);
            edytujToolStripMenuItem.Text = "&Edytuj";
            // 
            // cofnijToolStripMenuItem
            // 
            cofnijToolStripMenuItem.Name = "cofnijToolStripMenuItem";
            cofnijToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Z;
            cofnijToolStripMenuItem.Size = new Size(166, 22);
            cofnijToolStripMenuItem.Text = "&Cofnij";
            // 
            // redoToolStripMenuItem
            // 
            redoToolStripMenuItem.Name = "redoToolStripMenuItem";
            redoToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Y;
            redoToolStripMenuItem.Size = new Size(166, 22);
            redoToolStripMenuItem.Text = "&Redo";
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(163, 6);
            // 
            // wytnijToolStripMenuItem
            // 
            wytnijToolStripMenuItem.Image = (Image)resources.GetObject("wytnijToolStripMenuItem.Image");
            wytnijToolStripMenuItem.ImageTransparentColor = Color.Magenta;
            wytnijToolStripMenuItem.Name = "wytnijToolStripMenuItem";
            wytnijToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.X;
            wytnijToolStripMenuItem.Size = new Size(166, 22);
            wytnijToolStripMenuItem.Text = "Wyt&nij";
            // 
            // copyToolStripMenuItem
            // 
            copyToolStripMenuItem.Image = (Image)resources.GetObject("copyToolStripMenuItem.Image");
            copyToolStripMenuItem.ImageTransparentColor = Color.Magenta;
            copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            copyToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.C;
            copyToolStripMenuItem.Size = new Size(166, 22);
            copyToolStripMenuItem.Text = "&Copy";
            // 
            // pasteToolStripMenuItem
            // 
            pasteToolStripMenuItem.Image = (Image)resources.GetObject("pasteToolStripMenuItem.Image");
            pasteToolStripMenuItem.ImageTransparentColor = Color.Magenta;
            pasteToolStripMenuItem.Name = "pasteToolStripMenuItem";
            pasteToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.V;
            pasteToolStripMenuItem.Size = new Size(166, 22);
            pasteToolStripMenuItem.Text = "&Paste";
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(163, 6);
            // 
            // wybierzwszystkoToolStripMenuItem
            // 
            wybierzwszystkoToolStripMenuItem.Name = "wybierzwszystkoToolStripMenuItem";
            wybierzwszystkoToolStripMenuItem.Size = new Size(166, 22);
            wybierzwszystkoToolStripMenuItem.Text = "Wybier&z wszystko";
            // 
            // narzędziaToolStripMenuItem
            // 
            narzędziaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { customizeToolStripMenuItem, optionsToolStripMenuItem });
            narzędziaToolStripMenuItem.Enabled = false;
            narzędziaToolStripMenuItem.Name = "narzędziaToolStripMenuItem";
            narzędziaToolStripMenuItem.Size = new Size(70, 20);
            narzędziaToolStripMenuItem.Text = "&Narzędzia";
            // 
            // customizeToolStripMenuItem
            // 
            customizeToolStripMenuItem.Name = "customizeToolStripMenuItem";
            customizeToolStripMenuItem.Size = new Size(130, 22);
            customizeToolStripMenuItem.Text = "&Customize";
            // 
            // optionsToolStripMenuItem
            // 
            optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
            optionsToolStripMenuItem.Size = new Size(130, 22);
            optionsToolStripMenuItem.Text = "&Options";
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { zawartośćToolStripMenuItem, indexToolStripMenuItem, wyszukajToolStripMenuItem, toolStripSeparator5, aboutToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(44, 20);
            helpToolStripMenuItem.Text = "&Help";
            // 
            // zawartośćToolStripMenuItem
            // 
            zawartośćToolStripMenuItem.Enabled = false;
            zawartośćToolStripMenuItem.Name = "zawartośćToolStripMenuItem";
            zawartośćToolStripMenuItem.Size = new Size(128, 22);
            zawartośćToolStripMenuItem.Text = "&Zawartość";
            // 
            // indexToolStripMenuItem
            // 
            indexToolStripMenuItem.Enabled = false;
            indexToolStripMenuItem.Name = "indexToolStripMenuItem";
            indexToolStripMenuItem.Size = new Size(128, 22);
            indexToolStripMenuItem.Text = "&Index";
            // 
            // wyszukajToolStripMenuItem
            // 
            wyszukajToolStripMenuItem.Enabled = false;
            wyszukajToolStripMenuItem.Name = "wyszukajToolStripMenuItem";
            wyszukajToolStripMenuItem.Size = new Size(128, 22);
            wyszukajToolStripMenuItem.Text = "&Wyszukaj";
            // 
            // toolStripSeparator5
            // 
            toolStripSeparator5.Name = "toolStripSeparator5";
            toolStripSeparator5.Size = new Size(125, 6);
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(128, 22);
            aboutToolStripMenuItem.Text = "&About...";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // OpenFileDialog2
            // 
            OpenFileDialog2.FileName = "openFileDialog2";
            OpenFileDialog2.Title = "Zapisz";
            OpenFileDialog2.FileOk += WhenOK;
            // 
            // OknoEdytora
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(802, 358);
            Controls.Add(TextBox1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "OknoEdytora";
            Text = "Okno edytora";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox TextBox1;
        private OpenFileDialog OpenFileDialog1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem noweToolStripMenuItem;
        private ToolStripMenuItem otwórzToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator;
        private ToolStripMenuItem zapiszToolStripMenuItem;
        private ToolStripMenuItem zapiszAsToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem printToolStripMenuItem;
        private ToolStripMenuItem podglądwydrukuToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem zakończToolStripMenuItem;
        private ToolStripMenuItem edytujToolStripMenuItem;
        private ToolStripMenuItem cofnijToolStripMenuItem;
        private ToolStripMenuItem redoToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripMenuItem wytnijToolStripMenuItem;
        private ToolStripMenuItem copyToolStripMenuItem;
        private ToolStripMenuItem pasteToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator4;
        private ToolStripMenuItem wybierzwszystkoToolStripMenuItem;
        private ToolStripMenuItem narzędziaToolStripMenuItem;
        private ToolStripMenuItem customizeToolStripMenuItem;
        private ToolStripMenuItem optionsToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem zawartośćToolStripMenuItem;
        private ToolStripMenuItem indexToolStripMenuItem;
        private ToolStripMenuItem wyszukajToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator5;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private OpenFileDialog OpenFileDialog2;
    }
}
