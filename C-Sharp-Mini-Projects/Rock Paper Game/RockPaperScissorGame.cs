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
using Text_Encryption.Properties;
using static Text_Encryption.Form3;
using static Text_Encryption.Rock_Paper_Game.RockPaperScissorGame;

namespace Text_Encryption.Rock_Paper_Game
{
    public partial class RockPaperScissorGame : Form
    {
        public RockPaperScissorGame( )
        {
            InitializeComponent();
            SetUpGame();
        }

        struct stGameStatus
        {
            public enPlayerChoice PlayerChoice;
            public enPlayerChoice ComputerChoice;
            public enWinner Winner;
            public  int PlayCount;
            public bool IsGameFinished;

        }
        public  enum enPlayerChoice {rock = 1 , paper  = 2 , scissor = 3 };
        public enum enWinner { draw = 1 , player = 2 , computer = 3}
        
        private stGameStatus gameStatus;
        
        private Random rand = new Random();
       // SetUp Game
       private void SetUpGame()
        {
            gameStatus.PlayCount = 1;
            btnRock.Tag = enPlayerChoice.rock;
            btnPaper.Tag = enPlayerChoice.paper;
            btnSessior.Tag = enPlayerChoice.scissor;
           
            btnPlayMore.Visible = false;

            btnRock.Click += PlayerChoice_Click;
            btnPaper.Click += PlayerChoice_Click;
            btnSessior.Click += PlayerChoice_Click;


        }

       // Player Choice
       private void PlayerChoice_Click(object sender , EventArgs e)
       {
            btnPlayMore.Visible = false;

            if(sender is Guna2Button selectedButton)
            {

                if(selectedButton.Tag != null)
                {
                    if(selectedButton.Tag is enPlayerChoice )
                    {
                        enPlayerChoice playerChoice = (enPlayerChoice)selectedButton.Tag;
                        ShowPlayerChoice(playerChoice);
                        PlayGameRound(playerChoice);
                    }
                }
            }
           


       }
       private void ShowPlayerChoice(enPlayerChoice Choice)
       {

            switch (Choice)
            {
                case enPlayerChoice.rock:

                    pictureBox1.Image = Resources.rock;
                    lblSymbol.Text = "🪨";
                    YourSym.Text = "🪨";
                    lblChoice.Text = "Rock";

                    break;

                case enPlayerChoice.paper:
                    pictureBox1.Image = Resources.paper;
                    lblSymbol.Text = "📄";
                    YourSym.Text = "📄";
                    lblChoice.Text = "Paper";
                    break;

                    case enPlayerChoice.scissor:
                    pictureBox1.Image = Resources.scissors;
                    lblSymbol.Text = "✂️";
                    YourSym.Text = "✂️";
                    lblChoice.Text = "Scissors";
                    break;
            }

            gameStatus.PlayerChoice = Choice;
       }


        // Computer Choice
        private enPlayerChoice GetComputerChoice()
        {

            int randomNumber = rand.Next(1,4);
           

            return (enPlayerChoice)randomNumber;

        }
        private async Task showComputerChoice(enPlayerChoice Choice)
        {
            await Task.Delay(500);
            switch (Choice)
            {
                case enPlayerChoice.rock:
                    pictureBox2.Image = Resources.rock;
                    lblcomsym.Text = "🪨";
                    ComSym.Text = "🪨";
                    lblcomChoice.Text = "Rock";
                    break;

                case enPlayerChoice.paper:
                    pictureBox2.Image = Resources.paper;
                    lblcomsym.Text = "📄";
                    ComSym.Text = "📄";
                    lblcomChoice.Text = "Paper";
                    break;
                
                case enPlayerChoice.scissor:
                    pictureBox2.Image = Resources.scissors;
                    lblcomsym.Text = "✂️";
                    ComSym.Text = "✂️";
                    lblcomChoice.Text = "Scissors";
                    break;

            }
        }

        // Start Game
        private async void PlayGameRound(enPlayerChoice PlayerChoice)
        {
            enPlayerChoice ComputerChoice = GetComputerChoice();
            gameStatus.ComputerChoice = ComputerChoice;

            await showComputerChoice(ComputerChoice);
            DetermineWinner(PlayerChoice, ComputerChoice);

            btnPaper.Visible = btnRock.Visible = btnSessior.Visible = false;
         

        }
        private void DetermineWinner(enPlayerChoice Player, enPlayerChoice Computer)
        {
            gameStatus.Winner = CheckWinner(Player, Computer);
            ShowResult();
        }
        public enWinner  CheckWinner (enPlayerChoice Player ,enPlayerChoice Computer){



            if (Player == Computer)
                return enWinner.draw;

            else if(Player == enPlayerChoice.rock && Computer == enPlayerChoice.scissor||
                    Player == enPlayerChoice.scissor && Computer == enPlayerChoice.paper||
                    Player == enPlayerChoice.paper && Computer == enPlayerChoice.rock
                ) {


                return enWinner.player;
            }
                   
                    
            else
            return enWinner.computer;
        }
        private void ShowResult()
        {
            switch (gameStatus.Winner) { 
            
            case enWinner.player:
                    lblWinorLose.Text =  "Win";
                    lblwinorlostyour.Text =  "Win";
                    lblwonorlose2.Text =  "Lose";
                    lblWinorLose.ForeColor = Color.Green;
                    lblwinorlostyour.ForeColor = Color.Green;
                    lblwonorlose2.ForeColor = Color.Red;
                     
                    break; 
                
                case enWinner.computer:
                    lblWinorLose.Text = "Lose";
                    lblwinorlostyour.Text = "Lose";
                    lblwonorlose2.Text =  "Win";
                    lblWinorLose.ForeColor = Color.Red;
                    lblwinorlostyour.ForeColor = Color.Red;
                    lblwonorlose2.ForeColor = Color.Green;

                    break; 
                
                case enWinner.draw:
                    lblWinorLose.Text = "Draw";
                    lblwonorlose2.Text = "Draw";
                    lblwinorlostyour.Text = "Draw";
                    lblWinorLose.ForeColor = Color.FromArgb(255, 204, 93);
                    lblwinorlostyour.ForeColor = Color.FromArgb(255, 204, 93);
                    lblwonorlose2.ForeColor = Color.FromArgb(255, 204, 93);

                    break;
            }
            btnPlayMore.Visible = true;
        }

        private void RockPaperScissorGame_Load(object sender, EventArgs e)
        {

        }

        private void btnPlayMore_Click(object sender, EventArgs e)
        {

            pictureBox2.Image = Resources.qq;
            lblcomsym.Text = "";
            ComSym.Text = "";
            lblcomChoice.Text = "";

            pictureBox1.Image = Resources.qq;
            lblSymbol.Text = "";
            YourSym.Text = "";

            lblChoice.Text = "";
            lblWinorLose.Text = "";
            lblwinorlostyour.Text = "";
            lblwonorlose2.Text = "";

            btnPlayMore.Visible=false;
            btnPaper.Visible = btnRock.Visible = btnSessior.Visible = true;
            gameStatus.PlayCount++;
            lblround.Text = "Round " + gameStatus.PlayCount;


        }

        
    }
}
