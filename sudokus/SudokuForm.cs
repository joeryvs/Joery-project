namespace sudokus
{
    public partial class SudokuForm : Form
    {
        SudokuGame game;
        public SudokuForm()
        {
            InitializeComponent();
            game = new SudokuGame();
            game.Init();
            game.PrintGrid();
        }

        private void sudokuInstant_Paint(object sender, PaintEventArgs e)
        {
            var screeen = e.Graphics;
            screeen.FillEllipse(Brushes.Aqua,e.ClipRectangle);
            game.DrawGrid(screeen, e.ClipRectangle);
        }
    }
}