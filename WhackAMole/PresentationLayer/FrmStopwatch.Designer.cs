using System.Windows.Forms;
using System.Drawing;

namespace WhackAMole.PresentationLayer
{
    partial class FrmStopwatch
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTimeElapsed;
        private Button btnStart;
        private Button btnStop;
        private Button btnReset;
        private Label lblScore;
        private Label lblLevel;
        private Button btnTarget;
        private Button btnDecoy;
        private System.Windows.Forms.Timer tmrStopwatch;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTimeElapsed = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblLevel = new System.Windows.Forms.Label();
            this.btnTarget = new System.Windows.Forms.Button();
            this.btnDecoy = new System.Windows.Forms.Button();
            this.tmrStopwatch = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // lblTimeElapsed
            // 
            this.lblTimeElapsed.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTimeElapsed.Location = new System.Drawing.Point(40, 12);
            this.lblTimeElapsed.Name = "lblTimeElapsed";
            this.lblTimeElapsed.Size = new System.Drawing.Size(320, 50);
            this.lblTimeElapsed.TabIndex = 0;
            this.lblTimeElapsed.Text = "00:00:00";
            this.lblTimeElapsed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(12, 300);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(90, 36);
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.BtnStartClickEH);
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(108, 300);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(90, 36);
            this.btnStop.TabIndex = 2;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.BtnStopClickEH);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(204, 300);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(90, 36);
            this.btnReset.TabIndex = 3;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.BtnResetClickEH);
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.Location = new System.Drawing.Point(420, 308);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(71, 20);
            this.lblScore.TabIndex = 4;
            this.lblScore.Text = "Score: 0";
            // 
            // lblLevel
            // 
            this.lblLevel.AutoSize = true;
            this.lblLevel.Location = new System.Drawing.Point(330, 308);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Size = new System.Drawing.Size(66, 20);
            this.lblLevel.TabIndex = 5;
            this.lblLevel.Text = "Level: 1";
            // 
            // btnTarget
            // 
            this.btnTarget.Location = new System.Drawing.Point(80, 120);
            this.btnTarget.Name = "btnTarget";
            this.btnTarget.Size = new System.Drawing.Size(80, 40);
            this.btnTarget.TabIndex = 6;
            this.btnTarget.Text = "Target";
            this.btnTarget.UseVisualStyleBackColor = true;
            this.btnTarget.Visible = false;
            this.btnTarget.Click += new System.EventHandler(this.BtnTargetClickEH);
            // 
            // btnDecoy
            // 
            this.btnDecoy.Location = new System.Drawing.Point(220, 160);
            this.btnDecoy.Name = "btnDecoy";
            this.btnDecoy.Size = new System.Drawing.Size(80, 40);
            this.btnDecoy.TabIndex = 7;
            this.btnDecoy.Text = "Decoy";
            this.btnDecoy.UseVisualStyleBackColor = true;
            this.btnDecoy.Visible = false;
            this.btnDecoy.Click += new System.EventHandler(this.BtnDecoyClickEH);
            // 
            // tmrStopwatch
            // 
            this.tmrStopwatch.Enabled = true;
            this.tmrStopwatch.Interval = 1000;
            this.tmrStopwatch.Tick += new System.EventHandler(this.TmrStopwatch);
            // 
            // FrmStopwatch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 350);
            this.Controls.Add(this.btnDecoy);
            this.Controls.Add(this.btnTarget);
            this.Controls.Add(this.lblLevel);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.lblTimeElapsed);
            this.Name = "FrmStopwatch";
            this.Text = "Stopwatch - Whack-A-Mole";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion
    }
}

