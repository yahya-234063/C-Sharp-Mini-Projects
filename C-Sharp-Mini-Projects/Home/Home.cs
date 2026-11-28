using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Text_Encryption.Rock_Paper_Game;
using Text_Encryption.Text_Editor;
using Text_Encryption.XO_Game;

namespace Text_Encryption
{


    public partial class Home : Form
    {

        private Form currentForm;
        public Home()

        {
            InitializeComponent();
            CreateMainLayout();
        

        }

        // Parent 
        private void CreateMainLayout()
        {

            AddSidebarContent();
            ShowDefaultContent();
        }
        private void AddSidebarContent()
        {


            guna2Button3.Click += (s, e) => ShowProject(new TextEncryption());
            btnPro.Click += (s, e) => ShowProject(new Form3());
            btnRockGame.Click += (s, e) => ShowProject(new RockPaperScissorGame());
            MathProgects.Click += (s, e) => ShowProject(new MathProjects());
            XOGame.Click += (s, e) => ShowProject(new GameXO());
            btnTextEditorForm.Click += (s, e) => ShowProject(new TextEditor());
             
            btnhom.Click += (s, e) => ShowDefaultContent();

            FnBtnSlider(btnhom);
            FnBtnSlider(guna2Button3);
            FnBtnSlider(btnPro);




        }
        public void FnBtnSlider(Guna2Button Btn)
        {
            Btn.MouseHover += (s, e) =>

            {

                //Btn.BackColor = Color.FromArgb(52, 73, 94);
                //Btn.ShadowDecoration.Enabled = true;
               //Btn.ShadowDecoration.Color = Color.FromArgb(100, 52, 152, 219);
            };

        }
        private void ShowProject(Form projectForm)
        {

            if (currentForm != null)
            {
                currentForm.Close();
                currentForm.Dispose();
            }


            currentForm = projectForm;
            currentForm.TopLevel = false;
            currentForm.FormBorderStyle = FormBorderStyle.None;
            currentForm.Dock = DockStyle.Fill;

            contentPanel.Controls.Clear();
            contentPanel.Controls.Add(currentForm);
            currentForm.Show();
        }
        private void ShowDefaultContent()
        {
            if (currentForm != null)
            {
                currentForm.Close();
                currentForm.Dispose();
                currentForm = null;
            }
            contentPanel.Controls.Clear();
            contentPanel.Controls.Add(guna2HtmlLabel2);
            contentPanel.Controls.Add(guna2HtmlLabel7);
            contentPanel.Controls.Add(guna2CircleButton4); 
            contentPanel.Controls.Add(guna2HtmlLabel3);
            contentPanel.Controls.Add(guna2Separator1);
            contentPanel.Controls.Add(guna2GroupBox1);
            contentPanel.Controls.Add(Box1);
            contentPanel.Controls.Add(Box2);
            contentPanel.Controls.Add(Box3);
        }

 

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("file:///D:/Programming/Front-End/Front-End%20-%20Projects/HTML%20CSS%20%20JavaScript/Java%20Script/Full%20Project/Large%20Projects/X%20O/index.html");

        }

        private void contentPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
 
} 
