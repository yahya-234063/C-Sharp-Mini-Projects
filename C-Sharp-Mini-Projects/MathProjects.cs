using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Resources;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Text_Encryption.Properties;

namespace Text_Encryption
{

    public partial class MathProjects : Form
    {


        public class ClsCalculator
        {
            public decimal _CurrentNumber;
            public decimal TotalNumber;
            public decimal _FirstNumber;
            public decimal _SecondNumber;
            public string _Operation = "";
            public bool _ISNewNumber = false;

            // Get Numbers
            public string ButtonClick(object sender, EventArgs e)
            {
                Guna2Button button = (Guna2Button)sender;

                if (_Operation == "")
                {
                    if (_ISNewNumber)
                    {
                        _CurrentNumber = decimal.Parse(button.Text);
                        _ISNewNumber = false;
                    }
                    else
                    {
                        _CurrentNumber = _CurrentNumber * 10 + decimal.Parse(button.Text);
                    }
                    _FirstNumber = _CurrentNumber;
                }
                else
                {
                    if (_ISNewNumber)
                    {
                        _CurrentNumber = decimal.Parse(button.Text);
                        _ISNewNumber = false;
                    }
                    else
                    {
                        _CurrentNumber = _CurrentNumber * 10 + decimal.Parse(button.Text);
                    }
                    _SecondNumber = _CurrentNumber;
                }

                return _CurrentNumber.ToString();
            }

            // get Operation
            public string OperationClick(object sender, EventArgs e)
            {

                Guna2Button button = (Guna2Button)sender;
                _Operation = button.Text;
                _ISNewNumber = true;

                return _Operation;
            }

            // Calculate the Final Result
            public void FinalResult()
            {


                if (_Operation == "+")
                {
                    TotalNumber = _FirstNumber + _SecondNumber;
                }
                else if (_Operation == "-")
                {
                    TotalNumber = _FirstNumber - _SecondNumber;
                }
                else if (_Operation == "*")
                {
                    TotalNumber = _FirstNumber * _SecondNumber;
                }
                else if (_Operation == "/")
                {
                    TotalNumber = _FirstNumber / _SecondNumber;
                }



            }
        }

        public MathProjects()
        {
            InitializeComponent();
            GetNumbers();
            GetOperation();
          
        }

        ClsCalculator Calc = new ClsCalculator();

        // SetUp Number & Operation
        public void GetNumbers()
        {
            Guna2Button[] Buttons = { num1, num2, num3, num4, num5, num6, num7, num8, num9,Box31,Box32 };
            foreach (var button in Buttons)
            {
                button.Click += (s, e) =>
                    txtInput.Text = Calc.ButtonClick(s, e);
                    txtInput.Text = Calc._CurrentNumber.ToString();

            }
        }
        public void GetOperation()
        {
            Guna2Button[] OperationButton = { Box10, Box19, Box20, Box21 };

            foreach (var button in OperationButton)
            {
                button.Click += (s, e) =>
                     txtInput.Text = Calc.OperationClick(s, e);
                      txtInput.Text = Calc._Operation;
            }

        }

        // Equal Button Final Result 
        private void Box33_Click(object sender, EventArgs e)
        {
            Calc.FinalResult();
            txtInput.Text = Calc.TotalNumber.ToString();


            Calc._FirstNumber = Calc.TotalNumber;
            Calc._CurrentNumber = 0;
            Calc._SecondNumber = 0;
            Calc._Operation = "";
            Calc._ISNewNumber = true;
        }

        //Dark Mode 
        public void DarkMode()
        {
            guna2Panel3.BackColor = Color.FromArgb(56, 59, 67);
            guna2Panel2.BackColor = Color.FromArgb(56, 59, 67);

            num1.FillColor = num2.FillColor = num3.FillColor = num4.FillColor =
              Box30.FillColor = Box31.FillColor = Box32.FillColor = num5.FillColor = num6.FillColor = num7.FillColor = num8.FillColor = num9.FillColor
              = Color.Black;

            Box7.FillColor = Box8.FillColor = Box9.FillColor =
             Box33.FillColor = Box10.FillColor = Box19.FillColor = Box20.FillColor = Box21.FillColor = Color.FromArgb(22, 22, 22);



            num1.ForeColor = num2.ForeColor = num3.ForeColor = num4.ForeColor =
             Box30.ForeColor = Box31.ForeColor = Box32.ForeColor = num5.ForeColor = num6.ForeColor = num7.ForeColor = num8.ForeColor = num9.ForeColor
             = Color.White;


            Box7.ForeColor = Box8.ForeColor = Box9.ForeColor =
           Box10.ForeColor = Box19.ForeColor = Box20.ForeColor = Box33.ForeColor = Box21.ForeColor = Color.White;

            lblLin1.FillColor = LbLine3.FillColor = lblLin2.FillColor = Color.White;
            btnhis.BackColor = btnmem.BackColor = lblmessage.ForeColor = lblScientifict.ForeColor = lblcalc.ForeColor = Color.White;
            txtInput.FillColor = Color.FromArgb(31, 31, 31);

            btnhis.BackColor = btnmem.BackColor = Color.Transparent;
            btnhis.ForeColor = btnmem.ForeColor = Color.White;
            txtInput.BorderColor = txtInput.FillColor = Color.FromArgb(56, 59, 67);
            txtInput.BackColor = Color.FromArgb(56, 59, 67); ;
            txtInput.ForeColor = Color.White;
            txtInput.PlaceholderForeColor = Color.White;
        }
        public void LightMode()
        {
            guna2Panel3.BackColor = Color.FromArgb(242, 243, 240);
            guna2Panel2.BackColor = Color.FromArgb(242, 243, 240);

            num1.FillColor = num2.FillColor = num3.FillColor = num4.FillColor =
              Box30.FillColor = Box31.FillColor = Box32.FillColor = num5.FillColor = num6.FillColor = num7.FillColor = num8.FillColor = num9.FillColor
              = Color.White;

            Box7.FillColor = Box8.FillColor = Box9.FillColor =
             Box33.FillColor = Box10.FillColor = Box19.FillColor = Box20.FillColor = Box21.FillColor = Color.FromArgb(224, 224, 224);



            num1.ForeColor = num2.ForeColor = num3.ForeColor = num4.ForeColor =
             Box30.ForeColor = Box31.ForeColor = Box32.ForeColor = num5.ForeColor = num6.ForeColor = num7.ForeColor = num8.ForeColor = num9.ForeColor
             = Color.Black;


            Box7.ForeColor = Box8.ForeColor = Box9.ForeColor =
           Box10.ForeColor = Box19.ForeColor = Box20.ForeColor = Box33.ForeColor = Box21.ForeColor = Color.Black;

            lblLin1.FillColor = LbLine3.FillColor = lblLin2.FillColor = Color.White;
            lblmessage.ForeColor = lblScientifict.ForeColor = lblcalc.ForeColor = Color.White;
            txtInput.FillColor = Color.Black;

            lblcalc.ForeColor = lblScientifict.ForeColor = lblLin2.FillColor = lblLin1.FillColor = LbLine3.FillColor = lblmessage.ForeColor = Color.Black;
            txtInput.BorderColor = txtInput.FillColor = Color.FromArgb(242, 243, 240);
            btnhis.BackColor = btnmem.BackColor = Color.FromArgb(242, 243, 240);
            btnhis.ForeColor = btnmem.ForeColor = Color.Black;

            txtInput.BackColor = Color.FromArgb(242, 243, 240); ;
            txtInput.ForeColor = Color.Black;
            txtInput.PlaceholderForeColor = Color.Black;
        }
         

        private void YourSym_Click(object sender, EventArgs e)
        {
            if(DarkLightMode.Text == "☀️")
            {
                DarkLightMode.ForeColor = Color.Teal;
                DarkLightMode.Text = "🌙";
                DarkMode();
            }
            else
            {
                DarkLightMode.ForeColor = Color.FromArgb(192, 64, 0);
                DarkLightMode.Text = "☀️";
                LightMode();
            }
        }
    }
}
