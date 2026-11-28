using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Text_Encryption
{
    public partial class TextEncryption : Form
    {
        public TextEncryption()
        {
            InitializeComponent();
          
 
        }

        EncryptionService service = new EncryptionService();
         

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
             
            if (radioButton2.Checked) { 
                label3.Text = "Decrypted Text";
                radioButton2.BackColor = Color.FromArgb(0, 173, 181);
                 radioButton1.BackColor = Color.FromArgb(34, 40, 49);
            }
            else
            {
                label3.Text = "Encrypted Text";
                radioButton1.BackColor = Color.FromArgb(0, 173, 181);
                radioButton2.BackColor =Color.FromArgb(34, 40, 49);
            }
        }

        private void btnExecute_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                txtOutput.Text = service.FnEncryption(txtInput.Text, numericKey.Text);
                if(txtInput.Text != "")
                {
                MessageBox.Show("Encryption Successfully","Info",MessageBoxButtons.OK,MessageBoxIcon.Information);

                }
                else
                {
                MessageBox.Show("Encryption Failed !","Info",MessageBoxButtons.OK,MessageBoxIcon.Error);

                }
            }
            else
            {
                if (txtInput.Text != "")
                {
                    MessageBox.Show("Decryption Successfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                else
                {
                    MessageBox.Show("Decryption Failed !", "Info", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                txtOutput.Text = service.FnDecryption(txtInput.Text, numericKey.Text);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtInput.Text = txtOutput.Text = "";
            numericKey.Value = 0;
            radioButton1.Checked = true;
            radioButton2.Checked = false;
            if(txtInput.Text == " ")
            {

            MessageBox.Show("Nothing to Clear", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {

            MessageBox.Show("Cleared Successfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void txtInput_TextChanged(object sender, EventArgs e)
        {
           (btnExecute.Enabled) =  txtInput.Text  == "" ?   false :   true;   
        }
    }
}
