using System;
using System.Globalization;
using System.Resources;
using System.Threading;

namespace sudokus
{
    public partial class SudokuForm : Form
    {
        readonly SudokuGame game;
        public static ResourceManager ResourceManage { get; private set; }
        public static ImageList.ImageCollection Images { get; private set; }
        public SudokuForm()
        {
            InitializeComponent();
            game = new SudokuGame();
            game.Init();
            game.PrintGrid();
            //ResourceManager rm = ResourceManager.CreateFileBasedResourceManager("Strings", "Resources", null);
            ResourceManage = ResourceManager.CreateFileBasedResourceManager("Resources", "Resources", null);
            Images = NumberImages.Images;
            foreach (var item in NumberImages.Images.Keys)
            {
                System.Diagnostics.Debug.WriteLine(item);
            }
        }

        private void SudokuInstant_Paint(object sender, PaintEventArgs e)
        {
            Graphics screeen = e.Graphics;
            screeen.FillEllipse(Brushes.Aqua, e.ClipRectangle);
            Rectangle small = e.ClipRectangle;
            small.Inflate(new Size(-10,-10));
            game.DrawGrid(screeen, small);
        }
        public static Bitmap GetImageByName(string imageName)
        {
            System.Reflection.Assembly asm = System.Reflection.Assembly.GetExecutingAssembly();
            string resourceName = asm.GetName().Name + ".Properties.Resources";
            var rm = new System.Resources.ResourceManager(resourceName, asm);
            return (Bitmap)rm.GetObject(imageName);

        }
    }
}