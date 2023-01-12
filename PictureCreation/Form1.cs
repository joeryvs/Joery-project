using System.Diagnostics;
using Library;
namespace PictureCreation
{
    public partial class MainForm : Form
    {

        Random random = new Random();
        int fileIndex = 0;
        List<string> puns = new();
        Brush drawingBrush;
        Pen pen;
        Color bgColor = Color.Yellow;

        public Brush DrawingBrush { get => drawingBrush; set => drawingBrush = value; }
        public Pen DrawingPen { get => pen; set => pen = value; }

        public MainForm()
        {
            InitializeComponent();


            pen = Pens.Transparent;
            drawingBrush = Brushes.Transparent;
            pen = new Pen(Color.Black, 5f);
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            cd.ShowDialog();
            this.bgColor = cd.Color;


            const int width = 256;
            const int height = width;
            Size TempsSize = new Size(width, height);
            Canvas.Size = TempsSize;

            CanvasHeight.Value = TempsSize.Height;
            CanvasWidth.Value = TempsSize.Width;
            Canvas.Invalidate();


            FolderBrowserDialog fbd = new();
            DirectoryInfo di = new(Directory.GetCurrentDirectory());
            for (int i = 0; i < 3; i++)
                di = di.Parent ?? di;
            char sep = System.IO.Path.DirectorySeparatorChar;

            string dirrrr = Path.Combine(di.FullName, $"onlinefotos");
            fbd.SelectedPath = dirrrr;
            fbd.ShowDialog();
            Debug.WriteLine(fbd.SelectedPath);
            dirrrr = fbd.SelectedPath;
            if (System.IO.Directory.Exists(dirrrr) is false)
            {
                throw new DirectoryNotFoundException("hello smart person");
            }
            //IEnumerable<string> art = Directory.EnumerateFiles(dirrrr);
            this.AssingMapStuff(dirrrr);
        }





        private void Canvas_Paint(object sender, PaintEventArgs e)
        {
            Debug.WriteLine("canvas Beign drawn");
            Graphics screen = e.Graphics;
            screen.Clear(this.bgColor);

            Rectangle DrawRect = e.ClipRectangle;
            System.Drawing.Drawing2D.FillMode fm = System.Drawing.Drawing2D.FillMode.Winding;
            float w = (float)DrawRect.Width;
            float h = (float)DrawRect.Height;

            System.Drawing.Drawing2D.GraphicsPath path = new();
            path.Reset();
            path.AddLines(Funcs.CreateHexagon(w, h));
            path.FillMode = fm;
            if (DrawingBrush != null)
            {
                screen.FillPath(DrawingBrush, path);
            }
            if (this.TransparentBox.Checked)
            {
                if (DrawingPen != null)
                {
                    screen.DrawPath(DrawingPen, path);
                }
            }
            Debug.WriteLine("canvas succesfull drawn");
            Funcs.DirPath = OutputDirString.Text;
            return;
        }


        private void SaveFile(object sender, EventArgs e)
        {
            Funcs.DirPath = OutputDirString.Text;
            Funcs.ToSave(Funcs.randomstr(), Canvas);
        }

        private void NextLineClick(object sender, EventArgs e)
        {
            fileIndex++;
            WordAssignment();

        }

        private void WordAssignment()
        {
            if (fileIndex < 0)
                fileIndex = puns.Count - 1;
            string fileWord = puns[fileIndex % puns.Count];
            PictureBox pb = Canvas;
            try
            {

                if (File.Exists(fileWord) is false) return;
                Image im = Image.FromFile(fileWord);
                if (im == null) return;
                Debug.WriteLine(fileWord);
                this.DrawingBrush = new TextureBrush(ImageResizing.ResizeImage(im, pb.Width, pb.Height));
            }
            finally
            {
                pb.Invalidate();

            };
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            Funcs.DirPath = OutputDirString.Text;
        }

        private void UpdatePicBox(object sender, EventArgs e)
        {
            Canvas.Width = (int)CanvasWidth.Value;
            Canvas.Height = (int)CanvasHeight.Value;
        }




        async private void LargeTimeIntesifeFunction()
        {


            PictureBox p = Canvas;

            for (int col = 1; col < 177; col++)
            {
                DrawingBrush = null;
                KnownColor kc = (KnownColor)col;
                if (kc == null) continue;
                Color realCol = Color.FromKnownColor(kc);
                //Pen any = new Pen(realCol,15f);
                //DrawingPen = any;
                SolidBrush sb = new(realCol);
                DrawingBrush = sb;
                p.Invalidate();
                Funcs.ToSave(kc.ToString(), p);
            }
            this.Close();
            return;
        }

        private void PrevButton_Click(object sender, EventArgs e)
        {
            fileIndex--;
            WordAssignment();
        }

        private void ChooseDirButtonClick(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new();
            fbd.ShowDialog();
            Debug.WriteLine(fbd.SelectedPath);
            AssingMapStuff(fbd.SelectedPath);
        }
        private void AssingMapStuff(string dirrrr)
        {
            IEnumerable<string> art = Directory.EnumerateFiles(dirrrr);
            puns.Clear();
            foreach (string item in art)
            {
                puns.Add(item);
                System.Diagnostics.Debug.WriteLine(item);
            }
            fileIndex = 0;
            Debug.WriteLine($"puns has {puns.Count} members");
        }

        private void EndingButton_Click(object sender, EventArgs e)
        {
            LargeTimeIntesifeFunction();
        }

        private void RedrawButtonClick(object sender, EventArgs e)
        {
            Canvas.Invalidate();
        }
    }
}