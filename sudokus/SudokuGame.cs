namespace sudokus
{
    class SudokuGame
    {
        Numbers[,] numbers;

        public bool IsSolved { get; protected set; }
        public int Width => numbers.GetLength(0);
        public int Height => numbers.GetLength(1);

        public SudokuGame()
        {
            numbers = new Numbers[9, 9];
            IsSolved = false;
        }
        public void Init()
        {
            IsSolved = false;
        }
        public void Solve()
        {
            for (int row = 0; row < Width; row++)
            {
                for (int columb = 0; columb < Height; columb++)
                {
                    if (numbers[row, columb] == Numbers.Zero)
                    {
                        var y = NumbersExtensions.GetValidNums();
                        foreach (Numbers num in y)
                        {
                            numbers[row, columb] = num;
                            Solve();
                            if (!IsSolved)
                            {
                                numbers[row, columb] = Numbers.Zero;
                            }
                        }
                        return;
                    }
                }
            }
            IsSolved = true;
        }
        public System.Collections.Generic.IEnumerator<SudokuGame> IterSolve()
        {
            for (int row = 0; row < Width; row++)
            {
                for (int columb = 0; columb < Height; columb++)
                {
                    if (numbers[row, columb] == Numbers.Zero)
                    {
                        var y = NumbersExtensions.GetValidNums();
                        foreach (Numbers num in y)
                        {
                            numbers[row, columb] = num;
                            yield return (this);
                            IEnumerator<SudokuGame> p = IterSolve();
                            yield return p.Current;
                            while (p.MoveNext())
                            {
                                yield return p.Current;
                            }
                            if (!IsSolved)
                            {
                                numbers[row, columb] = Numbers.Zero;
                            }
                        }
                        yield break;
                    }
                }
            }
            IsSolved = true;
            yield break;
        }
        public void DrawGrid(Graphics screen, Rectangle Size)
        {
            screen.FillRectangle(Brushes.White, Size);
            screen.DrawRectangle(Pens.Black, Size);
            Pen pen = Pens.Black;
            for (int i = 0; i < 9; i++)
            {
                Point p1, p2;
                p1 = new Point(Size.Left + Size.Width * i / 9, Size.Top);
                p2 = new Point(Size.Left + Size.Width * i / 9, Size.Bottom);
                screen.DrawLine(pen, p1, p2);
                int xcor = Size.Left + Size.Width * i / 9;
                int ycor = Size.Top + Size.Height * i / 9;
                screen.DrawLine(pen, xcor,  Size.Top, xcor, Size.Bottom);
                screen.DrawLine(pen, Size.Left,  ycor, Size.Right, ycor);
            }
        }
        public void PrintGrid()
        {
            System.Diagnostics.Debug.WriteLine(ToString());
        }

        public override string? ToString()
        {
            return base.ToString();
        }
    }
}