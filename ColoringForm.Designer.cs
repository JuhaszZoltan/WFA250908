namespace WFA250908
{
    partial class ColoringForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pbxGreen = new PictureBox();
            pbxRed = new PictureBox();
            pbxBlue = new PictureBox();
            pbxPurple = new PictureBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pbxGreen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbxRed).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbxBlue).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbxPurple).BeginInit();
            SuspendLayout();
            // 
            // pbxGreen
            // 
            pbxGreen.BackColor = Color.Chartreuse;
            pbxGreen.Location = new Point(12, 90);
            pbxGreen.Name = "pbxGreen";
            pbxGreen.Size = new Size(358, 67);
            pbxGreen.TabIndex = 0;
            pbxGreen.TabStop = false;
            // 
            // pbxRed
            // 
            pbxRed.BackColor = Color.Firebrick;
            pbxRed.Location = new Point(12, 201);
            pbxRed.Name = "pbxRed";
            pbxRed.Size = new Size(358, 67);
            pbxRed.TabIndex = 0;
            pbxRed.TabStop = false;
            // 
            // pbxBlue
            // 
            pbxBlue.BackColor = Color.DeepSkyBlue;
            pbxBlue.Location = new Point(12, 312);
            pbxBlue.Name = "pbxBlue";
            pbxBlue.Size = new Size(358, 67);
            pbxBlue.TabIndex = 0;
            pbxBlue.TabStop = false;
            // 
            // pbxPurple
            // 
            pbxPurple.BackColor = Color.DarkOrchid;
            pbxPurple.Location = new Point(12, 423);
            pbxPurple.Name = "pbxPurple";
            pbxPurple.Size = new Size(358, 67);
            pbxPurple.TabIndex = 0;
            pbxPurple.TabStop = false;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(358, 65);
            label1.TabIndex = 1;
            label1.Text = "Kattints egy tetszőleges téglalapra!";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ColoringForm
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 503);
            Controls.Add(label1);
            Controls.Add(pbxPurple);
            Controls.Add(pbxBlue);
            Controls.Add(pbxRed);
            Controls.Add(pbxGreen);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5, 5, 5, 5);
            Name = "ColoringForm";
            Text = "Színező";
            ((System.ComponentModel.ISupportInitialize)pbxGreen).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbxRed).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbxBlue).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbxPurple).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pbxGreen;
        private PictureBox pbxRed;
        private PictureBox pbxBlue;
        private PictureBox pbxPurple;
        private Label label1;
    }
}
