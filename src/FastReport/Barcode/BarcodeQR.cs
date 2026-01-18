namespace FastReport.Barcode
{
    using d2QVY3FHPXNBiCnm0Bk;
    using eFi3P8ax3ZF7E0s2f0L;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using xsstNRWPVwrIQ3CPPB2;

    public class BarcodeQR : Barcode2DBase
    {
        private QRCodeErrorCorrection fKwItguwrrV;
        private QRCodeEncoding n5sItVZcZ7J;
        private bool m9CItoJjoM1;
        private oHB7X1asqFtKQT38nn0 EK2ItpTvE7w;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public BarcodeQR()
        {
            this.Encoding = QRCodeEncoding.UTF8;
            this.QuietZone = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(BarcodeBase source)
        {
            base.Assign(source);
            BarcodeQR eqr = source as BarcodeQR;
            this.ErrorCorrection = eqr.ErrorCorrection;
            this.Encoding = eqr.Encoding;
            this.QuietZone = eqr.QuietZone;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void H5Jj0Jg4DOF(Graphics g, float kx, float ky)
        {
            int num = 0;
            while (num < this.EK2ItpTvE7w.Height)
            {
                int num2 = 0;
                while (true)
                {
                    if (num2 >= this.EK2ItpTvE7w.Width)
                    {
                        num++;
                        break;
                    }
                    int num3 = this.EK2ItpTvE7w.jjt2cVDHSMG(num2, num);
                    Brush brush = (num3 == 0) ? Brushes.Black : Brushes.White;
                    g.FillRectangle(brush, (float) ((num2 * 4) * kx), (float) ((num * 4) * ky), (float) (4f * kx), (float) (4f * ky));
                    num2++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string lghItIF15Lk()
        {
            switch (this.n5sItVZcZ7J)
            {
                case QRCodeEncoding.UTF8:
                    return "UTF-8";

                case QRCodeEncoding.ISO8859_1:
                    return "ISO-8859-1";

                case QRCodeEncoding.Shift_JIS:
                    return "Shift_JIS";

                case QRCodeEncoding.Windows_1251:
                    return "Windows-1251";

                case QRCodeEncoding.cp866:
                    return "cp866";
            }
            return "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private vRomV4FdA9u2GRsgusJ M9tIt2nkJMw()
        {
            switch (this.fKwItguwrrV)
            {
                case QRCodeErrorCorrection.L:
                    return vRomV4FdA9u2GRsgusJ.I5qIYNp3mB5;

                case QRCodeErrorCorrection.M:
                    return vRomV4FdA9u2GRsgusJ.ErDIYLXQymi;

                case QRCodeErrorCorrection.Q:
                    return vRomV4FdA9u2GRsgusJ.cskIYTIiNqW;

                case QRCodeErrorCorrection.H:
                    return vRomV4FdA9u2GRsgusJ.KFBIYsmQ1VS;
            }
            return vRomV4FdA9u2GRsgusJ.I5qIYNp3mB5;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override SizeF N5Pjwc06Otd()
        {
            int num = base.VLk843uuAu ? 0x12 : 0;
            return new SizeF((float) (this.EK2ItpTvE7w.Width * 4), (float) ((this.EK2ItpTvE7w.Height * 4) + num));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void rOZjwa6v2Am(string text, bool showText, int angle, float zoom)
        {
            base.rOZjwa6v2Am(text, showText, angle, zoom);
            this.EK2ItpTvE7w = utOiglW6jYQQKldM5VB.yqlIxvULA5T(base.q1Z8Sui38C, 0, 0, this.M9tIt2nkJMw(), this.lghItIF15Lk(), this.QuietZone);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void Serialize(FRWriter writer, string prefix, BarcodeBase diff)
        {
            base.Serialize(writer, prefix, diff);
            BarcodeQR eqr = diff as BarcodeQR;
            if ((eqr == null) || (this.ErrorCorrection != eqr.ErrorCorrection))
            {
                writer.WriteValue(prefix + "ErrorCorrection", this.ErrorCorrection);
            }
            if ((eqr == null) || (this.Encoding != eqr.Encoding))
            {
                writer.WriteValue(prefix + "Encoding", this.Encoding);
            }
            if ((eqr == null) || (this.QuietZone != eqr.QuietZone))
            {
                writer.WriteBool(prefix + "QuietZone", this.QuietZone);
            }
        }

        [DefaultValue(0)]
        public QRCodeErrorCorrection ErrorCorrection
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.fKwItguwrrV;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.fKwItguwrrV = value;
        }

        [DefaultValue(0)]
        public QRCodeEncoding Encoding
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.n5sItVZcZ7J;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.n5sItVZcZ7J = value;
        }

        [DefaultValue(true)]
        public bool QuietZone
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.m9CItoJjoM1;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.m9CItoJjoM1 = value;
        }
    }
}

