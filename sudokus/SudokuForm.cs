using System;
using System.Globalization;
using System.Resources;
using System.Threading;

namespace sudokus
{
    public partial class SudokuForm : Form
    {
        SudokuGame game;
        public static ResourceManager resourceManage { get; private set; }
        public SudokuForm()
        {
            InitializeComponent();
            game = new SudokuGame();
            game.Init();
            game.PrintGrid();
            //ResourceManager rm = ResourceManager.CreateFileBasedResourceManager("Strings", "Resources", null);
            var rm = ResourceManager.CreateFileBasedResourceManager("Resources", "Resources", null);
            resourceManage = rm;
        }

        private void sudokuInstant_Paint(object sender, PaintEventArgs e)
        {
            var screeen = e.Graphics;
            screeen.FillEllipse(Brushes.Aqua,e.ClipRectangle);
            game.DrawGrid(screeen, e.ClipRectangle);
        }
    }
}