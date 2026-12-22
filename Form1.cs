using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Tic_Tac_Toe_Game.Properties;

namespace Tic_Tac_Toe_Game
{
    public partial class GameInterface : Form
    {
        enum enPlayer { Player1, Player2 }
        enum enWinner { InProgress, Player1, Player2, Draw }

        private struct stGameStatus
        {
            public enWinner Winner;
            public bool GameOver;
            public int PlayCount;
        }

        private stGameStatus gameStatus;
        private enPlayer PlayerTurn;
        private Image DefaultImage;
        private Color DefaultColor;

        public GameInterface()
        {
            InitializeComponent();
            DefaultImage = button1.Image;
            DefaultColor = button1.BackColor;
            RestartGame();
        }

        private void GameInterface_Paint(object sender, PaintEventArgs e)
        {
            Color Wight = Color.FromArgb(255, 255, 255);
            Pen pen = new Pen(Wight, 10);

            pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            //Horizontal Alignment
            e.Graphics.DrawLine(pen, 280, 260, 760, 260);
            e.Graphics.DrawLine(pen, 280, 380, 760, 380);

            //Vertical Alignment
            e.Graphics.DrawLine(pen, 440, 140, 440, 500);
            e.Graphics.DrawLine(pen, 600, 140, 600, 500);
        }

        private bool CheckValues(Button BTN1, Button BTN2, Button BTN3)
        {
            if (BTN1.Tag.ToString() != "?" &&
                BTN1.Tag.ToString() == BTN2.Tag.ToString() &&
                BTN1.Tag.ToString() == BTN3.Tag.ToString())
            {
                BTN1.BackColor = Color.Green;
                BTN2.BackColor = Color.Green;
                BTN3.BackColor = Color.Green;

                if (BTN1.Tag.ToString() == "X")
                    gameStatus.Winner = enWinner.Player1;
                else
                    gameStatus.Winner = enWinner.Player2;

                EndGame();
                return true;
            }

            return false;
        }

        private void CheckWinner()
        {
            if (CheckValues(button1, button2, button3)) return;
            if (CheckValues(button4, button5, button6)) return;
            if (CheckValues(button7, button8, button9)) return;
            if (CheckValues(button1, button4, button7)) return;
            if (CheckValues(button2, button5, button8)) return;
            if (CheckValues(button3, button6, button9)) return;
            if (CheckValues(button3, button5, button7)) return;
            if (CheckValues(button1, button5, button9)) return;

            if (gameStatus.PlayCount == 9)
            {
                gameStatus.Winner = enWinner.Draw;
                EndGame();
            }
        }

        private void EndGame()
        {
            gameStatus.GameOver = true;
            PlayerTurnNumber.Text = "Game Over";

            switch (gameStatus.Winner)
            {
                case enWinner.Player1:
                    Winner.Text = "Player 1";
                    break;
                case enWinner.Player2:
                    Winner.Text = "Player 2";
                    break;
                default:
                    Winner.Text = "Draw";
                    break;
            }

            MessageBox.Show("Game Over", "Game Over",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ChangeImage(Button BTN)
        {
            if (gameStatus.GameOver || BTN.Tag.ToString() != "?")
                return;

            switch (PlayerTurn)
            {
                case enPlayer.Player1:
                    BTN.Image = Resources.X;
                    BTN.Tag = "X";
                    PlayerTurn = enPlayer.Player2;
                    PlayerTurnNumber.Text = "Player 2";
                    break;

                case enPlayer.Player2:
                    BTN.Image = Resources.O;
                    BTN.Tag = "O";
                    PlayerTurn = enPlayer.Player1;
                    PlayerTurnNumber.Text = "Player 1";
                    break;
            }

            gameStatus.PlayCount++;
            CheckWinner();
        }

        private void ResetButton(Button BTN)
        {
            BTN.Image = DefaultImage;
            BTN.BackColor = DefaultColor;
            BTN.Tag = "?";
        }

        private void RestartGame()
        {
            ResetButton(button1);
            ResetButton(button2);
            ResetButton(button3);
            ResetButton(button4);
            ResetButton(button5);
            ResetButton(button6);
            ResetButton(button7);
            ResetButton(button8);
            ResetButton(button9);

            PlayerTurn = enPlayer.Player1;
            gameStatus.Winner = enWinner.InProgress;
            gameStatus.GameOver = false;
            gameStatus.PlayCount = 0;

            PlayerTurnNumber.Text = "Player 1";
            Winner.Text = "In Progress";
        }

        private void RestartBtn_Click(object sender, EventArgs e)
        {
            RestartGame();
        }

        // Using sender lets us handle all buttons with one event, avoiding repeated code.
        private void button_Click(object sender, EventArgs e)
        {
            ChangeImage((Button)sender);
        }

        //private void button1_Click(object sender, EventArgs e) { ChangeImage(button1); }
        //private void button2_Click(object sender, EventArgs e) { ChangeImage(button2); }
        //private void button3_Click(object sender, EventArgs e) { ChangeImage(button3); }
        //private void button4_Click(object sender, EventArgs e) { ChangeImage(button4); }
        //private void button5_Click(object sender, EventArgs e) { ChangeImage(button5); }
        //private void button6_Click(object sender, EventArgs e) { ChangeImage(button6); }
        //private void button7_Click(object sender, EventArgs e) { ChangeImage(button7); }
        //private void button8_Click(object sender, EventArgs e) { ChangeImage(button8); }
        //private void button9_Click(object sender, EventArgs e) { ChangeImage(button9); }


    }
}
