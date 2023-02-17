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
            ((System.ComponentModel.ISupportInitialize)(this.sudokuInstant)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SudokuSlow)).BeginInit();
            this.SuspendLayout();
            // 
            // sudokuInstant
            // 
            this.sudokuInstant.Location = new System.Drawing.Point(41, 34);
            this.sudokuInstant.Name = "sudokuInstant";
            this.sudokuInstant.Size = new System.Drawing.Size(270, 270);
            this.sudokuInstant.TabIndex = 0;
            this.sudokuInstant.TabStop = false;
            this.sudokuInstant.Paint += new System.Windows.Forms.PaintEventHandler(this.sudokuInstant_Paint);
            // 
            // SudokuSlow
            // 
            this.SudokuSlow.Location = new System.Drawing.Point(422, 34);
            this.SudokuSlow.Name = "SudokuSlow";
            this.SudokuSlow.Size = new System.Drawing.Size(270, 270);
            this.SudokuSlow.TabIndex = 0;
            this.SudokuSlow.TabStop = false;
            this.SudokuSlow.Paint += new System.Windows.Forms.PaintEventHandler(this.sudokuInstant_Paint);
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
            // SudokuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.SudokuSlow);
            this.Controls.Add(this.sudokuInstant);
            this.Name = "SudokuForm";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.sudokuInstant)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SudokuSlow)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private PictureBox sudokuInstant;
        private PictureBox SudokuSlow;
        internal ImageList NumberImages;
    }
}