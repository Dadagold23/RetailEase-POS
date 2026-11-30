using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Drawing;
using System.IO;

namespace NEXTEP.Gateway.Common.Utilities
{
    public class ImageUtility
    {

        /// <summary>
        /// take jpeg images and makes a small thumbnail out of it. 
        /// </summary>
        public static string MakeThumbnail(byte[] jpegBytes)
        {
            try
            {
                // Load the jpeg image
                Bitmap src;
                string thumbNail = string.Empty;
                using (MemoryStream memstr = new MemoryStream())
                {
                    //byte[] jpegBytes = Convert.FromBase64String(jpeg);
                    memstr.Write(jpegBytes, 0, (int)jpegBytes.Length);
                    src = System.Drawing.Image.FromStream(memstr) as Bitmap;

                    int height = src.Height;
                    int width = src.Width;
                    Rectangle cropRect = new Rectangle();
                    Bitmap rescale = null;

                    // The idea is to scale the width to be the same as height. Once that's done, when the image is resized automatically
                    // through various windows controls, it will come out looking correct when the height and the width of the window 
                    // controls are the same.
                    if (width == height)
                    {
                        // do nothing
                        cropRect = new Rectangle(0, 0, width, height);
                    }
                    else if (width > height)
                    {
                        // Most common scenario - i.e., width is 640 and height is 480
                        int sideTrim = (width - height) / 2;        // 80 in the case of a 640X480
                        cropRect = new Rectangle(sideTrim, 0, height, height);
                    }
                    else
                    {
                        // height > width - trim the extra from the bottom
                        int bottomTrim = (height - width);
                        cropRect = new Rectangle(0, 0, width, height - bottomTrim);
                    }
                    rescale = src.Clone(cropRect, src.PixelFormat);
                    Bitmap final = new Bitmap(rescale, new Size(149, 149));

                    byte[] imageBytes;

                    using (System.IO.MemoryStream stream = new System.IO.MemoryStream())
                    {
                        final.Save(stream, System.Drawing.Imaging.ImageFormat.Bmp);
                        imageBytes = stream.ToArray();
                        thumbNail = Convert.ToBase64String(imageBytes);
                    }
                }

                return thumbNail;
            }
            catch (System.Exception e)
            {
                System.Console.WriteLine(DateTime.Now.ToString() + "\t" + "Problem converting image to thumbnail - should never happen: " + e.ToString());
                return "";
            }
        }

    }
}
