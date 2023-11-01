using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;

namespace PictureCreation
{
    internal class FormatStorage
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