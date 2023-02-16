namespace sudokus
{
    class SudokuGame
    {
        Numbers[,] numbers;

        public SudokuGame()
        {
            numbers = new Numbers[9,9];
        }
        public void Init()
        {

        }
        public void Solve()
        {

        }
        public System.Collections.Generic.IEnumerator<SudokuGame> IterSolve()
        {
            yield return (this);
        }
    }
}