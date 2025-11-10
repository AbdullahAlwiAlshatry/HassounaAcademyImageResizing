using System;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace HassounaAcademyImageResizing
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        OpenFileDialog ofd = new OpenFileDialog();

        private void button2_Click(object sender, EventArgs e)
        {



            if (!Directory.Exists("img"))
            {
                Directory.CreateDirectory("img");
            }

            ofd.Filter = "Image Files|*.jpg;*.png;*.gif;*.bmp";
            ofd.Multiselect = true;
            if (ofd.ShowDialog() == DialogResult.OK)
            {

                //MessageBox.Show("تم حفظ الصور... تابع العملية");

                if ((int)numericUpDown1.Value != 0 && (int)numericUpDown2.Value != 0)
                {
                    foreach (var item in ofd.FileNames)
                    {
                        Bitmap bmp = new Bitmap(Image.FromFile(item.ToString()), new Size(Convert.ToInt32(numericUpDown1.Value), Convert.ToInt32(numericUpDown2.Value)));
                        bmp.Save(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), Path.GetRandomFileName() + Path.GetFileName(item)));
                    }
                }
                else { MessageBox.Show("حدد حجم الصورة"); }
            }
        }




        private void button1_Click(object sender, EventArgs e)
        {

  

        }


    }
}