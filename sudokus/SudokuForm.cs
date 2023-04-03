using System.Resources;

namespace sudokus
{
    public partial class SudokuForm : Form
    {
        readonly SudokuGame game;
        public static ResourceManager ResourceManage { get; private set; } = ResourceManager.CreateFileBasedResourceManager("Resources", "Resources", null);

        IEnumerator<SudokuGame> enumerator;
        public static ImageList.ImageCollection Images { get; private set; }
        public SudokuForm()
        {
            InitializeComponent();
            //string fileNaam = num switch
            //{
            //    Numbers.Zero => "Number_0.png",
            //    Numbers.One => "Number_1.png",
            //    Numbers.Two => "Number_2.png",
            //    Numbers.Three => "Number_3.png",
            //    Numbers.Four => "Number_4.png",
            //    Numbers.Five => "Number_5.png",
            //    Numbers.Six => "Number_6.png",
            //    Numbers.Seven => "Number_7.png",
            //    Numbers.Eight => "Number_8.png",
            //    Numbers.Nine => "Number_9.png",
            //    _ => "Number_0.png",
            //};
            //Image t = sudokus.SudokuForm.Images[fileNaam];
            //_images.Add(num, t);
            var dict = new Dictionary<Numbers, Image>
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
            Image my_func(Numbers key) { return dict[key]; }
            game = new SudokuGame(my_func);
            game.Init();
            //game.LoadFromFile("1.json");
            game.PrintGrid();
            //ResourceManager rm = ResourceManager.CreateFileBasedResourceManager("Strings", "Resources", null);
            //ResourceManage = ResourceManager.CreateFileBasedResourceManager("Resources", "Resources", null);
            Images = NumberImages.Images;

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