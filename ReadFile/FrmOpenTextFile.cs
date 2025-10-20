using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ReadFile
{
    public partial class FrmOpenTextFile : Form
    {
        FrmStudentRecord studRecord;
        public FrmOpenTextFile()
        {
            InitializeComponent();
            btnOpen.BackColor = ColorTranslator.FromHtml("#F08080");
            button1.BackColor = ColorTranslator.FromHtml("#F08080");
        }
        
        public void DisplayToList(String path)
        {
            openFileDialog1.InitialDirectory = @"C:\";
            openFileDialog1.Title = "Browse Text Files";
            openFileDialog1.DefaultExt = "txt";
            openFileDialog1.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog1.ShowDialog();
            path = openFileDialog1.FileName;
            using (StreamReader streamReader = File.OpenText(path))
            {
                string _getText = "";
                while ((_getText = streamReader.ReadLine()) != null)
                {
                    Console.WriteLine(_getText);
                    lvShowText.Items.Add(_getText);
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            studRecord = new FrmStudentRecord();
            studRecord.Show();
            this.Hide();
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            DisplayToList(openFileDialog1.FileName);
        }
    }
}
