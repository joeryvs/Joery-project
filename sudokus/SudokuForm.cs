using System;
using System.Globalization;
using System.Resources;
using System.Threading;

namespace sudokus
{
    public partial class SudokuForm : Form
    {
        readonly SudokuGame game;
        public static ResourceManager ResourceManage { get; private set; }

        IEnumerator<SudokuGame> enumerator;
        public static ImageList.ImageCollection Images { get; private set; }
        public SudokuForm()
        {
            InitializeComponent();
            game = new SudokuGame();
            game.Init();
            game.PrintGrid();
            //ResourceManager rm = ResourceManager.CreateFileBasedResourceManager("Strings", "Resources", null);
            ResourceManage = ResourceManager.CreateFileBasedResourceManager("Resources", "Resources", null);
            Images = NumberImages.Images;
            foreach (var item in NumberImages.Images.Keys)
            {
                System.Diagnostics.Debug.WriteLine(item);
            }
            int[] re = new int[9*9];
            JsonOpt.PrintOut(re);
        }

        private void SudokuInstant_Paint(object sender, PaintEventArgs e)
        {
            Graphics screeen = e.Graphics;
            screeen.FillEllipse(Brushes.Aqua, e.ClipRectangle);
            Rectangle small = e.ClipRectangle;
            small.Inflate(new Size(-10,-10));
            game.DrawGrid(screeen, small);
        }
        private void instaSolveButton_Click(object sender, EventArgs e)
        {
            //game.Solve();
            //game.StackSolve();
            game.StackSolve2();
            sudokuInstant.Invalidate();
        }

        private void IterSolve(object sender, EventArgs e)
        {
            //IEnumerator<SudokuGame> q = game.IterStackSolve();
            IEnumerator<SudokuGame> q = game.IterSolve();
            enumerator = q;
            SolvingTimer.Start();
        }

        private void SolvingTimer_Tick(object sender, EventArgs e)
        {
            if (enumerator != null)
            {
                bool result = enumerator.MoveNext();
                sudokuInstant.Invalidate();
                if (!result)
                {
                    System.Diagnostics.Debug.WriteLine("timer stoppeds");
                    var timer = (System.Windows.Forms.Timer)sender;
                    timer.Stop();
                }
            }
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            game.Reset();
            game.Init();
            this.sudokuInstant.Invalidate();
            this.SudokuSlow.Invalidate();
        }
    }
}