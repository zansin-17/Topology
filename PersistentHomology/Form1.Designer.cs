namespace PersistentHomology
{
    partial class Form1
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
            hScrollBar1 = new HScrollBar();
            SuspendLayout();
            // 
            // hScrollBar1
            // 
            hScrollBar1.Location = new Point(9, 9);
            hScrollBar1.Maximum = 809;
            hScrollBar1.Name = "hScrollBar1";
            hScrollBar1.Size = new Size(2174, 42);
            hScrollBar1.TabIndex = 0;
            hScrollBar1.ValueChanged += hScrollBar1_ValueChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(2192, 1274);
            Controls.Add(hScrollBar1);
            DoubleBuffered = true;
            Name = "Form1";
            Text = "Persistent Homology";
            Paint += Form1_Paint;
            KeyDown += Form1_KeyDown;
            MouseDown += Form1_MouseDown;
            MouseMove += Form1_MouseMove;
            MouseUp += Form1_MouseUp;
            Resize += Form1_Resize;
            ResumeLayout(false);
        }

        #endregion

        private HScrollBar hScrollBar1;
    }
}