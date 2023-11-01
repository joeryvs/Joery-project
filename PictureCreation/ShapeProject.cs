using Library;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PictureCreation
{
    public partial class ShapeProject : Form
    {
        MainFormHelpers helper;
        Random random = new Random();
        FormatStorage formatStorage;
        int fileIndex = 0;
        List<string> puns = new();
        string? currentFile = null;

        public ShapeProject()
        {
            InitializeComponent();
            Brush drawingBrush = Brushes.Transparent;
            Pen pen = new Pen(Color.Black, 5f);
            helper = new MainFormHelpers() { pen = pen, brush = drawingBrush, bgColor = Color.Transparent };

            object r = MainFormHelpers.Shape.Circle;
            MainFormHelpers.Shape[] shapes = Enum.GetValues<MainFormHelpers.Shape>();
            this.ShapeBox.Items.AddRange(shapes.Select(c => (object)c).ToArray());
            formatStorage = new();
            this.FormatBox.Items.AddRange(formatStorage.GetValidFormatStrings().Select(c => (object)c).ToArray());
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            //DialogResult result = FullColor.ShowDialog();
            //if (result.HasFlag(DialogResult.OK))
            //{
            //    helper.bgColor = FullColor.Color;
            //}
            //else helper.bgColor = Color.White;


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

            Debug.WriteLine(PictureFolder.SelectedPath);
            string dirrrr = PictureFolder.SelectedPath;
            if (!Directory.Exists(dirrrr))
            {
                throw new DirectoryNotFoundException("hello smart person");
            }
            //IEnumerable<string> art = Directory.EnumerateFiles(dirrrr);
            this.AssingMapStuff(dirrrr);
        }





        private void Canvas_Paint(object sender, PaintEventArgs e)
        {
            helper.ShowPen = BorderBox.Checked;
            helper.Draww(e);
            return;
        }

        private void SaveFile(object sender, EventArgs e)
        {
            var savingobj = new CanvasSaving(OutputDirString.Text);
            ImageFormat? format = ImageFormat.Bmp;
            string savePath = RandomExtensions.OtherUnique();
            if (FileNameBox.Checked)
            {
                if (currentFile != null)
                {
                    var q = currentFile.Split(Path.DirectorySeparatorChar).Last();
                    savePath = Path.GetFileNameWithoutExtension(q);
                }
            }
            savingobj.ToSave(savePath, Canvas, format);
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
            if (fileIndex < 0)
            {
                return;
            }
            string fileWord = puns[fileIndex % puns.Count];
            currentFile = fileWord;
            PictureBox pb = Canvas;
            try
            {
                if (!File.Exists(fileWord)) return;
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
                Color realCol = Color.FromKnownColor(item);
                SolidBrush sb = new SolidBrush(realCol);
                helper.brush = sb;
                p.Invalidate();
                savingobj.ToSave(item.ToString(), p, ImageFormat.Bmp);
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
            object w = ShapeBox.SelectedItem;
            System.Diagnostics.Debug.WriteLine(w.GetType());
            if (w != null)
            {
                helper.TryChangeShape(w.ToString());
            }
        }

        private void PenWidth_ValueChanged(object sender, EventArgs e)
        {
            NumericUpDown numericUpDown = (NumericUpDown)sender;
            helper.pen = new Pen(Color.Black, (float)numericUpDown.Value);
        }

        private void FormatBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
    class FormatStorage
    {
        public ImageFormat Format { get; set; } = ImageFormat.Bmp;

        private Dictionary<string, ImageFormat> keyValuePairs;
        public FormatStorage()
        {
            keyValuePairs = new();
            ImageFormat[] d = new ImageFormat[] { ImageFormat.Bmp, ImageFormat.Png, ImageFormat.Jpeg, ImageFormat.Gif };
            foreach (var item in d)
            {
                keyValuePairs.Add(item.ToString(), item);
            }

        }

        public bool TryChangeFormat(string s)
        {
            if (keyValuePairs.TryGetValue(s, out var format))
            {
                Format = format;
                return true;
            }
            return false;
        }
        public IEnumerable<string> GetValidFormatStrings()
        {
            return keyValuePairs.Keys.ToArray();
        }
    }
}