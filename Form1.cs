using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TicTacToeSwitch
{
	public partial class Form1 : Form
	{

		bool isXTurn = true;
		int scoreX = 0;
		int scoreO = 0;
		int moveCount = 0;

        bool vsComputer = false;
        public Form1()
		{
			InitializeComponent();
			AddClickEvents();
			UpdateScore();
		}

		void AddClickEvents()
		{
			foreach(Control c in Controls)
			{
				if (c is Button btn && btn != btnReset)
				{
					btn.Click += Button_Click;
				}
			}
		}
		private void Button_Click(object sender ,EventArgs e)
		{
			Button btn = (Button)sender;
			if (btn.Text != "")
				return;
			btn.Text = isXTurn ? "X" : "O";
			btn.ForeColor = isXTurn ? Color.Blue : Color.Red;
			moveCount++;


			if(CheckWinner())
			{
				if (isXTurn) scoreX++; else  scoreO++;
				MessageBox.Show($"{btn.Text} FITON");
				UpdateScore();
				ResetBoard();
				return;
			}

			if( moveCount == 9)
			{
				MessageBox.Show("Barazim");
				ResetBoard();
				return;
			}
			isXTurn  = !isXTurn;

            if (vsComputer && !isXTurn)
            {
                ComputerMove();
            }

        }


        void ComputerMove()
        {
            string[] board = GetBoard();

            int bestScore = int.MinValue;
            int bestIndex = -1;

            for (int i = 0; i < 9; i++)
            {
                if (board[i] == "")
                {
                    board[i] = "O";
                    int score = Minimax(board, false, 0);
                    board[i] = "";
                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestIndex = i;
                    }
                }
            }

            if (bestIndex >= 0)
            {
                Button target = GetButtonByIndex(bestIndex);
                target.Text = "O";
                target.ForeColor = Color.Red;
                moveCount++;

                if (CheckWinner())
                {
                    scoreO++;
                    MessageBox.Show("O FITON");
                    UpdateScore();
                    ResetBoard();
                    return;
                }

                if (moveCount == 9)
                {
                    MessageBox.Show("Barazim");
                    ResetBoard();
                    return;
                }

                isXTurn = true;
            }
        }

        int Minimax(string[] board, bool isMaximizing, int depth)
        {
            int result = EvaluateBoard(board);
            if (result != 0) return result;
            if (board.All(c => c != "")) return 0;  

            if (isMaximizing)
            {
                int best = int.MinValue;
                for (int i = 0; i < 9; i++)
                {
                    if (board[i] == "")
                    {
                        board[i] = "O";
                        best = Math.Max(best, Minimax(board, false, depth + 1));
                        board[i] = "";
                    }
                }
                return best;
            }
            else
            {
                int best = int.MaxValue;
                for (int i = 0; i < 9; i++)
                {
                    if (board[i] == "")
                    {
                        board[i] = "X";
                        best = Math.Min(best, Minimax(board, true, depth + 1));
                        board[i] = "";
                    }
                }
                return best;
            }
        }

        int EvaluateBoard(string[] b)
        {
            int[][] lines = new int[][]
            {
                new[]{0,1,2}, new[]{3,4,5}, new[]{6,7,8},
                new[]{0,3,6}, new[]{1,4,7}, new[]{2,5,8},
                new[]{0,4,8}, new[]{2,4,6}
            };

            foreach (var line in lines)
            {
                if (b[line[0]] != "" && b[line[0]] == b[line[1]] && b[line[1]] == b[line[2]])
                {
                    return b[line[0]] == "O" ? +10 : -10;
                }
            }
            return 0;
        }

        string[] GetBoard()
        {
            return new string[]
            {
                btn1.Text, btn2.Text, btn3.Text,
                btn4.Text, btn5.Text, btn6.Text,
                btn7.Text, btn8.Text, btn9.Text
            };
        }

        Button GetButtonByIndex(int i)
        {
            Button[] btns = { btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9 };
            return btns[i];
        }



        bool CheckWinner()
		{
			string[,] b =
			{
				{ btn1.Text, btn2.Text, btn3.Text },
				{ btn4.Text, btn5.Text, btn6.Text },
				{ btn7.Text, btn8.Text, btn9.Text}
			};
			for(int i = 0; i < 3; i++)
			{
				if (b[i, 0] != "" && b[i, 0] == b[i, 1] && b[i, 1] == b[i, 2]) return true;
				if (b[0, i] != "" && b[0, i] == b[1, i] && b[1, i] == b[2, i]) return true;
		
			}
			if (b[0, 0] != "" && b[0, 0] == b[1, 1] && b[1, 1] == b[2, 2])
				return true;
			if (b[0, 2] != "" && b[0, 2] == b[1, 1] && b[1, 1] == b[2, 0])
				return true;

			return false;
		}
		private void Form1_Load(object sender, EventArgs e)
		{

		}

		void ResetBoard()
		{
			
			foreach(Control c in Controls)
			{
				if (c is Button btn && btn != btnReset)
				{
			       btn.Text="";

				}
				isXTurn = true;
				moveCount = 0;
             }
		}
		void UpdateScore()
		{
			lblScoreX.Text=$"X:{scoreX.ToString()}";
			lblScoreO.Text = $"O:{scoreO.ToString()}";
		}

		private void btnReset_Click(object sender, EventArgs e)
		{
			scoreO = scoreX = 0;
			UpdateScore();
			ResetBoard();
		}


        private void btnMode_Click(object sender, EventArgs e)
        {
            vsComputer = !vsComputer;
            btnMode.Text = vsComputer ? "Modaliteti: vs AI" : "Modaliteti: 2 Lojtarë";
            scoreO = scoreX = 0;
            UpdateScore();
            ResetBoard();
        }


        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
