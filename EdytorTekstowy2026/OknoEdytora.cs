using System;
using System.ComponentModel;
using System.IO;
//87 minut
namespace EdytorTekstowy2026
{
    public partial class OknoEdytora : Form
    {
        public String NazwaPliku = "plik.txt";
        byte[] Bajty;
        Boolean Odczytaj = false, Zapisz = false;
        public OknoEdytora()
        {
            InitializeComponent();
            this.OpenFileDialog1.FileOk += new CancelEventHandler(GdyNazwaPliku);
            OdczytajPlik();
        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void zapiszAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FileDialog fd1 = new FileDialog();
            this.OpenFileDialog1.ShowDialog();
            Zapisz = true;
            this.OpenFileDialog1.Title = "Zapis jako";
            //this.openFileDialog1.Container.Components[0];

        }
        private void OdczytajPlik()
        {
            FileInfo fi = new FileInfo(NazwaPliku);
            if(!fi.Exists)
            {
                MessageBox.Show("Brak pliku " + NazwaPliku);
            }
            fi = null;
            FileStream fs = new FileStream(NazwaPliku, FileMode.OpenOrCreate,FileAccess.ReadWrite);
            if (fs == null)
            {
                return;
            }
            using (fs)
            {
                fi = new FileInfo(NazwaPliku);
                if(fi==null)
                {
                    return;
                }
                if (fi.Length == 0)
                {
                    fi = null;
                    fs.Close();
                    return;
                }
                Bajty = new Byte[(UInt32)fi.Length];
                fs.Read(Bajty, 0, Bajty.Length);
                TextBox1.Text = System.Text.UTF8Encoding.UTF8.GetString(Bajty);
                fs.Close();
                fi = null;
            }
            fs = null;
        }
        private void otwórzToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            Odczytaj = true;
            this.OpenFileDialog1.ShowDialog();
        }

        private void zapiszToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Zapisz = true;
            this.OpenFileDialog2.ShowDialog();


        }
        private void ZapiszPlik()
        {
            FileStream fs = new FileStream(NazwaPliku, FileMode.CreateNew);
            using (fs)
            {
                Bajty = System.Text.UTF8Encoding.UTF8.GetBytes(TextBox1.Text);
                fs.Write(Bajty, 0, Bajty.Length);
                fs.Close();
            }
            fs = null;
        }
        private void noweToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.TextBox1.Clear();
        }
        private void GdyNazwaPliku(object sender, EventArgs ea)
        {

        }
        private void zakończToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Bajty = null;
            NazwaPliku = null;

            this.OpenFileDialog1.FileOk -= new CancelEventHandler(GdyNazwaPliku);
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Zrobione w VS 2026 (Wersja próbna)\r\nPiotr Marasz (piom28@wp.pl, (+48) 573 173 785)", "Info");
        }

        private void WhenOK(object sender, CancelEventArgs e)
        {
            NazwaPliku = this.OpenFileDialog2.FileName;
            if (Zapisz)
            {
                ZapiszPlik();
                Zapisz = false;
            }
        }


        private void WhenOpenOdczytOK(object sender, CancelEventArgs e)
        {
            NazwaPliku = this.OpenFileDialog1.FileName;
            //MessageBox.Show(this.openFileDialog1.InitialDirectory);
            //MessageBox.Show(NazwaPliku);

            if (Odczytaj)
            {
                OdczytajPlik();
                Odczytaj = false;
            }
        }
    }
}
