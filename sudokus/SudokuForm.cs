namespace sudokus
{
    public partial class SudokuForm : Form
    {
        public SudokuForm()
        {
            InitializeComponent();
        }

        private void sudokuInstant_Paint(object sender, PaintEventArgs e)
        {
            var screeen = e.Graphics;
            screeen.FillEllipse(Brushes.Aqua,e.ClipRectangle);
        }
    }
}