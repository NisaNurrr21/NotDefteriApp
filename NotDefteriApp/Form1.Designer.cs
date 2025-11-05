namespace NotDefteriProjesi
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem dosyaMenuItem;
        private System.Windows.Forms.ToolStripMenuItem acMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kaydetMenuItem;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.ComboBox comboBoxYaziBoyutu;
        private System.Windows.Forms.Label labelKelimeSayisi;
        private System.Windows.Forms.Button btnTemaDegistir;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.dosyaMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.acMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kaydetMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.comboBoxYaziBoyutu = new System.Windows.Forms.ComboBox();
            this.labelKelimeSayisi = new System.Windows.Forms.Label();
            this.btnTemaDegistir = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dosyaMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(784, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // dosyaMenuItem
            // 
            this.dosyaMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.acMenuItem,
            this.kaydetMenuItem});
            this.dosyaMenuItem.Name = "dosyaMenuItem";
            this.dosyaMenuItem.Size = new System.Drawing.Size(51, 20);
            this.dosyaMenuItem.Text = "Dosya";
            // 
            // acMenuItem
            // 
            this.acMenuItem.Name = "acMenuItem";
            this.acMenuItem.Size = new System.Drawing.Size(109, 22);
            this.acMenuItem.Text = "Aç";
            this.acMenuItem.Click += new System.EventHandler(this.acMenuItem_Click);
            // 
            // kaydetMenuItem
            // 
            this.kaydetMenuItem.Name = "kaydetMenuItem";
            this.kaydetMenuItem.Size = new System.Drawing.Size(109, 22);
            this.kaydetMenuItem.Text = "Kaydet";
            this.kaydetMenuItem.Click += new System.EventHandler(this.kaydetMenuItem_Click);
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(12, 54);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(760, 370);
            this.richTextBox1.TabIndex = 1;
            this.richTextBox1.Text = "";
            this.richTextBox1.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged);
            // 
            // comboBoxYaziBoyutu
            // 
            this.comboBoxYaziBoyutu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxYaziBoyutu.FormattingEnabled = true;
            this.comboBoxYaziBoyutu.Items.AddRange(new object[] {
            "10",
            "12",
            "14",
            "16",
            "18",
            "20",
            "24",
            "28"});
            this.comboBoxYaziBoyutu.Location = new System.Drawing.Point(12, 27);
            this.comboBoxYaziBoyutu.Name = "comboBoxYaziBoyutu";
            this.comboBoxYaziBoyutu.Size = new System.Drawing.Size(80, 21);
            this.comboBoxYaziBoyutu.TabIndex = 2;
            this.comboBoxYaziBoyutu.SelectedIndexChanged += new System.EventHandler(this.comboBoxYaziBoyutu_SelectedIndexChanged);
            // 
            // labelKelimeSayisi
            // 
            this.labelKelimeSayisi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelKelimeSayisi.AutoSize = true;
            this.labelKelimeSayisi.Location = new System.Drawing.Point(12, 435);
            this.labelKelimeSayisi.Name = "labelKelimeSayisi";
            this.labelKelimeSayisi.Size = new System.Drawing.Size(81, 13);
            this.labelKelimeSayisi.TabIndex = 3;
            this.labelKelimeSayisi.Text = "Kelime Sayısı: 0";
            // 
            // btnTemaDegistir
            // 
            this.btnTemaDegistir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTemaDegistir.Location = new System.Drawing.Point(672, 27);
            this.btnTemaDegistir.Name = "btnTemaDegistir";
            this.btnTemaDegistir.Size = new System.Drawing.Size(100, 23);
            this.btnTemaDegistir.TabIndex = 4;
            this.btnTemaDegistir.Text = "Koyu Tema";
            this.btnTemaDegistir.UseVisualStyleBackColor = true;
            this.btnTemaDegistir.Click += new System.EventHandler(this.btnTemaDegistir_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.btnTemaDegistir);
            this.Controls.Add(this.labelKelimeSayisi);
            this.Controls.Add(this.comboBoxYaziBoyutu);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Not Defteri Uygulaması";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
