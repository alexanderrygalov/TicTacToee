using System;
using System.Drawing;
using System.Windows.Forms;

namespace TicTacToe
{
    public partial class Form1 : Form
    {
       
        private bool isXTurn = true;    
        private int movesCount = 0;    
        private bool gameActive = true; 

        public Form1()
        {
            InitializeComponent();
            ResetGame();               
        }

        private void Disabled_btn()
        {
            foreach (Control c in this.Controls)
            {
                if (c is Button btn && btn != button10)
                    btn.Enabled = false;
            }
        }

        private bool CheckRows()
        {
            if (button1.Text == button2.Text && button2.Text == button3.Text && button1.Text != "") return true;
            if (button4.Text == button5.Text && button5.Text == button6.Text && button4.Text != "") return true;
            if (button7.Text == button8.Text && button8.Text == button9.Text && button7.Text != "") return true;
            return false;
        }

       
        private bool CheckColumns()
        {
            if (button1.Text == button4.Text && button4.Text == button7.Text && button1.Text != "") return true;
            if (button2.Text == button5.Text && button5.Text == button8.Text && button2.Text != "") return true;
            if (button3.Text == button6.Text && button6.Text == button9.Text && button3.Text != "") return true;
            return false;
        }

        
        private bool CheckDiagonals()
        {
            if (button1.Text == button5.Text && button5.Text == button9.Text && button1.Text != "") return true;
            if (button3.Text == button5.Text && button5.Text == button7.Text && button3.Text != "") return true;
            return false;
        }

        
        private void CheckWin()
        {
            if (CheckRows() || CheckColumns() || CheckDiagonals())
            {
                label3.Text = "Победили " + (isXTurn ? "X" : "O") + "";
                label2.Text = "Игра окончена";
                gameActive = false;
                Disabled_btn();
            }
            else if (movesCount == 9)
            {
                label3.Text = "Ничья!";
                label2.Text = "Игра окончена";
                gameActive = false;
                Disabled_btn();
            }
        }

        private void Button_Click(object sender, EventArgs e)
        {
            if (!gameActive) return;

            Button btn = (Button)sender;
            if (btn.Text != "") return;         

            btn.Text = isXTurn ? "X" : "O";
            btn.ForeColor = isXTurn ? Color.Blue : Color.Red;
            btn.Enabled = false;                 
            movesCount++;

            CheckWin();                        

            if (gameActive)                     
            {
                isXTurn = !isXTurn;
                label2.Text = "Ход: " + (isXTurn ? "X" : "O");
            }
        }

        private void ResetGame()
        {
            isXTurn = true;
            movesCount = 0;
            gameActive = true;
            label2.Text = "Ход: X";
            label3.Text = "";

            foreach (Control c in this.Controls)
            {
                if (c is Button btn && btn != button10)
                {
                    btn.Text = "";
                    btn.Enabled = true;
                    btn.ForeColor = Color.Black;
                }
            }
        }

        
        private void button10_Click(object sender, EventArgs e)
        {
            ResetGame();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}