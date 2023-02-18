namespace sudokus
{
    partial class SudokuForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SudokuForm));
            this.sudokuInstant = new System.Windows.Forms.PictureBox();
            this.SudokuSlow = new System.Windows.Forms.PictureBox();
            this.NumberImages = new System.Windows.Forms.ImageList(this.components);
            this.SolvingTimer = new System.Windows.Forms.Timer(this.components);
            this.instaSolveButton = new System.Windows.Forms.Button();
            this.IterSolveButton = new System.Windows.Forms.Button();
            this.ResetButton = new System.Windows.Forms.Button();
            this.FileSystemWatcher = new System.IO.FileSystemWatcher();
            ((System.ComponentModel.ISupportInitialize)(this.sudokuInstant)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SudokuSlow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FileSystemWatcher)).BeginInit();
            this.SuspendLayout();
            // 
            // sudokuInstant
            // 
            this.sudokuInstant.Location = new System.Drawing.Point(41, 34);
            this.sudokuInstant.Name = "sudokuInstant";
            this.sudokuInstant.Size = new System.Drawing.Size(270, 270);
            this.sudokuInstant.TabIndex = 0;
            this.sudokuInstant.TabStop = false;
            this.sudokuInstant.Paint += new System.Windows.Forms.PaintEventHandler(this.SudokuInstant_Paint);
            // 
            // SudokuSlow
            // 
            this.SudokuSlow.Location = new System.Drawing.Point(422, 34);
            this.SudokuSlow.Name = "SudokuSlow";
            this.SudokuSlow.Size = new System.Drawing.Size(270, 270);
            this.SudokuSlow.TabIndex = 0;
            this.SudokuSlow.TabStop = false;
            this.SudokuSlow.Paint += new System.Windows.Forms.PaintEventHandler(this.SudokuInstant_Paint);
            // 
            // NumberImages
            // 
            this.NumberImages.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.NumberImages.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("NumberImages.ImageStream")));
            this.NumberImages.TransparentColor = System.Drawing.Color.Transparent;
            this.NumberImages.Images.SetKeyName(0, "Number_0.png");
            this.NumberImages.Images.SetKeyName(1, "Number_1.png");
            this.NumberImages.Images.SetKeyName(2, "Number_2.png");
            this.NumberImages.Images.SetKeyName(3, "Number_3.png");
            this.NumberImages.Images.SetKeyName(4, "Number_4.png");
            this.NumberImages.Images.SetKeyName(5, "Number_5.png");
            this.NumberImages.Images.SetKeyName(6, "Number_6.png");
            this.NumberImages.Images.SetKeyName(7, "Number_7.png");
            this.NumberImages.Images.SetKeyName(8, "Number_8.png");
            this.NumberImages.Images.SetKeyName(9, "Number_9.png");
            // 
            // SolvingTimer
            // 
            this.SolvingTimer.Interval = 10;
            this.SolvingTimer.Tick += new System.EventHandler(this.SolvingTimer_Tick);
            // 
            // instaSolveButton
            // 
            this.instaSolveButton.BackColor = System.Drawing.Color.Lime;
            this.instaSolveButton.Location = new System.Drawing.Point(41, 331);
            this.instaSolveButton.Margin = new System.Windows.Forms.Padding(10);
            this.instaSolveButton.MaximumSize = new System.Drawing.Size(200, 150);
            this.instaSolveButton.MinimumSize = new System.Drawing.Size(50, 40);
            this.instaSolveButton.Name = "instaSolveButton";
            this.instaSolveButton.Size = new System.Drawing.Size(200, 100);
            this.instaSolveButton.TabIndex = 1;
            this.instaSolveButton.Text = "Insta Solve";
            this.instaSolveButton.UseVisualStyleBackColor = false;
            this.instaSolveButton.Click += new System.EventHandler(this.instaSolveButton_Click);
            // 
            // IterSolveButton
            // 
            this.IterSolveButton.BackColor = System.Drawing.Color.Lime;
            this.IterSolveButton.Location = new System.Drawing.Point(481, 331);
            this.IterSolveButton.Margin = new System.Windows.Forms.Padding(10);
            this.IterSolveButton.MaximumSize = new System.Drawing.Size(200, 150);
            this.IterSolveButton.MinimumSize = new System.Drawing.Size(50, 40);
            this.IterSolveButton.Name = "IterSolveButton";
            this.IterSolveButton.Size = new System.Drawing.Size(200, 100);
            this.IterSolveButton.TabIndex = 1;
            this.IterSolveButton.Text = "IterSolve";
            this.IterSolveButton.UseVisualStyleBackColor = false;
            this.IterSolveButton.Click += new System.EventHandler(this.IterSolve);
            // 
            // ResetButton
            // 
            this.ResetButton.BackColor = System.Drawing.Color.Lime;
            this.ResetButton.Location = new System.Drawing.Point(261, 331);
            this.ResetButton.Margin = new System.Windows.Forms.Padding(10);
            this.ResetButton.MaximumSize = new System.Drawing.Size(200, 150);
            this.ResetButton.MinimumSize = new System.Drawing.Size(50, 40);
            this.ResetButton.Name = "ResetButton";
            this.ResetButton.Size = new System.Drawing.Size(131, 100);
            this.ResetButton.TabIndex = 1;
            this.ResetButton.Text = "Reset";
            this.ResetButton.UseVisualStyleBackColor = false;
            this.ResetButton.Click += new System.EventHandler(this.ResetButton_Click);
            // 
            // FileSystemWatcher
            // 
            this.FileSystemWatcher.EnableRaisingEvents = true;
            this.FileSystemWatcher.SynchronizingObject = this;
            // 
            // SudokuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ResetButton);
            this.Controls.Add(this.IterSolveButton);
            this.Controls.Add(this.instaSolveButton);
            this.Controls.Add(this.SudokuSlow);
            this.Controls.Add(this.sudokuInstant);
            this.Name = "SudokuForm";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.sudokuInstant)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SudokuSlow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FileSystemWatcher)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private PictureBox sudokuInstant;
        private PictureBox SudokuSlow;
        public ImageList NumberImages;
        private System.Windows.Forms.Timer SolvingTimer;
        private Button instaSolveButton;
        private Button IterSolveButton;
        private Button ResetButton;
        private FileSystemWatcher FileSystemWatcher;
    }
}