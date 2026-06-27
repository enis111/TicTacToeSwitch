using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace TicTacToeSwitch
{
	partial class Form1
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		//private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		//protected override void Dispose(bool disposing)
		//{
		//	if (disposing && (components != null))
		//	{
		//		components.Dispose();
		//	}
		//	base.Dispose(disposing);
		//}


		private Button btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9;
		private Button btnReset;
        private Button btnMode;
        Label lblScoreX, lblScoreO;

		private void InitializeComponent()
		{
			this.ClientSize = new Size(400, 500);
			this.Text = "Tic Tac Toe";

			lblScoreX = new Label();
			{
				lblScoreX.Text = "Score X: 0";
				lblScoreX.Location = new Point(50, 20);
				lblScoreX.AutoSize = true;
				lblScoreX.Font = new Font("Arial", 12);

			}

			lblScoreO = new Label();
			{
				lblScoreO.Text = "Score O: 0";
				lblScoreO.Location = new Point(250, 20);
				lblScoreO.AutoSize = true;
				lblScoreO.Font = new Font("Arial", 12);
			}
			btnReset = new Button();
			{
				btnReset.Text = "Reset";
				btnReset.Size = new Size(80, 30);
				btnReset.Location = new Point(160, 400);
			}

			btnReset.Click += btnReset_Click;


            btnMode = new Button();
            {
                btnMode.Text = "Modaliteti: 2 Lojtarë";
                btnMode.Size = new Size(200, 35);
                btnMode.Location = new Point(100, 475);
                btnMode.Font = new Font("Arial", 10);
                btnMode.BackColor = System.Drawing.Color.LightSteelBlue;
            }
            btnMode.Click += btnMode_Click;


            int x = 60, y = 80, s = 80, g = 10;
			btn1 = CreateButton(x, y);
			btn2 = CreateButton(x + s + g, y);
			btn3 = CreateButton(x + 2 * (s + g), y);

			btn4 = CreateButton(x, y + s + g);
			btn5 = CreateButton(x + s + g, y + s + g);
			btn6 = CreateButton(x + 2 * (s + g), y + s + g);

			btn7 = CreateButton(x, y + 2 * (s + g));
			btn8 = CreateButton(x + s + g, y + 2 * (s + g));
			btn9 = CreateButton(x + 2 * (s + g), y + 2 * (s + g));

			Controls.AddRange(new Control[]
			{
				lblScoreX, lblScoreO,
				btn1, btn2, btn3 ,
				btn4, btn5, btn6,
				btn7, btn8, btn9,
				btnReset , btnMode
			});
		}

			private Button CreateButton(int x, int y)
		{
			return new Button
			{
				Size = new Size(80, 80),
				Location = new Point(x, y),
				Font = new Font("Arial", 24)
			};
		}



		
		
	}
}

