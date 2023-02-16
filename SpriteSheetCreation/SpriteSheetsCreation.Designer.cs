namespace PictureCreation
{
    partial class SpriteSheetsCreation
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
            this.Canvas = new System.Windows.Forms.PictureBox();
            this.SaveButton = new System.Windows.Forms.Button();
            this.TransparentBox = new System.Windows.Forms.CheckBox();
            this.CanvasWidth = new System.Windows.Forms.NumericUpDown();
            this.CanvasHeight = new System.Windows.Forms.NumericUpDown();
            this.OutputDirString = new System.Windows.Forms.TextBox();
            this.OptionsPanel = new System.Windows.Forms.Panel();
            this.OutputFileName = new System.Windows.Forms.TextBox();
            this.RedrawButton = new System.Windows.Forms.Button();
            this.DirButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CanvasWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CanvasHeight)).BeginInit();
            this.OptionsPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // Canvas
            // 
            this.Canvas.Location = new System.Drawing.Point(12, 39);
            this.Canvas.Name = "Canvas";
            this.Canvas.Size = new System.Drawing.Size(358, 204);
            this.Canvas.TabIndex = 0;
            this.Canvas.TabStop = false;
            this.Canvas.SizeChanged += new System.EventHandler(this.Canvas_SizeChanged);
            this.Canvas.Click += new System.EventHandler(this.RedrawButtonClick);
            // 
            // SaveButton
            // 
            this.SaveButton.Location = new System.Drawing.Point(4, -2);
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.Size = new System.Drawing.Size(190, 65);
            this.SaveButton.TabIndex = 1;
            this.SaveButton.Text = "Save Button";
            this.SaveButton.UseVisualStyleBackColor = true;
            this.SaveButton.Click += new System.EventHandler(this.SaveFile);
            // 
            // TransparentBox
            // 
            this.TransparentBox.AutoSize = true;
            this.TransparentBox.Location = new System.Drawing.Point(230, 39);
            this.TransparentBox.Name = "TransparentBox";
            this.TransparentBox.Size = new System.Drawing.Size(206, 24);
            this.TransparentBox.TabIndex = 2;
            this.TransparentBox.Text = "which shape do you prefer";
            this.TransparentBox.UseVisualStyleBackColor = true;
            this.TransparentBox.Click += new System.EventHandler(this.RedrawButtonClick);
            // 
            // CanvasWidth
            // 
            this.CanvasWidth.Location = new System.Drawing.Point(386, 3);
            this.CanvasWidth.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.CanvasWidth.Name = "CanvasWidth";
            this.CanvasWidth.Size = new System.Drawing.Size(150, 27);
            this.CanvasWidth.TabIndex = 3;
            this.CanvasWidth.Value = new decimal(new int[] {
            40,
            0,
            0,
            0});
            // 
            // CanvasHeight
            // 
            this.CanvasHeight.Location = new System.Drawing.Point(230, 3);
            this.CanvasHeight.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.CanvasHeight.Name = "CanvasHeight";
            this.CanvasHeight.Size = new System.Drawing.Size(150, 27);
            this.CanvasHeight.TabIndex = 3;
            this.CanvasHeight.Value = new decimal(new int[] {
            40,
            0,
            0,
            0});
            // 
            // OutputDirString
            // 
            this.OutputDirString.Location = new System.Drawing.Point(4, 63);
            this.OutputDirString.Name = "OutputDirString";
            this.OutputDirString.Size = new System.Drawing.Size(305, 27);
            this.OutputDirString.TabIndex = 4;
            this.OutputDirString.Text = "ImagesGalore";
            this.OutputDirString.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // OptionsPanel
            // 
            this.OptionsPanel.Controls.Add(this.OutputFileName);
            this.OptionsPanel.Controls.Add(this.OutputDirString);
            this.OptionsPanel.Controls.Add(this.SaveButton);
            this.OptionsPanel.Controls.Add(this.TransparentBox);
            this.OptionsPanel.Controls.Add(this.CanvasWidth);
            this.OptionsPanel.Controls.Add(this.CanvasHeight);
            this.OptionsPanel.Controls.Add(this.RedrawButton);
            this.OptionsPanel.Controls.Add(this.DirButton);
            this.OptionsPanel.Location = new System.Drawing.Point(12, 366);
            this.OptionsPanel.Name = "OptionsPanel";
            this.OptionsPanel.Size = new System.Drawing.Size(808, 125);
            this.OptionsPanel.TabIndex = 5;
            // 
            // OutputFileName
            // 
            this.OutputFileName.Location = new System.Drawing.Point(4, 88);
            this.OutputFileName.Name = "OutputFileName";
            this.OutputFileName.Size = new System.Drawing.Size(305, 27);
            this.OutputFileName.TabIndex = 4;
            this.OutputFileName.Text = "ImageName";
            this.OutputFileName.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // RedrawButton
            // 
            this.RedrawButton.Location = new System.Drawing.Point(542, 74);
            this.RedrawButton.Name = "RedrawButton";
            this.RedrawButton.Size = new System.Drawing.Size(126, 41);
            this.RedrawButton.TabIndex = 1;
            this.RedrawButton.Text = "Redraw Image";
            this.RedrawButton.UseVisualStyleBackColor = true;
            this.RedrawButton.Click += new System.EventHandler(this.RedrawButtonClick);
            // 
            // DirButton
            // 
            this.DirButton.Location = new System.Drawing.Point(674, 69);
            this.DirButton.Name = "DirButton";
            this.DirButton.Size = new System.Drawing.Size(126, 41);
            this.DirButton.TabIndex = 1;
            this.DirButton.Text = "chooseDirectory";
            this.DirButton.UseVisualStyleBackColor = true;
            this.DirButton.Click += new System.EventHandler(this.ChooseDirButtonClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 20);
            this.label1.TabIndex = 6;
            this.label1.Text = "Previeuw:";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(832, 501);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.OptionsPanel);
            this.Controls.Add(this.Canvas);
            this.Name = "MainForm";
            this.Text = "Picture Creation Proces";
            this.Shown += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CanvasWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CanvasHeight)).EndInit();
            this.OptionsPanel.ResumeLayout(false);
            this.OptionsPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private PictureBox Canvas;
        private Button SaveButton;
        private CheckBox TransparentBox;
        private NumericUpDown CanvasWidth;
        private NumericUpDown CanvasHeight;
        private TextBox OutputDirString;
        private Panel OptionsPanel;
        private Button DirButton;
        private Button RedrawButton;
        private Label label1;
        private TextBox OutputFileName;
    }
}