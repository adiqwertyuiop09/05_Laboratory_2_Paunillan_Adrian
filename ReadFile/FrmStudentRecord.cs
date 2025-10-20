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
    public partial class FrmStudentRecord : Form
    {

        FrmRegistration reg;
        public FrmStudentRecord()
        {
            InitializeComponent();
            btnRegister.BackColor = ColorTranslator.FromHtml("#F08080");
            btnFind.BackColor = ColorTranslator.FromHtml("#F08080");
            btnUpload.BackColor = ColorTranslator.FromHtml("#F08080");


        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            reg = new FrmRegistration();
            reg.Show();
            this.Hide();
        }

        private void FrmStudentRecord_Load(object sender, EventArgs e)
        {
            this.BackColor = ColorTranslator.FromHtml("#fbceb1");
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Successfully Uploaded!");
            listViewRecord.Clear();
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
                    listViewRecord.Items.Add(_getText);
                }
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            DisplayToList(openFileDialog1.FileName);
        }
    }
}
