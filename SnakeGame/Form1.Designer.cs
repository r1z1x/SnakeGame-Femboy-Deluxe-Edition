namespace SnakeGame
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Игровое поле.
        /// </summary>
        private System.Windows.Forms.Panel fieldPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label hintLabel;

        /// <summary>
        /// Строка состояния сверху окна.
        /// </summary>
        private System.Windows.Forms.Label infoLabel;
        /// <summary>Кнопка запуска игры.</summary>
        private System.Windows.Forms.Button startButton;
        /// <summary>Кнопка перезапуска игры.</summary>
        private System.Windows.Forms.Button restartButton;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.fieldPanel = new System.Windows.Forms.Panel();
            this.infoLabel = new System.Windows.Forms.Label();
            this.startButton = new System.Windows.Forms.Button();
            this.restartButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // fieldPanel
            //
            this.fieldPanel.BackColor = System.Drawing.Color.FromArgb(255, 239, 249);
            this.fieldPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.fieldPanel.Location = new System.Drawing.Point(18, 88);
            this.fieldPanel.Name = "fieldPanel";
            this.fieldPanel.Size = new System.Drawing.Size(502, 502);
            this.fieldPanel.TabIndex = 0;
            //
            // infoLabel
            //
            this.infoLabel.AutoSize = false;
            this.infoLabel.Location = new System.Drawing.Point(18, 53);
            this.infoLabel.Name = "infoLabel";
            this.infoLabel.Size = new System.Drawing.Size(502, 30);
            this.infoLabel.TabIndex = 1;
            this.infoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // Form1
            //
            this.startButton.Location = new System.Drawing.Point(18, 602);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(160, 38);
            this.startButton.TabIndex = 2;
            this.startButton.Text = "Играть ♡";
            this.startButton.UseVisualStyleBackColor = false;
            this.startButton.Click += new System.EventHandler(this.startButton_Click);
            this.restartButton.Location = new System.Drawing.Point(190, 602);
            this.restartButton.Name = "restartButton";
            this.restartButton.Size = new System.Drawing.Size(160, 38);
            this.restartButton.TabIndex = 3;
            this.restartButton.Text = "Ещё раз";
            this.restartButton.UseVisualStyleBackColor = false;
            this.restartButton.Click += new System.EventHandler(this.restartButton_Click);
            this.ClientSize = new System.Drawing.Size(970, 674);
            this.Controls.Add(this.startButton);
            this.Controls.Add(this.restartButton);
            this.Controls.Add(this.infoLabel);
            this.Controls.Add(this.fieldPanel);
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Змейка ♡ Femboy Edition";
            this.BackColor = System.Drawing.Color.FromArgb(249, 218, 237);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.infoLabel.ForeColor = System.Drawing.Color.FromArgb(105, 54, 100);
            this.startButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.startButton.FlatAppearance.BorderSize = 0;
            this.startButton.BackColor = System.Drawing.Color.FromArgb(222, 125, 179);
            this.startButton.ForeColor = System.Drawing.Color.White;
            this.restartButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.restartButton.FlatAppearance.BorderSize = 0;
            this.restartButton.BackColor = System.Drawing.Color.FromArgb(203, 184, 238);
            this.restartButton.ForeColor = System.Drawing.Color.FromArgb(83, 49, 110);
            this.titleLabel = new System.Windows.Forms.Label();
            this.titleLabel.Text = "♡ BOYKISSER SNAKE ♡";
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(153, 66, 122);
            this.titleLabel.Location = new System.Drawing.Point(18, 8);
            this.titleLabel.Size = new System.Drawing.Size(502, 44);
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.Controls.Add(this.titleLabel);
            this.hintLabel = new System.Windows.Forms.Label();
            this.hintLabel.Text = "Стрелки / WASD  •  Enter — начать  ♡";
            this.hintLabel.Location = new System.Drawing.Point(18, 644);
            this.hintLabel.Size = new System.Drawing.Size(502, 24);
            this.hintLabel.ForeColor = System.Drawing.Color.FromArgb(105, 54, 100);
            this.Controls.Add(this.hintLabel);
            this.BackgroundImage = BoyArt.Load("collage");
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.titleLabel.BackColor = System.Drawing.Color.LavenderBlush;
            this.infoLabel.BackColor = System.Drawing.Color.LavenderBlush;
            this.hintLabel.BackColor = System.Drawing.Color.LavenderBlush;
            this.Controls.Add(BoyArt.Gallery());
            this.ResumeLayout(false);

        }

        #endregion
    }
}
