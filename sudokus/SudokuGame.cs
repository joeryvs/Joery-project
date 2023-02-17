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
            for (int i = 0; i < 20; i++)
            {
                numbers[r.Next(Width), r.Next(Height)] = nums[r.Next(nums.Length)];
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