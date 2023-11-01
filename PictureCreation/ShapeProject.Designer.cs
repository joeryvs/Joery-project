using System.Windows.Forms;

namespace PictureCreation
{
    partial class ShapeProject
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
            this.NewLineButton = new System.Windows.Forms.Button();
            this.PrevButton = new System.Windows.Forms.Button();
            this.BorderBox = new System.Windows.Forms.CheckBox();
            this.CanvasWidth = new System.Windows.Forms.NumericUpDown();
            this.CanvasHeight = new System.Windows.Forms.NumericUpDown();
            this.OutputDirString = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.EndingButton = new System.Windows.Forms.Button();
            this.FileNameBox = new System.Windows.Forms.CheckBox();
            this.button1 = new System.Windows.Forms.Button();
            this.DirButton = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.PenWidth = new System.Windows.Forms.NumericUpDown();
            this.ShapeBox = new System.Windows.Forms.ListBox();
            this.FullColor = new System.Windows.Forms.ColorDialog();
            this.PictureFolder = new System.Windows.Forms.FolderBrowserDialog();
            this.FormatBox = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CanvasWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CanvasHeight)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PenWidth)).BeginInit();
            this.SuspendLayout();
            // 
            // Canvas
            // 
            this.Canvas.Location = new System.Drawing.Point(12, 12);
            this.Canvas.Name = "Canvas";
            this.Canvas.Size = new System.Drawing.Size(256, 256);
            this.Canvas.TabIndex = 0;
            this.Canvas.TabStop = false;
            this.Canvas.Click += new System.EventHandler(this.RedrawButtonClick);
            this.Canvas.Paint += new System.Windows.Forms.PaintEventHandler(this.Canvas_Paint);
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
            // NewLineButton
            // 
            this.NewLineButton.Location = new System.Drawing.Point(542, 3);
            this.NewLineButton.Name = "NewLineButton";
            this.NewLineButton.Size = new System.Drawing.Size(126, 65);
            this.NewLineButton.TabIndex = 1;
            this.NewLineButton.Text = "Next Line";
            this.NewLineButton.UseVisualStyleBackColor = true;
            this.NewLineButton.Click += new System.EventHandler(this.NextLineClick);
            // 
            // PrevButton
            // 
            this.PrevButton.Location = new System.Drawing.Point(674, 0);
            this.PrevButton.Name = "PrevButton";
            this.PrevButton.Size = new System.Drawing.Size(134, 65);
            this.PrevButton.TabIndex = 1;
            this.PrevButton.Text = "previous Line";
            this.PrevButton.UseVisualStyleBackColor = true;
            this.PrevButton.Click += new System.EventHandler(this.PrevButton_Click);
            // 
            // BorderBox
            // 
            this.BorderBox.AutoSize = true;
            this.BorderBox.Location = new System.Drawing.Point(230, 39);
            this.BorderBox.Name = "BorderBox";
            this.BorderBox.Size = new System.Drawing.Size(172, 24);
            this.BorderBox.TabIndex = 2;
            this.BorderBox.Text = "show a black border?";
            this.BorderBox.UseVisualStyleBackColor = true;
            this.BorderBox.Click += new System.EventHandler(this.RedrawButtonClick);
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
            this.CanvasWidth.ValueChanged += new System.EventHandler(this.UpdatePicBox);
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
            this.CanvasHeight.ValueChanged += new System.EventHandler(this.UpdatePicBox);
            // 
            // OutputDirString
            // 
            this.OutputDirString.Location = new System.Drawing.Point(168, 95);
            this.OutputDirString.Name = "OutputDirString";
            this.OutputDirString.Size = new System.Drawing.Size(305, 27);
            this.OutputDirString.TabIndex = 4;
            this.OutputDirString.Text = "OutputDir";
            this.OutputDirString.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.OutputDirString);
            this.panel1.Controls.Add(this.EndingButton);
            this.panel1.Controls.Add(this.SaveButton);
            this.panel1.Controls.Add(this.FileNameBox);
            this.panel1.Controls.Add(this.BorderBox);
            this.panel1.Controls.Add(this.CanvasWidth);
            this.panel1.Controls.Add(this.CanvasHeight);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.DirButton);
            this.panel1.Controls.Add(this.NewLineButton);
            this.panel1.Controls.Add(this.PrevButton);
            this.panel1.Location = new System.Drawing.Point(12, 366);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(808, 125);
            this.panel1.TabIndex = 5;
            // 
            // EndingButton
            // 
            this.EndingButton.Location = new System.Drawing.Point(22, 69);
            this.EndingButton.Name = "EndingButton";
            this.EndingButton.Size = new System.Drawing.Size(140, 41);
            this.EndingButton.TabIndex = 1;
            this.EndingButton.Text = "AllColorsButton";
            this.EndingButton.UseVisualStyleBackColor = true;
            this.EndingButton.Click += new System.EventHandler(this.EndingButton_Click);
            // 
            // FileNameBox
            // 
            this.FileNameBox.AutoSize = true;
            this.FileNameBox.Location = new System.Drawing.Point(230, 65);
            this.FileNameBox.Name = "FileNameBox";
            this.FileNameBox.Size = new System.Drawing.Size(187, 24);
            this.FileNameBox.TabIndex = 2;
            this.FileNameBox.Text = "keep original filename?";
            this.FileNameBox.UseVisualStyleBackColor = true;
            this.FileNameBox.Click += new System.EventHandler(this.RedrawButtonClick);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(542, 74);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(126, 41);
            this.button1.TabIndex = 1;
            this.button1.Text = "Redraw Image";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.RedrawButtonClick);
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
            // panel2
            // 
            this.panel2.Controls.Add(this.PenWidth);
            this.panel2.Controls.Add(this.FormatBox);
            this.panel2.Controls.Add(this.ShapeBox);
            this.panel2.Location = new System.Drawing.Point(593, 35);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(200, 310);
            this.panel2.TabIndex = 6;
            // 
            // PenWidth
            // 
            this.PenWidth.DecimalPlaces = 4;
            this.PenWidth.Increment = new decimal(new int[] {
            25,
            0,
            0,
            131072});
            this.PenWidth.Location = new System.Drawing.Point(47, 110);
            this.PenWidth.Maximum = new decimal(new int[] {
            40,
            0,
            0,
            0});
            this.PenWidth.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.PenWidth.Name = "PenWidth";
            this.PenWidth.Size = new System.Drawing.Size(150, 27);
            this.PenWidth.TabIndex = 1;
            this.PenWidth.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.PenWidth.ValueChanged += new System.EventHandler(this.PenWidth_ValueChanged);
            // 
            // ShapeBox
            // 
            this.ShapeBox.FormattingEnabled = true;
            this.ShapeBox.ItemHeight = 20;
            this.ShapeBox.Location = new System.Drawing.Point(47, 0);
            this.ShapeBox.Name = "ShapeBox";
            this.ShapeBox.Size = new System.Drawing.Size(150, 104);
            this.ShapeBox.TabIndex = 0;
            this.ShapeBox.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // FullColor
            // 
            this.FullColor.FullOpen = true;
            // 
            // PictureFolder
            // 
            this.PictureFolder.Description = "Select a folder with pictures";
            this.PictureFolder.SelectedPath = "C:\\Users\\Universiteit Utrecht\\Desktop\\FoxBoy\\edited";
            // 
            // FormatBox
            // 
            this.FormatBox.FormattingEnabled = true;
            this.FormatBox.ItemHeight = 20;
            this.FormatBox.Location = new System.Drawing.Point(50, 159);
            this.FormatBox.Name = "FormatBox";
            this.FormatBox.Size = new System.Drawing.Size(150, 104);
            this.FormatBox.TabIndex = 0;
            this.FormatBox.SelectedIndexChanged += new System.EventHandler(this.FormatBox_SelectedIndexChanged);
            // 
            // ShapeProject
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(832, 501);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.Canvas);
            this.Name = "ShapeProject";
            this.Text = "Picture Creation Proces";
            this.Shown += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CanvasWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CanvasHeight)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.PenWidth)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private PictureBox Canvas;
        private Button SaveButton;
        private Button NewLineButton;
        private Button PrevButton;
        private CheckBox BorderBox;
        private NumericUpDown CanvasWidth;
        private NumericUpDown CanvasHeight;
        private TextBox OutputDirString;
        private Panel panel1;
        private Button DirButton;
        private Button EndingButton;
        private Button button1;
        private Panel panel2;
        private ListBox ShapeBox;
        private ColorDialog FullColor;
        private NumericUpDown PenWidth;
        private FolderBrowserDialog PictureFolder;
        private CheckBox FileNameBox;
        private ListBox FormatBox;
    }
}