using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Text_Encryption.Properties;

namespace Text_Encryption.XO_Game
{
    public partial class GameXO : Form
    {
        enPlayer PlayerTurn = enPlayer.Person_One;
        stGame GameStatus;


        enum enPlayer { Person_One = 0, Person_Two = 1, Computer = 2 };
        public enum enWinner { Person_One = 0, Person_Two = 1, Computer = 2, Draw = 3 , inProgress = 4};
        public short CounterRound = 2 ;

        public struct stGame
        {

            public bool PlayWithComputer;
            public bool GameOver;
            public int Round;
            public enWinner winner;
        }

        public GameXO()
        {
            InitializeComponent();
            Box1.Enabled = Box2.Enabled = Box3.Enabled = Box4.Enabled = Box5.Enabled = Box6.Enabled = Box7.Enabled = Box8.Enabled = Box9.Enabled = false;
            GameStatus = new stGame { PlayWithComputer = false, GameOver = false, Round = 0 };
            btnResetGame.Enabled = false;
            
        }

        // Click
        public void ChangeImage(Guna2CirclePictureBox Button)
        {
            if (GameStatus.PlayWithComputer == false)
            { // that means will play with other perosn

                if (Button.Tag.ToString() == "?")
                {
                    switch (PlayerTurn)
                    {
                        case enPlayer.Person_One:
                            {
                                Button.Image = Resources.X;
                                Button.Tag = "X";
                                PlayerTurn = enPlayer.Person_Two;
                                GameStatus.Round++;
                                CheckWinner();

                                break;
                            }
                        case enPlayer.Person_Two:
                            {
                                Button.Image = Resources.O;
                                Button.Tag = "O";
                                PlayerTurn = enPlayer.Person_One;
                                GameStatus.Round++;
                                CheckWinner();
                                break;
                            }
                    }
                }
                else
                {
                    MessageBox.Show("Wrong Choice", "Worng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            // that mean wil play with computer
            else
            {
                if (Button.Tag.ToString() == "?")
                {
                    Button.Image = Resources.X;
                    Button.Tag = "X";
                    PlayerTurn = enPlayer.Computer;
                    Button.Refresh();
                    GameStatus.Round++;
                    CheckWinner();

                   
                    if (!GameStatus.GameOver)
                    {
                        System.Threading.Thread.Sleep(300);
                        MakeComputerMove();
                    }
                }
                else
                {
                    MessageBox.Show("Wrong Choice", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


            }

            if(GameStatus.Round == 9)
            {
                GameStatus.winner = enWinner.Draw;
                GameStatus.GameOver = true;
                btnResetGame.Visible = true;
                EndGame();
            }   
        }
        private void Box_Click(object sender, EventArgs e)
        {
            ChangeImage((Guna2CirclePictureBox)sender);
        }

        // Check Winner
        public void CheckWinner()
        {
            if (CheckValues(Box1, Box2, Box3))
                return;

            if (CheckValues(Box4, Box5, Box6))
                return;

            if (CheckValues(Box7, Box8, Box9))
                return;

            if (CheckValues(Box1, Box5, Box9))
                return;

            if (CheckValues(Box3, Box5, Box7))
                return;

            if (CheckValues(Box1, Box4, Box7))
                return;

            if (CheckValues(Box2, Box5, Box8))
                return;

            if (CheckValues(Box3, Box6, Box9))
                return;
        }
        public bool CheckValues(Guna2CirclePictureBox btn1, Guna2CirclePictureBox btn2, Guna2CirclePictureBox btn3)
        {


            if (btn1.Tag.ToString() != "?" && btn1.Tag.ToString() == btn2.Tag.ToString() && btn1.Tag.ToString() == btn3.Tag.ToString())
            {
                btn1.BackColor = Color.GreenYellow;
                btn2.BackColor = Color.GreenYellow;
                btn3.BackColor = Color.GreenYellow;

                string Tag = btn1.Tag.ToString();

                GameStatus.winner = Tag == "X" ? enWinner.Person_One : GameStatus.PlayWithComputer ? enWinner.Computer : enWinner.Person_Two; 

                GameStatus.GameOver = true;
                EndGame();
                return true;
            }
               
              GameStatus.GameOver = false;
              return false;
        }
       

        // ComputerMove
        public Guna2CirclePictureBox[] GetEmptyBoxes()
        {

            Guna2CirclePictureBox[] AllBoxes = { Box1, Box2, Box3, Box4, Box5, Box6, Box7, Box8, Box9 };
            Guna2CirclePictureBox[] EmptyBox = new Guna2CirclePictureBox[9];

            int EmptyCount = 0;

            foreach (Guna2CirclePictureBox box in AllBoxes)
            {
                if (box.Tag.ToString() == "?")
                {
                    EmptyBox[EmptyCount++] = box;
                }
            }

            Guna2CirclePictureBox[] FinalEmptyBoxes = new Guna2CirclePictureBox[EmptyCount];
            for (int i = 0; i < EmptyCount; i++)
            {
                FinalEmptyBoxes[i] = EmptyBox[i];
            }

            return FinalEmptyBoxes;
        }
        public void MakeComputerMove()
        {
            Guna2CirclePictureBox[] EmptyBoxes = GetEmptyBoxes();
            if (EmptyBoxes.Length > 0)
            {

                Random rand = new Random();
                int randomIndex = rand.Next(0, EmptyBoxes.Length);
                Guna2CirclePictureBox SelectedButton = EmptyBoxes[randomIndex];

                SelectedButton.Image = Resources.O;
                SelectedButton.Tag = "O";
                PlayerTurn = enPlayer.Person_One;
                CheckWinner();
                SelectedButton.Refresh();
            }
        }

        // Computer or Other Person
        private void btnWithComputer_Click(object sender, EventArgs e)
        {
            Box1.Enabled = Box2.Enabled = Box3.Enabled = Box4.Enabled = Box5.Enabled = Box6.Enabled = Box7.Enabled = Box8.Enabled = Box9.Enabled = true;
            GameStatus.PlayWithComputer = true;
            btnWithComputer.Enabled = btnWithPlayer2.Enabled = lblWith.Enabled = false;
            ComputerOrPlayer2.Text = "Computer ";


        }
        private void btnWithPlayer2_Click(object sender, EventArgs e)
        {

            Box1.Enabled = Box2.Enabled = Box3.Enabled = Box4.Enabled = Box5.Enabled = Box6.Enabled = Box7.Enabled = Box8.Enabled = Box9.Enabled = true;
            btnWithComputer.Enabled = btnWithPlayer2.Enabled = lblWith.Enabled =  false;
            GameStatus.PlayWithComputer = false;
            ComputerOrPlayer2.Text = "Player 2";

        }


        // End Game
        public void EndGame()
        {
            switch (GameStatus.winner)
            {
                case enWinner.Computer:
                    {
                        lblWinner.Text = "Your Lose  ";
                        lblWinner.ForeColor = Color.Red;

                        break;

                    }
                case enWinner.Person_One:
                    {
                        lblWinner.Text = "You Win";
                        lblWinner.ForeColor = Color.Green;
                        break;

                    }
                case enWinner.Person_Two:
                    {
                        lblWinner.Text = "Player 2 ";
                        break;

                    }
                case enWinner.Draw:
                    {
                        lblWinner.Text = "Draw";
                        lblWinner.ForeColor = Color.FromArgb(196, 170, 69);
                        break;

                    }
            }

            
            MessageBox.Show("GameOver", "GameOver", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnResetGame.Enabled = true;
        }

        // Restart Game
        private void ResestButton(Guna2CirclePictureBox btn)
        {
            btn.BackColor = Color.FromArgb(242, 243, 242);
            btn.Image = Resources.qq;
            btn.Tag = "?";
        }
        private void RestartGame()
        {
            NumberRound.Text =  CounterRound++.ToString();
            ResestButton(Box1);
            ResestButton(Box2);
            ResestButton(Box3);
            ResestButton(Box4);
            ResestButton(Box5);
            ResestButton(Box6);
            ResestButton(Box7);
            ResestButton(Box8);
            ResestButton(Box9);

            PlayerTurn = enPlayer.Person_One;
            lblWinner.Text = "inProgress";
            lblWinner.ForeColor = Color.Black;
            GameStatus.Round = 0;
            GameStatus.GameOver = false;

            ComputerOrPlayer2.Text = "Computer / Player2";
            GameStatus.winner = enWinner.inProgress;

            btnResetGame.Enabled = lblWith.Enabled =  false;
        }
        private void btnResetGame_Click(object sender, EventArgs e)
        {
            RestartGame();
            Box1.Enabled = Box2.Enabled = Box3.Enabled = Box4.Enabled = Box5.Enabled = Box6.Enabled = Box7.Enabled = Box8.Enabled = Box9.Enabled = false;
            btnWithComputer.Enabled = btnWithPlayer2.Enabled = lblWith.Enabled = true;

        }
 
    }
}
 