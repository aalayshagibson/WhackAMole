using System;
using System.Drawing;
using System.Windows.Forms;

namespace WhackAMole.PresentationLayer
{
    public partial class FrmStopwatch : Form
    {
        // Stopwatch time state
        private TimeSpan timeElapsed = TimeSpan.Zero;

        // Game state
        private readonly Random rng = new Random();
        private int score = 0;
        private int level = 1;

        private const int GameSeconds = 60;
        private int lastDifficultyBumpAt = 0;

        public FrmStopwatch()
        {
            InitializeComponent();

            // Additional form-level events not wired in designer automatically
            this.Click += FrmStopwatch_FormClick;
            this.Resize += FrmStopwatch_Resize;
        }

        // Start game + stopwatch
        private void BtnStartClickEH(object sender, EventArgs e)
        {
            tmrStopwatch.Start();
        }

        // Pause game + stopwatch
        private void BtnStopClickEH(object sender, EventArgs e)
        {
            tmrStopwatch.Stop();
        }

        // Reset everything
        private void BtnResetClickEH(object sender, EventArgs e)
        {
            tmrStopwatch.Stop();
            timeElapsed = TimeSpan.Zero;
            score = 0;
            level = 1;
            lastDifficultyBumpAt = 0;

            lblTimeElapsed.Text = "00:00:00";
            lblScore.Text = "Score: 0";
            lblLevel.Text = "Level: 1";

            btnTarget.Visible = false;
            btnDecoy.Visible = false;

            tmrStopwatch.Interval = 1000;
        }

        // MAIN TIMER TICK EVENT — controls game, timer, movement, difficulty
        private void TmrStopwatch(object sender, EventArgs e)
        {
            // Advance time correctly
            timeElapsed = timeElapsed.Add(TimeSpan.FromMilliseconds(tmrStopwatch.Interval));
            lblTimeElapsed.Text = timeElapsed.ToString(@"hh\:mm\:ss");   // FIXED FORMAT

            int seconds = (int)timeElapsed.TotalSeconds;

            // Move target every 3 seconds
            if (seconds % 3 == 0)
            {
                RelocateButton(btnTarget, true, true);
                if (seconds % 6 == 0)
                    RelocateButton(btnDecoy, true, true);
            }

            // Every 15 seconds, increase difficulty
            if (seconds >= lastDifficultyBumpAt + 15)
            {
                lastDifficultyBumpAt = seconds;
                level++;
                lblLevel.Text = $"Level: {level}";

                // Speed up (min = 250ms)
                tmrStopwatch.Interval = Math.Max(250, (int)(tmrStopwatch.Interval * 0.85));

                // Shrink both buttons
                ShrinkButton(btnTarget, 4);
                ShrinkButton(btnDecoy, 4);
            }

            // End game after 60 seconds
            if (seconds >= GameSeconds)
            {
                tmrStopwatch.Stop();
                btnTarget.Visible = false;
                btnDecoy.Visible = false;

                MessageBox.Show(
                    $"Time is up! Final score: {score}",
                    "Game Over",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        // Hit target = +1 point
        private void BtnTargetClickEH(object sender, EventArgs e)
        {
            score++;
            lblScore.Text = $"Score: {score}";
            btnTarget.Visible = false;
        }

        // Hit decoy = -2 points
        private void BtnDecoyClickEH(object sender, EventArgs e)
        {
            score -= 2;
            if (score < 0) score = 0;

            lblScore.Text = $"Score: {score}";
            btnDecoy.Visible = false;
        }

        // Click background = penalty
        private void FrmStopwatch_FormClick(object sender, EventArgs e)
        {
            Point mouse = PointToClient(MousePosition);

            if (!btnTarget.Bounds.Contains(mouse) &&
                !btnDecoy.Bounds.Contains(mouse))
            {
                score = Math.Max(0, score - 1);
                lblScore.Text = $"Score: {score}";
            }
        }

        // Keep elements aligned when resizing
        private void FrmStopwatch_Resize(object sender, EventArgs e)
        {
            const int pad = 12;

            lblTimeElapsed.Top = pad;
            lblTimeElapsed.Left = (ClientSize.Width - lblTimeElapsed.Width) / 2;

            int bottom = ClientSize.Height - btnStart.Height - pad;

            btnStart.Top = bottom;
            btnStop.Top = bottom;
            btnReset.Top = bottom;

            btnStart.Left = pad;
            btnStop.Left = btnStart.Right + pad;
            btnReset.Left = btnStop.Right + pad;

            lblScore.Top = bottom + 6;
            lblLevel.Top = bottom + 6;

            lblScore.Left = ClientSize.Width - lblScore.Width - pad;
            lblLevel.Left = lblScore.Left - lblLevel.Width - pad;
        }

        // Helper: relocate buttons safely
        private void RelocateButton(Button b, bool visible, bool randomizeColor)
        {
            int maxLeft = Math.Max(0, ClientSize.Width - b.Width);
            int maxTop = Math.Max(0, ClientSize.Height - b.Height - 60);

            b.Left = rng.Next(0, Math.Max(1, maxLeft + 1));
            b.Top = rng.Next(lblTimeElapsed.Bottom + 8, Math.Max(lblTimeElapsed.Bottom + 8, maxTop + 1));

            if (randomizeColor)
            {
                b.BackColor = Color.FromArgb(
                    rng.Next(40, 256),
                    rng.Next(40, 256),
                    rng.Next(40, 256)
                );

                b.ForeColor = Color.White;
            }

            b.Visible = visible;
            b.BringToFront();
        }

        // Helper: shrink target/decoy over time
        private static void ShrinkButton(Button b, int delta)
        {
            int w = Math.Max(30, b.Width - delta);
            int h = Math.Max(24, b.Height - delta);
            b.Size = new Size(w, h);
        }
    }
}

