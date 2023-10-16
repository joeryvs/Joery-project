using System.Diagnostics;
using System.Drawing.Imaging;
using Library;

namespace PictureCreation
{
    public partial class SpriteSheetsCreation : Form
    {

        Random random = new Random();
        int fileIndex = 0;
        List<string> puns = new();
        Brush drawingBrush;
        Color bgColor = Color.Yellow;
        Bitmap coolSpriteSheet;

        public Brush DrawingBrush { get => drawingBrush; set => drawingBrush = value; }
        public Bitmap CoolSpriteSheet { get => coolSpriteSheet; set => coolSpriteSheet = value; }

        public SpriteSheetsCreation()
        {
            InitializeComponent();



            drawingBrush = Brushes.Transparent;
            coolSpriteSheet = new Bitmap(256, 256);


        }
        private void MainForm_Load(object sender, EventArgs e)
        {

            const int width = 64;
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

        }


        private void SaveFile(object sender, EventArgs e)
        {
            var savingobj = new CanvasSaving(OutputDirString.Text);
            //Funcs.DirPath = OutputDirString.Text;
            Bitmap temp = CoolSpriteSheet;
            savingobj.ActualSaving(temp, OutputFileName.Text + '@' + puns.Count);
            //Funcs.ActualSaving(temp,OutputFileName.Text + '@' + puns.Count);
            OutputFileName.Text += '_';
        }

        

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            //Funcs.DirPath = OutputDirString.Text;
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
                if (File.Exists(item) == false) continue;
                string item2 = System.IO.Path.GetExtension(item).Trim('.');
                Debug.WriteLine(item2);
                if (item2.ToLower() != ImageFormat.Png.ToString().ToLower()) continue; // removes all the non png
                puns.Add(item);
                Debug.WriteLine(item);
            }
            Debug.WriteLine($"puns has {puns.Count} members");

            MakeBitmap();
            return;
        }

        private void MakeBitmap()
        {
            Canvas.Image = null;
            int w = (int)CanvasWidth.Value;
            int h = (int)CanvasHeight.Value;
            if (puns.Count == 0)
            {
                Debug.WriteLine("No png in the folders");
                return;
            }
            Bitmap loving = new Bitmap(w * puns.Count, h);
            for (int index = 0; index < puns.Count; index++) // for index loop
            {
                string file = puns[index];
                Debug.WriteLine(file);
                Image org = Image.FromFile(file);
                Bitmap sizeCorrect = ImageResizing.ResizeImage(org, w, h);

                for (int x = 0; x < w; x++)
                {
                    for (int y = 0; y < h; y++)
                    {
                        int xcor = x + w * index;
                        int ycor = y;
                        Color col = sizeCorrect.GetPixel(x, y);
                        loving.SetPixel(xcor, ycor, col);
                    }
                }
            }

            CoolSpriteSheet = loving;
            Canvas.Size = CoolSpriteSheet.Size;
            Canvas.Image = CoolSpriteSheet;
            fileIndex = 0;
        }
        

        private void RedrawButtonClick(object sender, EventArgs e)
        {
            MakeBitmap();
        }

        private void Canvas_SizeChanged(object sender, EventArgs e)
        {
            OptionsPanel.Top = Math.Max(300, Canvas.Bottom) + 30;
            this.Height = OptionsPanel.Bottom + 50;
            this.Width = Math.Max(OptionsPanel.Right, Canvas.Right) + 50;
        }
    }
}