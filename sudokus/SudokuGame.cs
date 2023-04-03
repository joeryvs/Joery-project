namespace sudokus
{
    class SudokuGame
    {
        private readonly Numbers[,] numbers;
        private readonly System.Func<Numbers,Image> get_image;
        public bool IsSolved { get; protected set; }
        public int Width => numbers.GetLength(0);
        public int Height => numbers.GetLength(1);

        public SudokuGame( Func<Numbers,Image> image_func)
        {
            get_image = image_func;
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
                    (5, 1, Numbers.Nine),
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
                //h.Clear();
                Setup(h);
            }
        }
        public void LoadFromFile(string filenaam)
        {
            var q = JsonOpt.translate(filenaam);
            Setup(q);
        }
        private void Setup(List<(int,int ,sudokus.Numbers)> h)
        {
            foreach ((int, int, Numbers) item in h)
            {
                int first, second;
                Numbers val;
                (first, second, val) = item;
                SetValue(first, second, val);
                //numbers[first, second] = val;
            }
        }
        private bool IsMovePossible(int first, int second, Numbers num)
        {
            for (int i = 0; i < Width; i++)
                if (numbers[first, i] == num)
                    return false;
            for (int i = 0; i < Height; i++)
                if (numbers[i, second] == num)
                    return false;
            int x, y;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    x = (first / 3) * 3 + i;
                    y = (second / 3) * 3 + j;
                    if (numbers[x, y] == num)
                        return false;
                }
            }
            return true;
        }
        public void Solve()
        {
            System.Diagnostics.Debug.WriteLine("Solve is happening");
            for (int row = 0; row < Width; row++)
                for (int columb = 0; columb < Height; columb++)
                {
                    if (!IsValueZero(row, columb))
                        continue;
                    Numbers[] y = NumbersExtensions.GetValidNums();
                    for (int i = 0; i < y.Length; i++)
                    {
                        Numbers num = y[i];
                        if (!IsMovePossible(row, columb, num))
                            continue;
                        SetValue(row, columb, num);
                        Solve(); // recursion
                        if (IsSolved)
                            return;
                        SetValue(row, columb, Numbers.Zero); // undo our action
                    }
                    return;
                }

            IsSolved = true;
            return;
        }
        public System.Collections.Generic.IEnumerator<SudokuGame> IterSolve()
        {
            for (int columb = 0; columb < Height; columb++)
                for (int row = 0; row < Width; row++)
                {
                    if (!IsValueZero(row, columb))
                        continue;
                    Numbers[] y = NumbersExtensions.GetValidNums();
                    foreach (Numbers num in y)
                    {
                        if (!IsMovePossible(row, columb, num)) continue;
                        SetValue(row, columb, num);
                        yield return (this);
                        IEnumerator<SudokuGame> p = IterSolve(); // recursion
                        while (p.MoveNext())
                        {
                            yield return p.Current;
                        }
                        p.Dispose();
                        if (IsSolved)
                            yield break;
                        SetValue(row, columb, Numbers.Zero);
                    }
                    yield break;
                }

            IsSolved = true;
            yield break;
        }

        public System.Collections.Generic.IEnumerator<int> IterSolveNumber()
        {
            for (int columb = 0; columb < Height; columb++)
                for (int row = 0; row < Width; row++)
                {
                    if (!IsValueZero(row, columb))
                        continue;
                    Numbers[] y = NumbersExtensions.GetValidNums();
                    foreach (Numbers num in y)
                    {
                        if (IsMovePossible(row, columb, num))
                        {
                            SetValue(row, columb, num);
                            yield return (0);
                            IEnumerator<int> p = IterSolveNumber(); // recursion
                            while (p.MoveNext())
                            {
                                yield return 1 + p.Current;
                            }
                            p.Dispose();
                            if (IsSolved)
                                yield break;
                            SetValue(row, columb, Numbers.Zero);
                        }
                    }
                    yield break;
                }

            IsSolved = true;
            yield break;
        }
        private void SetValue(int row, int columb, Numbers num)
        {
            numbers[row, columb] = num;
        }


        /// <summary>
        /// No recursion
        /// </summary>
        public void StackSolve2()
        {
            Stack<int> intStack = new Stack<int>();
            Numbers[] vals = NumbersExtensions.GetValidNums();
            for (int index = 0; index < Width * Height * vals.Length; index++)
            {
                SetRowAndCol(index, vals.Length, Height, out int row, out int col);
                if (!IsValueZero(row, col))
                    continue;
                Numbers num = vals[index % vals.Length];
                if (IsMovePossible(row, col, num))
                {
                    SetValue(row, col, num);
                    intStack.Push(index);
                    continue;
                }
                if (intStack.Count != 0 && num == vals[^1])
                {
                    index = intStack.Pop(); // we revert the index to an lower value
                    SetRowAndCol(index, vals.Length, Height, out row, out col);
                    SetValue(row, col, Numbers.Zero);
                    continue;
                }
            }
        }


        /// <summary>
        /// No recursion
        /// </summary>
        public IEnumerator<SudokuGame> IterStackSolve()
        {
            Stack<int> intStack = new Stack<int>();
            Numbers[] vals = NumbersExtensions.GetValidNums();
            for (int index = 0; index < Width * Height * vals.Length; index++)
            {
                SetRowAndCol(index, vals.Length, Height, out int row, out int col);
                if (!IsValueZero(row, col))
                {
                    continue;
                }
                Numbers num = vals[index % vals.Length];
                if (IsMovePossible(row, col, num))
                {
                    SetValue(row, col, num);
                    intStack.Push(index);
                    yield return this;
                    continue;
                }
                if (intStack.Count != 0 && num == vals[^1])
                {
                    //int temp = intStack.Pop();
                    index = intStack.Pop();
                    SetRowAndCol(index, vals.Length, Height, out row, out col);
                    SetValue(row, col, Numbers.Zero);
                    continue;
                }
            }
        }

        private static void SetRowAndCol(int index, int valslenght, int Height, out int row, out int col)
        {
            row = (index / valslenght) / Height;
            col = (index / valslenght) % Height;
        }
        private bool IsValueZero(int first, int second)
        {
            return numbers[first, second] == Numbers.Zero;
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
                    var q = numbers[col, row];
                    float w = Size.Width / (float)9;
                    float h = Size.Height / (float)9;
                    float x = Size.Left + w * row;
                    float y = Size.Top + h * col;
                    RectangleF loc = new(x, y, w, h);
                    screen.DrawString(q.GetNumString(), f, Brushes.Black, loc);
                    Image m = get_image(q);
                    System.Diagnostics.Debug.WriteLineIf(m == null, nameof(m) + "is null");
                    if (m != null && q != Numbers.Zero)
                    {
                        screen.DrawImage(m, loc);
                    }
                }
            }
            for (int i = 1; i < 9; i++)
            {
                DrawLines(screen, Size, pen, i, 9);
            }
            pen.Width *= 2;
            for (int i = 0; i < 4; i++)
            {
                DrawLines(screen, Size, pen, i, 3);
            }
        }

        private static void DrawLines(Graphics screen, Rectangle Size, Pen pen, int i, int Divisions)
        {
            int xcor = Size.Left + Size.Width * i / Divisions;
            screen.DrawLine(pen, xcor, Size.Top, xcor, Size.Bottom);
            int ycor = Size.Top + Size.Height * i / Divisions;
            screen.DrawLine(pen, Size.Left, ycor, Size.Right, ycor);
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