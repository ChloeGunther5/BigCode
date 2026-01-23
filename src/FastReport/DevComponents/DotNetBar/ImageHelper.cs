namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Drawing.Imaging;

    internal static class ImageHelper
    {
        public static unsafe Bitmap CreateGrayScaleImage(Image inputImage)
        {
            if (inputImage == null)
            {
                return null;
            }
            Bitmap bitmap = inputImage as Bitmap;
            if ((inputImage.PixelFormat != PixelFormat.Format32bppArgb) || (bitmap == null))
            {
                Bitmap image = new Bitmap(inputImage.Width, inputImage.Height, PixelFormat.Format32bppArgb);
                using (Graphics graphics = Graphics.FromImage(image))
                {
                    graphics.DrawImage(inputImage, 0, 0, inputImage.Width, inputImage.Height);
                }
                bitmap = image;
            }
            Bitmap bitmap3 = new Bitmap(bitmap.Width, bitmap.Height, PixelFormat.Format32bppArgb);
            BitmapData bitmapdata = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            BitmapData data2 = bitmap3.LockBits(new Rectangle(0, 0, bitmap3.Width, bitmap3.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            byte* numPtr = (byte*) bitmapdata.Scan0;
            byte* numPtr2 = (byte*) data2.Scan0;
            int num = bitmapdata.Stride - (bitmapdata.Width * 4);
            int height = bitmapdata.Height;
            int width = bitmapdata.Width;
            int num4 = 0;
            while (num4 < height)
            {
                int num5 = 0;
                while (true)
                {
                    if (num5 >= width)
                    {
                        numPtr += num;
                        numPtr2 += num;
                        num4++;
                        break;
                    }
                    byte num6 = (byte) ((numPtr[2] + 0xff) / 2);
                    byte num7 = (byte) ((numPtr[1] + 0xff) / 2);
                    byte num1 = (byte) (((((byte) ((numPtr[0] + 0xff) / 2)) * 0.299) + (num7 * 0.587)) + (num6 * 0.114));
                    byte num8 = num7 = num6 = num1;
                    numPtr2[0] = num8;
                    numPtr2[1] = num7;
                    numPtr2[2] = num6;
                    numPtr2[3] = numPtr[3];
                    numPtr += 4;
                    numPtr2 += 4;
                    num5++;
                }
            }
            bitmap3.UnlockBits(data2);
            bitmap.UnlockBits(bitmapdata);
            return bitmap3;
        }

        public static unsafe Bitmap CreateReflectionImage(Image inputImage)
        {
            if (inputImage == null)
            {
                return null;
            }
            Bitmap image = new Bitmap(inputImage.Width, inputImage.Height, PixelFormat.Format32bppArgb);
            using (Graphics graphics = Graphics.FromImage(image))
            {
                graphics.DrawImage(inputImage, 0, 0, inputImage.Width, inputImage.Height);
            }
            Bitmap bitmap2 = image;
            bitmap2.RotateFlip(RotateFlipType.Rotate180FlipX);
            Bitmap bitmap3 = new Bitmap(bitmap2.Width, bitmap2.Height, PixelFormat.Format32bppArgb);
            BitmapData bitmapdata = bitmap2.LockBits(new Rectangle(0, 0, bitmap2.Width, bitmap2.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            BitmapData data2 = bitmap3.LockBits(new Rectangle(0, 0, bitmap3.Width, bitmap3.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            byte* numPtr = (byte*) bitmapdata.Scan0;
            byte* numPtr2 = (byte*) data2.Scan0;
            int num = bitmapdata.Stride - (bitmapdata.Width * 4);
            int height = bitmapdata.Height;
            int width = bitmapdata.Width;
            int num4 = 0;
            while (num4 < height)
            {
                int num5 = Math.Max(0xc3, (int) (265.0 * ((num4 + (bitmapdata.Height * 0.4)) / ((double) bitmapdata.Height))));
                int num6 = 0;
                while (true)
                {
                    if (num6 >= width)
                    {
                        numPtr += num;
                        numPtr2 += num;
                        num4++;
                        break;
                    }
                    numPtr2[0] = numPtr[0];
                    numPtr2[1] = numPtr[1];
                    numPtr2[2] = numPtr[2];
                    numPtr2[3] = (byte) Math.Max(0, numPtr[3] - num5);
                    numPtr += 4;
                    numPtr2 += 4;
                    num6++;
                }
            }
            bitmap3.UnlockBits(data2);
            bitmap2.UnlockBits(bitmapdata);
            return bitmap3;
        }

        public static void DrawImageCenteredDpiAware(Graphics g, Image image, Rectangle r)
        {
            if ((g.DpiX == 96f) && (g.DpiY == 96f))
            {
                g.DrawImage(image, (int) (r.X + ((r.Width - image.Width) / 2)), (int) (r.Y + ((r.Height - image.Height) / 2)));
            }
            else
            {
                float num = g.DpiX / 96f;
                float num2 = g.DpiY / 96f;
                g.DrawImage(image, (float) (r.X + ((r.Width - (image.Width * num)) / 2f)), (float) (r.Y + ((r.Height - (image.Height * num2)) / 2f)), (float) (image.Width * num), (float) (image.Height * num2));
            }
        }
    }
}

