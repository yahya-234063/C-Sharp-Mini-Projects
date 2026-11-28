using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;
using static Text_Encryption.Form3;

namespace Text_Encryption
{
    public partial class Form3 : Form
    {

        // Structure
        public enum enWinner { Win , Lose}
        public struct GameStatus
        {
            public enWinner winner;
            public bool GameOver;
            public short PlayCount ;
        }
        public Form3()
        {
            InitializeComponent();
            LabTest2.Visible = lblques.Visible = txt1.Visible = btnCheck.Visible=  false;
            gameStatus.PlayCount = 1;
      
        }


        // Public Variable
        private Random rand = new Random();
        private int[] Original_Array;
        public short Counter ;
        GameStatus gameStatus;

        // Fill Array & Label & Title
        private void Fill_Array(int[] array)
        {

            for (int i = 0; i < array.Length; i++) {

                array[i] = rand.Next(20);
                Console.WriteLine(array[i]); 
            }
        }
        private void  Fill_Labels(Label[]labels , int[] array)
        {
            for (int i = 0; i < labels.Length; i++) {
                labels[i].Text = array[i].ToString();
            }
        }
        int GetRandomFromArray(int[] array) {
            int randomIndex = rand.Next(array.Length);
            return array[randomIndex];
        }


        // Start 
        public void StartGame()
        {
            btnEasy.Visible = btnMeduim.Visible = btnHard.Visible = true;
            txt1.Text = "";
            lblResult.ForeColor = Color.Black;
            
            lblRound.Text = "Round " + gameStatus.PlayCount.ToString();
            lblResult.Text = "In Progress";

            Label[] AllLabel = { Box1, Box2, Box3, Box4, Box5, Box6, Box7, Box8, Box9, Box10, Box11, Box12, Box13, Box14, Box15,Box17, Box16, Box18, Box19, Box20 };
            Original_Array = new int[AllLabel.Length];
            Fill_Array(Original_Array);
            Fill_Labels(AllLabel, Original_Array);
            LabTest2.Text = GetRandomFromArray(Original_Array).ToString();
            LabTest2.Visible = lblques.Visible = txt1.Visible = btnCheck.Visible = true;
        
            btnEasy.Visible = btnMeduim.Visible = btnHard.Visible = false;
            timer1.Enabled = true;
            gameStatus.PlayCount++;
        }
        private void btnEasy_Click(object sender, EventArgs e)
        {
            btnHard.Visible = btnMeduim.Visible = lblchoselevel.Visible = false ;
            Counter = 10;
            StartGame();
        }
        private void btnMeduim_Click(object sender, EventArgs e)
        {
            btnHard.Visible = btnEasy.Visible = lblchoselevel.Visible = false;
            Counter = 6;
            StartGame();

        }
        private void btnHard_Click(object sender, EventArgs e)
        {
            btnMeduim.Visible = btnEasy.Visible = lblchoselevel.Visible = false;
            Counter = 4;
            StartGame();
        }




        // clear Array & Label 
        private void FillEmptyArray(int[]array)
        {
            for(int i = 0; i < array.Length; i++)
            {
                array[i] = 0;
            }
        }
        private void FillEmptyLabel(Label[] label)
        {
            for (int i = 0; i < label.Length; i++)
            {
                label[i].Text = "0";
            }
        }
       

        // Timer
        private void timer1_Tick(object sender, EventArgs e)
        {
            Counter--;
            lblTime.Text = Counter.ToString();
            if (txt1.Text == "" && Counter == 0 )
            {
                gameStatus.winner = enWinner.Lose;
                Check_Game();
               
                return;
            }
            if (Counter == 0 )
            {
                Check_Game();
            }

        }

        // End Game
        public void EndGame()
        {
            // UI
            timer1.Enabled = false;
            lblTime.Text = "0";

            // Logic
            Label[] AllLabel = { Box1, Box2, Box3, Box4, Box5, Box6, Box7, Box8, Box9, Box10, Box11, Box12, Box13, Box14, Box15, Box16, Box17, Box18, Box19, Box20 };
            Original_Array = new int[AllLabel.Length];
            FillEmptyArray(Original_Array);
            FillEmptyLabel(AllLabel);

            switch (gameStatus.winner)
            {
                case enWinner.Win:
                    lblResult.ForeColor = Color.FromArgb(0,128,0);
                    lblResult.Text = "You Won !";                
                break;

                case enWinner.Lose:
                    lblResult.ForeColor = Color.FromArgb(255, 44, 4);
                    lblResult.Text = "You Lose !";
                break;
            }
            btnMeduim.Visible = btnEasy.Visible = btnHard.Visible = lblchoselevel.Visible= true;
           
        }

        // Check Result
        public int Check_Number(int[] arr ,int Number)
        {
            int Result = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                 
                if (arr[i] == Number)
                {
                    Result++;
                }
                  
            }
              return Result;

        }
        public void Check_Game()
        {



            int TargetNumber = int.Parse(LabTest2.Text);
            int FinalResult = Check_Number(Original_Array, TargetNumber);

            if (txt1.Text == "")
            {
                gameStatus.winner = enWinner.Lose;
                EndGame();
                return;
            }
            else
            {
                if (FinalResult == int.Parse(txt1.Text))
                {
                    gameStatus.winner = enWinner.Win;
                }

                else
                {
                    gameStatus.winner = enWinner.Lose;
                }
            }
            EndGame();
        }
        private void btnCheck_Click(object sender, EventArgs e)
        {
            if (txt1.Text == "")
            {
                gameStatus.winner = enWinner.Lose;
                EndGame();
                return;
            }

            Check_Game();
            

        }

        
    }

    }


 
 