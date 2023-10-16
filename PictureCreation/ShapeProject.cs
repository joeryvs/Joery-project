using Library;
using System.Diagnostics;
namespace PictureCreation
{
    public partial class ShapeProject : Form
    {
        MainFormHelpers helper;
        Random random = new Random();
        int fileIndex = 0;
        List<string> puns = new();


        public ShapeProject()
        {
            InitializeComponent();
            Brush drawingBrush = Brushes.Transparent;
            Pen pen = new Pen(Color.Black, 5f);
            helper = new MainFormHelpers() { pen = pen, brush = drawingBrush };
            helper.bgColor = Color.Yellow;
            object r = MainFormHelpers.Shape.Circle;
            MainFormHelpers.Shape[] shapes = Enum.GetValues<MainFormHelpers.Shape>();
            object[] s = new object[shapes.Length];
            for (int i = 0; i < shapes.Length; i++)
            {
                s[i] = shapes[i];
            }
            this.ShapeBox.Items.AddRange(s);
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            DialogResult result = FullColor.ShowDialog();

            if (result.HasFlag(DialogResult.OK))
            {
                helper.bgColor = FullColor.Color;
            }
            else helper.bgColor = Color.White;


            const int width = 256;
            const int height = width;
            Size TempsSize = new Size(width, height);
            Canvas.Size = TempsSize;

            CanvasHeight.Value = TempsSize.Height;
            CanvasWidth.Value = TempsSize.Width;
            Canvas.Invalidate();


            //DirectoryInfo di = new(Directory.GetCurrentDirectory());
            //for (int i = 0; i < 3; i++)
            //    di = di.Parent ?? di;

            //string dirrrr = Path.Combine(di.FullName, $"onlinefotos");
            //fbd.SelectedPath = dirrrr;
            DialogResult t = PictureFolder.ShowDialog();
            Debug.WriteLine(t);
            switch (t)
            {
                case DialogResult.None:
                    break;
                case DialogResult.OK:
                    break;
                case DialogResult.Cancel:
                    break;
                case DialogResult.Abort:
                    break;
                case DialogResult.Retry:
                    break;
                case DialogResult.Ignore:
                    break;
                case DialogResult.Yes:
                    break;
                case DialogResult.No:
                    break;
                case DialogResult.TryAgain:
                    break;
                case DialogResult.Continue:
                    break;
                default:
                    break;
            }
            Debug.WriteLine(PictureFolder.SelectedPath);
            string dirrrr = PictureFolder.SelectedPath;
            if (!System.IO.Directory.Exists(dirrrr))
            {
                throw new DirectoryNotFoundException("hello smart person");
            }
            //IEnumerable<string> art = Directory.EnumerateFiles(dirrrr);
            this.AssingMapStuff(dirrrr);
        }





        private void Canvas_Paint(object sender, PaintEventArgs e)
        {
            helper.ShowPen = TransparentBox.Checked;
            helper.Draww(e);
            return;
        }

        private void SaveFile(object sender, EventArgs e)
        {
            var savingobj = new CanvasSaving(OutputDirString.Text);
            savingobj.ToSave(Funcs.randomstr(), Canvas);
            //Funcs.DirPath = OutputDirString.Text;
            //Funcs.ToSave(Funcs.randomstr(), Canvas);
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
                helper.brush = new TextureBrush(ImageResizing.ResizeImage(im, pb.Width, pb.Height));
            }
            finally
            {
                pb.Invalidate();

            };
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            TextBox t = (TextBox)sender;
            Funcs.DirPath = t.Text;
        }

        private void UpdatePicBox(object sender, EventArgs e)
        {
            Canvas.Width = (int)CanvasWidth.Value;
            Canvas.Height = (int)CanvasHeight.Value;
        }




        async private Task LargeTimeIntesifeFunction()
        {
            PictureBox p = Canvas;
            KnownColor[] qw = Enum.GetValues<KnownColor>();
            if (qw == null) return;
            var savingobj = new CanvasSaving(OutputDirString.Text);
            foreach (KnownColor item in qw)
            {
                helper.brush = null;
                if (item == null) continue;
                Color realCol = Color.FromKnownColor(item);
                SolidBrush sb = new SolidBrush(realCol);
                helper.brush = sb;
                p.Invalidate();
                savingobj.ToSave(item.ToString(), p,System.Drawing.Imaging.ImageFormat.Bmp);
                //Funcs.ToSave(item.ToString(), p);
                // Thread.Sleep(40);
                await Task.Delay(40);
            }
            //this.Close();
            return;
        }

        private void PrevButton_Click(object sender, EventArgs e)
        {
            fileIndex--;
            WordAssignment();
        }

        private void ChooseDirButtonClick(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = PictureFolder;
            DialogResult temp = fbd.ShowDialog();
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
                Debug.WriteLine(item);
            }
            fileIndex = 0;
            Debug.WriteLine($"{nameof(puns)} has {puns.Count} members");
        }

        private async void EndingButton_Click(object sender, EventArgs e)
        {
            var task = LargeTimeIntesifeFunction();
            await task;
            this.Close();
        }

        private void RedrawButtonClick(object sender, EventArgs e)
        {
            Canvas.Invalidate();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            object? w = ShapeBox.SelectedItem;
            ListBox.SelectedObjectCollection? q = ShapeBox.SelectedItems;
            var t = ShapeBox.SelectionMode;

            System.Diagnostics.Debug.WriteLine(w.GetType());
            if (w != null)
            {
                helper.ChangeShape(w.ToString());
            }
        }

        private void PenWidth_ValueChanged(object sender, EventArgs e)
        {
            NumericUpDown numericUpDown = (NumericUpDown)sender;
            helper.pen = new Pen(Color.Black, (float)numericUpDown.Value);
        }
    }
}