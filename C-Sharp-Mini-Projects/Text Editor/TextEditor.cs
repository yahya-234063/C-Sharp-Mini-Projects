using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using TheArtOfDevHtmlRenderer.Adapters;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static Text_Encryption.Text_Editor.TextEditor;

namespace Text_Encryption.Text_Editor
{
    public partial class TextEditor : Form
    {


        public static FontFamily[] FontFamilies = FontFamily.Families;
        public static int[] FontSize = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };

        public static int ValueOfHangingIndent = 20;
        public static int ValueOfBulletIndent = 10;

        private string ExtentionOfCurrentFile = "";
        private string PathOfCurrentFile = "";
        private bool isSave = false;

        public TextEditor()
        {
            InitializeComponent();
            Initialize();
        }


        public void Initialize()
        { 
            

            cbFontSizes.Items.Clear();

            foreach (FontFamily family in FontFamilies)
                cbFontFamily.Items.Add(family.Name);
            foreach (int size in FontSize)
                cbFontSizes.Items.Add(size.ToString());

            cbFontFamily.SelectedIndex = 45;
            cbFontSizes.SelectedIndex = 3;
            cbFontSizes.Text = "11";

            rbLeftToRight.Checked = true;
            rbLeftToRight.Checked = true;
             
            OffsetNormal.Checked = true;


            ItalicFont.Checked = false;
            Strikeout.Checked = false;
            BoldFont.Checked = false;
            UnderlineFont.Checked = false;

            lblBackColor.BackColor = Color.White;
            lblForeColor.BackColor = Color.Black;

            nudIndent.Value = 0;


        }




        public void UpdateProperties()
        {

            if (cbFontSizes.Text == "") return;

            FontFamily fontFamily = FontFamilies[cbFontFamily.SelectedIndex];
            int size = Convert.ToInt32(cbFontSizes.Text);

            FontStyle style = 0;
            if (BoldFont.Checked) style |= FontStyle.Bold;
            if (UnderlineFont.Checked) style |= FontStyle.Underline;
            if (ItalicFont.Checked) style |= FontStyle.Italic;
            if (Strikeout.Checked) style |= FontStyle.Strikeout;

            Font f = new Font(fontFamily, size, style);
            rtbText.SelectionFont = f;

            int offest = 0;
            if (OffestDown.Checked) offest -= 10;
            if (UpOffest.Checked) offest += 10;
            rtbText.SelectionCharOffset = offest;


            rtbText.SelectionAlignment = HorizontalAlignment.Left;

            if (rbRightToLeft.Checked) rtbText.RightToLeft = RightToLeft.Yes;
            else rtbText.RightToLeft = RightToLeft.No;



            

           
 
        }






        public void FileSaveDialog()
        {
            saveFileDialog1.InitialDirectory = @"C:\";
            saveFileDialog1.Title = "save as";
            saveFileDialog1.DefaultExt = "txt";
            saveFileDialog1.Filter = "txt files (*.txt)|*.txt | All files(*.*)|*.*";
            saveFileDialog1.FilterIndex = 2;

            if(saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show(saveFileDialog1.FileName);
            }
        }
        public void OpenFileDialog()
        {
            openFileDialog1.InitialDirectory = @"C:\";
            openFileDialog1.Title = "save as";
            openFileDialog1.DefaultExt = "txt";
            openFileDialog1.Filter = "txt files (*.txt)|*.txt | All files(*.*)|*.*";
            openFileDialog1.FilterIndex = 2;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show(openFileDialog1.FileName);
            }
        }

        private void FontFamily_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateProperties();
        }
        private void cbFontSizes_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateProperties();

        }

        private void UnderlineFont_CheckedChanged(object sender, EventArgs e)
        {
            UpdateProperties();
        }

        private void BoldFont_CheckedChanged(object sender, EventArgs e)
        {
            UpdateProperties();

        }

        private void Strikeout_CheckedChanged(object sender, EventArgs e)
        {
            UpdateProperties();

        }

        private void UpOffest_CheckedChanged(object sender, EventArgs e)
        {
            UpdateProperties();

        }

        private void OffestDown_CheckedChanged(object sender, EventArgs e)
        {

            UpdateProperties();
        }

        private void RightAligments(object sender, EventArgs e)
        {
            rtbText.SelectionAlignment = HorizontalAlignment.Right;
        }

        private void CenterAligmentes(object sender, EventArgs e)
        {

            rtbText.SelectionAlignment = HorizontalAlignment.Center;
        }

        private void LeftAligmentes(object sender, EventArgs e)
        {
            rtbText.SelectionAlignment = HorizontalAlignment.Left;

        }

        private void rbLeftToRight_CheckedChanged(object sender, EventArgs e)
        {
            UpdateProperties();
            rtbText.Focus();

        }

        private void rbRightToLeft_CheckedChanged(object sender, EventArgs e)
        {
            UpdateProperties();
            rtbText.Focus();
        }

        private void ChangeBullet(object sender, EventArgs e)
        {
            //UpdateProperties();

            rtbText.SelectionBullet = true;
            rtbText.Focus();
        }
    }
}
