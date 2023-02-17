namespace sudokus
{
    class SudokuGame
    {
        private readonly Numbers[,] numbers;

        public bool IsSolved { get; protected set; }
        public int Width => numbers.GetLength(0);
        public int Height => numbers.GetLength(1);

        public SudokuGame()
        {
            numbers = new Numbers[9, 9];
            IsSolved = false;
            this.Reset();
        }
        public void Init()
        {
            IsSolved = false;
            Random r = new();
            var nums = NumbersExtensions.GetValidNums();
            if (true)
            {
                List<(int, int, Numbers)> h = new()
                {
                    (0, 0, Numbers.One),
                    (0, 0, Numbers.One),
                    (0, 8, Numbers.Six),
                    (1, 4, Numbers.Two),
                    (1, 2, Numbers.Six),
                    (1, 6, Numbers.Seven),
                    (2, 0, Numbers.Seven),
                    (2, 1, Numbers.Eight),
                    (2, 2, Numbers.Nine),
                    (2, 3, Numbers.Four),
                    (2, 4, Numbers.Five),
                    (2, 6, Numbers.One),
                    (2, 8, Numbers.Three),
                    (3, 3, Numbers.Eight),
                    (3, 5, Numbers.Seven),
                    (3, 8, Numbers.Four),
                    (4, 4, Numbers.Three),
                    (5, 2, Numbers.Nine),
                    (5, 5, Numbers.Four),
                    (5, 6, Numbers.Two),
                    (5, 8, Numbers.One),
                    (6, 0, Numbers.Three),
                    (6, 1, Numbers.One),
                    (6, 2, Numbers.Two),
                    (6, 3, Numbers.Nine),
                    (6, 4, Numbers.Seven),
                    (6, 7, Numbers.Four),
                    (7, 1, Numbers.Four),
                    (7, 4, Numbers.One),
                    (7, 5, Numbers.Two),
                    (7, 7, Numbers.Seven),
                    (7, 8, Numbers.Eight),
                    (8, 0, Numbers.Nine),
                    (8, 2, Numbers.Eight),
                };
                foreach ((int, int, Numbers) item in h)
                {
                    int first, second;
                    Numbers val;
                    (first, second, val) = item;
                    numbers[first, second] = val;
                }
            }
        }
        private bool IsMovePossible(int first, int second, Numbers num)
        {
            for (int i = 0; i < Width; i++)
            {
                if (numbers[first, i] == num)
                {
                    return false;
                }
            }
            for (int i = 0; i < Height; i++)
            {
                if (numbers[i, second] == num)
                {
                    return false;
                }
            }
            int x, y;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    x = first / 3 + i;
                    y = second / 3 + j;
                    if (numbers[x, y] == num)
                        return false;
                }
            }
            return true;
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
                            if (IsMovePossible(row, columb, num))
                            {

                                numbers[row, columb] = num;
                                var callback = () => { Solve(); };
                                callback();
                                if (!IsSolved)
                                {
                                    numbers[row, columb] = Numbers.Zero;
                                }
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
                            if (IsMovePossible(row, columb, num))
                            {
                                numbers[row, columb] = num;
                                yield return (this);
                                IEnumerator<SudokuGame> p = IterSolve();
                                yield return p.Current;
                                while (p.MoveNext())
                                {
                                    yield return p.Current;
                                }
                                yield return p.Current;

                                if (!IsSolved)
                                {
                                    numbers[row, columb] = Numbers.Zero;
                                }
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
            Pen pen = new Pen(Color.Red, 2f);
            pen.Alignment = System.Drawing.Drawing2D.PenAlignment.Center;
            Font f = SystemFonts.DialogFont;
            for (int row = 0; row < Width; row++)
            {
                for (int col = 0; col < Height; col++)
                {
                    var q = numbers[row, col];
                    float w = Size.Width / (float)9;
                    float h = Size.Height / (float)9;
                    float x = Size.Left + w * row;
                    float y = Size.Top + h * col;
                    RectangleF loc = new(x, y, w, h);
                    screen.DrawString(q.GetNumString(), f, Brushes.Black, loc);
                    Image m = q.GetImage();
                    System.Diagnostics.Debug.WriteLineIf(m == null, nameof(m) + "is null");
                    if (m != null)
                    {
                        //screen.DrawImageUnscaledAndClipped(m, new Rectangle((int)x, (int)y, (int)w, (int)h));
                        if (q != Numbers.Zero)
                        {
                            screen.DrawImage(m, loc);
                        }
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("JJJJJJJJJ");

                    }
                    //screen.FillRectangle(q.GetBrush(), loc);
                }
            }
            for (int i = 1; i < 9; i++)
            {
                int xcor = Size.Left + Size.Width * i / 9;
                screen.DrawLine(pen, xcor, Size.Top, xcor, Size.Bottom);
                int ycor = Size.Top + Size.Height * i / 9;
                screen.DrawLine(pen, Size.Left, ycor, Size.Right, ycor);
            }
            pen.Width *= 2;
            for (int i = 0; i < 4; i++)
            {
                int xcor = Size.Left + Size.Width * i / 3;
                screen.DrawLine(pen, xcor, Size.Top, xcor, Size.Bottom);
                int ycor = Size.Top + Size.Height * i / 3;
                screen.DrawLine(pen, Size.Left, ycor, Size.Right, ycor);
            }
        }
        public void PrintGrid()
        {
            System.Diagnostics.Debug.WriteLine(ToString());
        }

        public override string ToString()
        {
            string output = string.Empty;

            for (int row = 0; row < Width; row++)
            {
                output += '[';
                for (int col = 0; col < Height; col++)
                {
                    var q = numbers[row, col];
                    output += ((int)q).ToString().PadLeft(4);
                    output += ',';
                }
                output += "]\n";
            }
            return output;
        }
        public void Reset()
        {
            for (int i = 0; i < 81; i++)
            {
                numbers[i / 9, i % 9] = Numbers.Zero;
            }
        }
    }
}