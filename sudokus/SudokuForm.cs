using System.Resources;

namespace sudokus
{
    public partial class SudokuForm : Form
    {
        readonly SudokuGame game;

        IEnumerator<SudokuGame>? enumerator;
        public SudokuForm()
        {
            InitializeComponent();
            Dictionary<Numbers, Image> dict = new Dictionary<Numbers, Image>
            {
                { Numbers.Zero, NumberImages.Images["Number_0.png"] },
                { Numbers.One, NumberImages.Images["Number_1.png"] },
                { Numbers.Two, NumberImages.Images["Number_2.png"] },
                { Numbers.Three, NumberImages.Images["Number_3.png"] },
                { Numbers.Four, NumberImages.Images["Number_4.png"] },
                { Numbers.Five, NumberImages.Images["Number_5.png"] },
                { Numbers.Six, NumberImages.Images["Number_6.png"] },
                { Numbers.Seven, NumberImages.Images["Number_7.png"] },
                { Numbers.Eight, NumberImages.Images["Number_8.png"] },
                { Numbers.Nine, NumberImages.Images["Number_9.png"] }
            };
            game = new SudokuGame(dict.GetValueOrDefault);
            game.Init();
            game.PrintGrid();
            enumerator = default;
            foreach (var item in NumberImages.Images.Keys)
            {
                System.Diagnostics.Debug.WriteLine(item);
            }
            int[] re = new int[9 * 9];
            JsonOpt.PrintOut(re);
        }

        private void SudokuInstant_Paint(object sender, PaintEventArgs e)
        {
            Graphics screeen = e.Graphics;
            screeen.FillEllipse(Brushes.Aqua, e.ClipRectangle);
            Rectangle small = e.ClipRectangle;
            small.Inflate(new Size(-10, -10));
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