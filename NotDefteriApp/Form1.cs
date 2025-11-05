using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace NotDefteriProjesi
{
    public partial class Form1 : Form
    {
        private bool koyuTema = false;

        public Form1()
        {
            InitializeComponent();
            comboBoxYaziBoyutu.SelectedIndex = 1; // varsayılan 12
        }

        private void acMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Metin Dosyaları|*.txt|Tüm Dosyalar|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.Text = File.ReadAllText(ofd.FileName);
            }
        }

        private void kaydetMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Metin Dosyaları|*.txt";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(sfd.FileName, richTextBox1.Text);
                MessageBox.Show("Dosya başarıyla kaydedildi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void comboBoxYaziBoyutu_SelectedIndexChanged(object sender, EventArgs e)
        {
            float boyut = float.Parse(comboBoxYaziBoyutu.SelectedItem.ToString());
            richTextBox1.Font = new Font("Segoe UI", boyut);
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            string[] kelimeler = richTextBox1.Text
                .Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            labelKelimeSayisi.Text = "Kelime Sayısı: " + kelimeler.Length.ToString();
        }

        private void btnTemaDegistir_Click(object sender, EventArgs e)
        {
            koyuTema = !koyuTema;

            if (koyuTema)
            {
                this.BackColor = Color.FromArgb(45, 45, 48);
                richTextBox1.BackColor = Color.FromArgb(30, 30, 30);
                richTextBox1.ForeColor = Color.White;
                btnTemaDegistir.Text = "Açık Tema";
            }
            else
            {
                this.BackColor = SystemColors.Control;
                richTextBox1.BackColor = Color.White;
                richTextBox1.ForeColor = Color.Black;
                btnTemaDegistir.Text = "Koyu Tema";
            }
        }
    }
}
