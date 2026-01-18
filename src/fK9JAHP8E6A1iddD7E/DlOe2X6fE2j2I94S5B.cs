namespace fK9JAHP8E6A1iddD7E
{
    using System;
    using System.Drawing;
    using System.Drawing.Imaging;
    using System.IO;
    using System.Net;
    using System.Runtime.CompilerServices;

    internal static class DlOe2X6fE2j2I94S5B
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void fBkVZe6q5(Image  , Stream  , ImageFormat  )
        {
            if (  != null)
            {
                if (  is Bitmap)
                {
                     .Save( ,  );
                }
                else
                {
                    Metafile metafile;
                    if (  is Metafile)
                    {
                        metafile = null;
                        using (Bitmap bitmap = new Bitmap(1, 1))
                        {
                            using (Graphics graphics = Graphics.FromImage(bitmap))
                            {
                                IntPtr hdc = graphics.GetHdc();
                                metafile = new Metafile( , hdc);
                                graphics.ReleaseHdc(hdc);
                            }
                        }
                    }
                    else
                    {
                        return;
                    }
                    using (Graphics graphics2 = Graphics.FromImage(metafile))
                    {
                        graphics2.DrawImage( , 0, 0);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Image IXSpYc717(byte[]  )
        {
            if ((  == null) || ( .Length <= 0))
            {
                return null;
            }
            try
            {
                return (new ImageConverter().ConvertFrom( ) as Image);
            }
            catch
            {
                Bitmap image = new Bitmap(10, 10);
                using (Graphics graphics = Graphics.FromImage(image))
                {
                    graphics.DrawLine(Pens.Red, 0, 0, 10, 10);
                    graphics.DrawLine(Pens.Red, 0, 10, 10, 0);
                }
                return image;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Bitmap KNc2cGUYP(Image  )
        {
            if (  == null)
            {
                return null;
            }
            Bitmap image = new Bitmap( .Width,  .Height);
            image.SetResolution( .HorizontalResolution,  .VerticalResolution);
            using (Graphics graphics = Graphics.FromImage(image))
            {
                graphics.DrawImageUnscaled( , 0, 0);
            }
            return image;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static byte[] PnXYLUwEQ(string  )
        {
            if (string.IsNullOrEmpty( ))
            {
                return null;
            }
            using (WebClient client = new WebClient())
            {
                return client.DownloadData( );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void U53g8pjEU(Image  , string  , ImageFormat  )
        {
            using (FileStream stream = new FileStream( , FileMode.Create))
            {
                fBkVZe6q5( , stream,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static byte[] vgYo0SK7S(string  ) => 
            string.IsNullOrEmpty( ) ? null : File.ReadAllBytes( );

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void wkPIMYGXt(Image  , Stream  )
        {
            fBkVZe6q5( ,  , ImageFormat.Png);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Bitmap Y9lArvBSA(Image  , float  )
        {
            if (  == null)
            {
                return null;
            }
            ColorMatrix newColorMatrix = new ColorMatrix {
                Matrix33 = 1f -  
            };
            ImageAttributes imageAttr = new ImageAttributes();
            imageAttr.SetColorMatrix(newColorMatrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
            int width =  .Width;
            int height =  .Height;
            Bitmap image = new Bitmap(width, height);
            image.SetResolution( .HorizontalResolution,  .VerticalResolution);
            using (Graphics graphics = Graphics.FromImage(image))
            {
                graphics.Clear(Color.Transparent);
                graphics.DrawImage( , new Rectangle(0, 0, width, height), 0, 0, width, height, GraphicsUnit.Pixel, imageAttr);
            }
            return image;
        }
    }
}

