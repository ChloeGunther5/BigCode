namespace FastReport.Export.Pdf
{
    using aFRGIN0uwB5FJuCt7tk;
    using enu8tGHgMB2vXu6c7dH;
    using FastReport;
    using FastReport.Export;
    using FastReport.Table;
    using FastReport.Utils;
    using kVrw81JMLqt8pm2Fxkd;
    using NAC8wYRCZlGRXucfAi7;
    using OPY2nPJf5U9Ht5vxIXu;
    using rF1qFWfQNmItieLvwir;
    using riwF6PRsJPFgs5e6FOj;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Drawing.Imaging;
    using System.Globalization;
    using System.IO;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Security.Cryptography;
    using System.Text;
    using System.Windows.Forms;
    using T4HIAxTMu6wwkigNytI;
    using UDVCqqf7l4GPQkmaFZk;
    using wAWKxPH7ASu9Z9KibKo;
    using XNihsMTRUkWiRSI1kiy;

    public class PDFExport : ExportBase
    {
        private Dictionary<string, long> Kdi2R2L1Yio;
        private List<long> VhX2RIjjil7;
        private KKWWHnPlWvmYmduUihl LRt2RgO72L6;
        private List<YhMPniT2ZCnq4JAUQCP> O3q2RV6AApV;
        private List<YhMPniT2ZCnq4JAUQCP> unw2RokcT3y;
        private byte[] zbN2RpU8auw = new byte[] { 
            40, 0xbf, 0x4e, 0x5e, 0x4e, 0x75, 0x8a, 0x41, 100, 0, 0x4e, 0x56, 0xff, 250, 1, 8,
            0x2e, 0x2e, 0, 0xb6, 0xd0, 0x68, 0x3e, 0x80, 0x2f, 12, 0xa9, 0xfe, 100, 0x53, 0x69, 0x7a
        };
        private long QVd2RY5Tijm;
        private byte[] AVw2RA8Yw9H;
        private byte[] nwk2Rl4Z8pm;
        private byte[] jtR2Rko7WHL;
        private List<qHZx60RcZXyA71XRQ0Y> QRp2R8M3KAT;
        private StringBuilder wpl2R5jqYKr;
        private float NNK2RnescSD = (1f / (72000f / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X())));
        private string Bji2RXAxb8k = string.Empty;
        private string hMT2RMaG3qF = string.Empty;
        private string X9m2RiXRO3v = string.Empty;
        private string Xvq2RSpqa6V = string.Empty;
        private string V542R7SZ0rD = "FastReport";
        private string li02R4F3NFL = "FastReport.NET";
        private bool Ywc2R1ve2y9 = true;
        private bool UCL2ROD7aAp = true;
        private bool Kk52RvWytiu = false;
        private bool F5O2RNBiPuK = false;
        private bool kh72RLiuy3X = false;
        private bool vke2RTlyQmg = false;
        private bool OlY2Rskpqyx = true;
        private bool U7v2RtZfNme = false;
        private string JYX2RROe9YL = string.Empty;
        private string lIw2RCMKZvE = string.Empty;
        private bool dXS2RjByKyT = true;
        private bool LHC2RECbS7Z = true;
        private bool GPj2RUwTnwx = true;
        private bool jny2R9hpJBN = true;
        private bool qr52RG5rrKO = false;
        private bool qan2R3baUVN = true;
        private bool KYg2RWdLQbv = false;
        private bool FWo2ReS1ydp = true;
        private bool x7Y2RbGalaU = true;
        private bool dOA2Rw4CLf2 = true;
        private string mWX2RhxShQZ;
        private long EFZ2RF7t0Cl;
        private long c2O2RDEAf2k;
        private long UHw2RqKFadV;
        private long ESG2RKB7rB1;
        private long Tno2RaBYoYq;
        private long tbu2Rm3RifD;
        private List<long> XBQ2R0hUTAy;
        private List<long> uAh2RPKmmvo;
        private List<string> yGX2RHJRP09;
        private List<string> YoW2RxrGT1h;
        private List<float> lTg2Rf4shZ1;
        private List<float> uPE2RQVJORj;
        private float iVQ2Rdc4fJc;
        private float R7R2R6e1e9v;
        private float cdQ2RBBd8PG = (96f / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X()));
        private Stream OyV2Ryx2SO4;
        private bool rSl2RuNr0rk = false;
        private int FDq2RrZ8dLy;
        private int VOm2Rc4WfUf = 0x5f;
        private NumberFormatInfo PJO2RJXc5tD;
        private MagnificationFactor aNX2RzVK6r1;
        private int G9l2CZPRowM;
        private float sgj2C2P1l2W;
        private float QXR2CIHnH65;
        private bool nuW2Cgw85ZU;
        private long Hvg2CV5RuEU;
        private long mW52CoitCWr;
        private long lFW2CpyiLb2;
        private PdfAStandard cmt2CYQJCQ0;
        private Graphics xAM2CABP8hT;
        private bool SoL2CloXGJ8;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PDFExport()
        {
            this.FDq2RrZ8dLy = this.VOm2Rc4WfUf;
            this.nuW2Cgw85ZU = false;
            this.cmt2CYQJCQ0 = PdfAStandard.PdfA_2a;
            this.PJO2RJXc5tD = new NumberFormatInfo();
            this.PJO2RJXc5tD.NumberGroupSeparator = string.Empty;
            this.PJO2RJXc5tD.NumberDecimalSeparator = ".";
            this.aNX2RzVK6r1 = MagnificationFactor.ActualSize;
            this.G9l2CZPRowM = 1;
            this.SoL2CloXGJ8 = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float ag32tDedrd7(float  ) => 
            this.iVQ2Rdc4fJc + (  * 0.75f);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aUr2t9p318L(StringBuilder  , TextObject  )
        {
            float num = (( .LineHeight == 0f) ?  .Font.GetHeight() :  .LineHeight) * (this.cdQ2RBBd8PG * 0.75f);
            float num2 = this.BCr2tFO7PXH( .AbsTop) - num;
            float num3 = this.BCr2tFO7PXH( .AbsBottom);
            float num4 = this.ag32tDedrd7( .AbsLeft);
            float num5 = this.ag32tDedrd7( .AbsRight);
            float num6 =  .Border.Width * 0.75f;
            while (num2 > num3)
            {
                this.Cc72t27OixB(num4, num2, num5, num2,  .Border.Color, num6, LineStyle.Solid, null, null,  );
                num2 -= num;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aVs2sraX0eE(float  , float  , float  , float  , Color  , float  , LineStyle  , StringBuilder  )
        {
              = this.VKx2t6N1emZ( ,  );
             .Append(this.nlS2tqZyuQ6((double) (  * 0.75f))).AppendLine(" w").AppendLine("2 J");
             .AppendLine(this.oI12tgMOxmQ( ,  ));
             .Append(this.nlS2tqZyuQ6((double)  )).Append(" ").AppendLine(this.nlS2tqZyuQ6((double)  )).Append(this.nlS2tqZyuQ6((double) (  -  ))).Append(" ").Append(this.nlS2tqZyuQ6((double) (  -  ))).AppendLine(" re").AppendLine("S");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float BCr2tFO7PXH(float  ) => 
            this.R7R2R6e1e9v - (  * 0.75f);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Cc72t27OixB(float  , float  , float  , float  , Color  , float  , LineStyle  , CapSettings  , CapSettings  , StringBuilder  )
        {
            if ((  != 0f) || ((  != LineStyle.Dash) && (  != LineStyle.Dot)))
            {
                  = this.VKx2t6N1emZ( ,  );
                 .Append(this.nlS2tqZyuQ6((double)  )).AppendLine(" w").AppendLine("2 J");
                 .AppendLine(this.oI12tgMOxmQ( ,  ));
                 .Append(this.nlS2tqZyuQ6((double)  )).Append(" ").Append(this.nlS2tqZyuQ6((double)  )).AppendLine(" m").Append(this.nlS2tqZyuQ6((double)  )).Append(" ").Append(this.nlS2tqZyuQ6((double)  )).AppendLine(" l").AppendLine("S");
                if ((  != null) && ( .Style == CapStyle.Arrow))
                {
                     .Append(this.NMt2tIW9Eyp( ,  ,  ,  ,  ,  ));
                }
                if ((  != null) && ( .Style == CapStyle.Arrow))
                {
                     .Append(this.NMt2tIW9Eyp( ,  ,  ,  ,  ,  ));
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cr72tGtsyj8(StringBuilder  , int  , Font  , float  , float  , float  , string  , bool  , bool  )
        {
            if (!this.KYg2RWdLQbv)
            {
                YhMPniT2ZCnq4JAUQCP cnqjauqcp = this.unw2RokcT3y[ ];
                  = (  ? (  * 0.75f) : this.ag32tDedrd7( )) +  ;
                  =   ? (-  * 0.75f) : this.BCr2tFO7PXH( );
                  -= this.Y6P2tfUOMW7( ) * 0.75f;
                string str = cnqjauqcp.mrYg4u03MuV( ,  );
                 .AppendLine("BT");
                 .Append(this.nlS2tqZyuQ6((double)  )).Append(" ").Append(this.nlS2tqZyuQ6((double)  )).AppendLine(" Td");
                 .Append("<").Append(w263TxfTVOCeGs55XTA.h2uIEe0cvPl(str)).AppendLine("> Tj");
                 .AppendLine("ET");
            }
            else
            {
                  = (  ? (  * 0.75f) : this.ag32tDedrd7( )) +  ;
                  =   ? (-  * 0.75f) : this.BCr2tFO7PXH( );
                  -= this.Y6P2tfUOMW7( ) * 0.75f;
                dA3kah2zDOSA6ZAW4TX.hbnESmR0fHig5Ray3qk[] rayqkArray = dA3kah2zDOSA6ZAW4TX.wxvIh7I05NO( ,  );
                for (int i = 0; i < rayqkArray.Length; i++)
                {
                    dA3kah2zDOSA6ZAW4TX.hbnESmR0fHig5Ray3qk rayqk1 = rayqkArray[i];
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cX12twSZ4XD()
        {
            long num = this.iHx2tzvWokD();
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, this.iuo2tcXSuQc(num));
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "<<");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/N 3");
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("FastReport.Export.Pdf.pdfaprofile.icc"))
            {
                byte[] buffer = new byte[stream.Length];
                stream.Read(buffer, 0, (int) stream.Length);
                using (MemoryStream stream2 = new MemoryStream(buffer))
                {
                    this.iKp2RZcdST7(this.OyV2Ryx2SO4, stream2, num, this.FWo2ReS1ydp, this.qr52RG5rrKO, false, true, false);
                }
            }
            this.lFW2CpyiLb2 = this.iHx2tzvWokD();
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, this.iuo2tcXSuQc(this.lFW2CpyiLb2));
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "<<");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Type /OutputIntent");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/S /GTS_PDFA1");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/OutputCondition (sRGB IEC61966-2.1)");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/OutputConditionIdentifier (sRGB IEC61966-2.1)");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Info (sRGB IEC61966-2.1)");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/DestOutputProfile " + this.wVG2tJ8HTN9(num));
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, ">>");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "endobj");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dbD2syjc9xr(int  , Font  , float  , float  , float  , float  , Color  , bool  , StringBuilder  )
        {
            YhMPniT2ZCnq4JAUQCP cnqjauqcp = this.unw2RokcT3y[ ];
              = (  ? (  * 0.75f) : this.ag32tDedrd7( )) +  ;
              =   ? (-  * 0.75f) : this.BCr2tFO7PXH( );
            float num = ((this.NNK2RnescSD *  .Size) * this.cdQ2RBBd8PG) * 0.75f;
            float num2 = (this.Y6P2tfUOMW7( ) * 0.75f) - (cnqjauqcp.NUKg1Aeilkw().T3XgOQfaRLF * num);
            this.Cc72t27OixB( ,   - num2,   + (  * 0.75f),   - num2,  , cnqjauqcp.NUKg1Aeilkw().qHxgOf5kMje * num, LineStyle.Solid, null, null,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dgW2t4Mlfvs()
        {
            this.QVd2RY5Tijm = -64;
            if (this.dXS2RjByKyT)
            {
                this.QVd2RY5Tijm += 4L;
            }
            if (this.LHC2RECbS7Z)
            {
                this.QVd2RY5Tijm += 8L;
            }
            if (this.GPj2RUwTnwx)
            {
                this.QVd2RY5Tijm += 0x10;
            }
            if (this.jny2R9hpJBN)
            {
                this.QVd2RY5Tijm += 0x20;
            }
            if (string.IsNullOrEmpty(this.lIw2RCMKZvE))
            {
                this.lIw2RCMKZvE = this.JYX2RROe9YL;
            }
            byte[] inputBuffer = this.Vlr2t7QbraX(this.lIw2RCMKZvE);
            MD5 md = new MD5CryptoServiceProvider();
            md.Initialize();
            byte[] destinationArray = new byte[0x10];
            md.TransformBlock(inputBuffer, 0, 0x20, inputBuffer, 0);
            md.TransformFinalBlock(inputBuffer, 0, 0);
            Array.Copy(md.Hash, destinationArray, 0x10);
            for (byte i = 1; i <= 50; i = (byte) (i + 1))
            {
                md.Initialize();
                Array.Copy(md.ComputeHash(destinationArray), 0, destinationArray, 0, 0x10);
            }
            KQLkRCfBFX9U1Q24hr2 fbfxuqhr = new KQLkRCfBFX9U1Q24hr2();
            fbfxuqhr.DX9IU1hFO4u(destinationArray);
            byte[] buffer3 = fbfxuqhr.HrZIUOE5GWK(this.Vlr2t7QbraX(this.JYX2RROe9YL));
            byte[] buffer4 = new byte[0x10];
            byte num2 = 1;
            while (num2 <= 0x13)
            {
                byte num3 = 1;
                while (true)
                {
                    if (num3 > 0x10)
                    {
                        fbfxuqhr.DX9IU1hFO4u(buffer4);
                        buffer3 = fbfxuqhr.HrZIUOE5GWK(buffer3);
                        num2 = (byte) (num2 + 1);
                        break;
                    }
                    buffer4[num3 - 1] = (byte) (destinationArray[num3 - 1] ^ num2);
                    num3 = (byte) (num3 + 1);
                }
            }
            this.nwk2Rl4Z8pm = new byte[0x20];
            Array.Copy(buffer3, this.nwk2Rl4Z8pm, 0x20);
            inputBuffer = this.Vlr2t7QbraX(this.JYX2RROe9YL);
            md.Initialize();
            md.TransformBlock(inputBuffer, 0, 0x20, inputBuffer, 0);
            md.TransformBlock(this.nwk2Rl4Z8pm, 0, 0x20, this.nwk2Rl4Z8pm, 0);
            byte[] buffer5 = new byte[] { (byte) this.QVd2RY5Tijm, (byte) (this.QVd2RY5Tijm >> 8), (byte) (this.QVd2RY5Tijm >> 0x10), (byte) (this.QVd2RY5Tijm >> 0x18) };
            md.TransformBlock(buffer5, 0, 4, buffer5, 0);
            byte[] buffer6 = new byte[0x10];
            for (byte j = 1; j <= 0x10; j = (byte) (j + 1))
            {
                buffer6[j - 1] = Convert.ToByte(this.mWX2RhxShQZ[(j * 2) - 2] + this.mWX2RhxShQZ[(j * 2) - 1], 0x10);
            }
            md.TransformBlock(buffer6, 0, 0x10, buffer6, 0);
            md.TransformFinalBlock(buffer5, 0, 0);
            Array.Copy(md.Hash, 0, destinationArray, 0, 0x10);
            for (byte k = 1; k <= 50; k = (byte) (k + 1))
            {
                md.Initialize();
                Array.Copy(md.ComputeHash(destinationArray), 0, destinationArray, 0, 0x10);
            }
            this.AVw2RA8Yw9H = new byte[0x10];
            Array.Copy(destinationArray, 0, this.AVw2RA8Yw9H, 0, 0x10);
            md.Initialize();
            md.TransformBlock(this.zbN2RpU8auw, 0, 0x20, this.zbN2RpU8auw, 0);
            md.TransformBlock(buffer6, 0, 0x10, buffer6, 0);
            md.TransformFinalBlock(buffer6, 0, 0);
            Array.Copy(md.Hash, destinationArray, 0x10);
            buffer3 = new byte[0x10];
            Array.Copy(this.AVw2RA8Yw9H, buffer3, 0x10);
            fbfxuqhr.DX9IU1hFO4u(buffer3);
            destinationArray = fbfxuqhr.HrZIUOE5GWK(destinationArray);
            buffer4 = new byte[0x10];
            byte num6 = 1;
            while (num6 <= 0x13)
            {
                byte num7 = 1;
                while (true)
                {
                    if (num7 > 0x10)
                    {
                        fbfxuqhr.DX9IU1hFO4u(buffer4);
                        destinationArray = fbfxuqhr.HrZIUOE5GWK(destinationArray);
                        num6 = (byte) (num6 + 1);
                        break;
                    }
                    buffer4[num7 - 1] = (byte) (buffer3[num7 - 1] ^ num6);
                    num7 = (byte) (num7 + 1);
                }
            }
            this.jtR2Rko7WHL = new byte[0x20];
            Array.Copy(destinationArray, 0, this.jtR2Rko7WHL, 0, 0x10);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dUr2tVKsfiY(Border  , float  , float  , float  , float  , StringBuilder  )
        {
            if ( .Shadow)
            {
                this.jJL2scV5OYi(this.ag32tDedrd7(  +  ), this.BCr2tFO7PXH(  +  .ShadowWidth),  .ShadowWidth * 0.75f,   * 0.75f, new SolidFill( .ShadowColor),  );
                this.jJL2scV5OYi(this.ag32tDedrd7(  +  .ShadowWidth), this.BCr2tFO7PXH(  +  ), (  -  .ShadowWidth) * 0.75f,  .ShadowWidth * 0.75f, new SolidFill( .ShadowColor),  );
            }
            if ( .Lines != BorderLines.None)
            {
                if (( .Lines == BorderLines.All) && ( .LeftLine.Equals( .RightLine) && ( .TopLine.Equals( .BottomLine) &&  .LeftLine.Equals( .TopLine))))
                {
                    this.aVs2sraX0eE(this.ag32tDedrd7( ), this.BCr2tFO7PXH( ), this.ag32tDedrd7(  +  ), this.BCr2tFO7PXH(  +  ),  .Color,  .Width * 0.75f,  .Style,  );
                    if ( .LeftLine.Style == LineStyle.Double)
                    {
                        this.aVs2sraX0eE(this.ag32tDedrd7(  + 2f), this.BCr2tFO7PXH(  + 2f), this.ag32tDedrd7((  +  ) - 2f), this.BCr2tFO7PXH((  +  ) - 2f),  .Color,  .Width * 0.75f,  .Style,  );
                    }
                }
                else
                {
                    float num = this.ag32tDedrd7( );
                    float num3 = this.ag32tDedrd7(  +  );
                    float num2 = this.BCr2tFO7PXH( ) - 0.1f;
                    float num4 = this.BCr2tFO7PXH(  +  ) + 0.1f;
                    if (( .Lines & BorderLines.Left) > BorderLines.None)
                    {
                        this.Cc72t27OixB(num, num2, num, num4,  .LeftLine.Color,  .LeftLine.Width * 0.75f,  .LeftLine.Style, null, null,  );
                        if ( .LeftLine.Style == LineStyle.Double)
                        {
                            this.Cc72t27OixB(num + 2f, num2, num + 2f, num4,  .LeftLine.Color,  .LeftLine.Width * 0.75f,  .LeftLine.Style, null, null,  );
                        }
                    }
                    if (( .Lines & BorderLines.Right) > BorderLines.None)
                    {
                        this.Cc72t27OixB(num3, num2, num3, num4,  .RightLine.Color,  .RightLine.Width * 0.75f,  .RightLine.Style, null, null,  );
                        if ( .RightLine.Style == LineStyle.Double)
                        {
                            this.Cc72t27OixB(num3 - 2f, num2, num3 - 2f, num4,  .RightLine.Color,  .RightLine.Width * 0.75f,  .RightLine.Style, null, null,  );
                        }
                    }
                    num2 += 0.1f;
                    num4 -= 0.1f;
                    num += 0.1f;
                    num3 -= 0.1f;
                    if (( .Lines & BorderLines.Top) > BorderLines.None)
                    {
                        this.Cc72t27OixB(num, num2, num3, num2,  .TopLine.Color,  .TopLine.Width * 0.75f,  .TopLine.Style, null, null,  );
                        if ( .TopLine.Style == LineStyle.Double)
                        {
                            this.Cc72t27OixB(num, num2 - 2f, num3, num2 - 2f,  .TopLine.Color,  .TopLine.Width * 0.75f,  .TopLine.Style, null, null,  );
                        }
                    }
                    if (( .Lines & BorderLines.Bottom) > BorderLines.None)
                    {
                        this.Cc72t27OixB(num, num4, num3, num4,  .BottomLine.Color,  .BottomLine.Width * 0.75f,  .BottomLine.Style, null, null,  );
                        if ( .BottomLine.Style == LineStyle.Double)
                        {
                            this.Cc72t27OixB(num, num4 + 2f, num3, num4 + 2f,  .BottomLine.Color,  .BottomLine.Width * 0.75f,  .BottomLine.Style, null, null,  );
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void ExportPage(int pageNo)
        {
            using (ReportPage page = base.GetPage(pageNo))
            {
                this.VsD2tTUd8WJ(page);
                ObjectCollection allObjects = page.AllObjects;
                for (int i = 0; i < allObjects.Count; i++)
                {
                    ReportComponentBase base2 = allObjects[i] as ReportComponentBase;
                    if (base2 != null)
                    {
                        base2.Dispose();
                        base2 = null;
                    }
                }
            }
            if ((pageNo % 50) == 0)
            {
                Application.DoEvents();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void F602ts7i33A(ReportPage  , StringBuilder  )
        {
            if ( .Watermark.Image != null)
            {
                using (PictureObject obj2 = new PictureObject())
                {
                    obj2.Left = -this.iVQ2Rdc4fJc / 0.75f;
                    obj2.Top = (- .TopMargin * 2.8357f) / 0.75f;
                    obj2.Width = ( .PaperWidth * 2.8357f) / 0.75f;
                    obj2.Height = ( .PaperHeight * 2.8357f) / 0.75f;
                    obj2.SizeMode = PictureBoxSizeMode.Normal;
                    obj2.Image = new Bitmap((int) obj2.Width, (int) obj2.Height);
                    using (Graphics graphics = Graphics.FromImage(obj2.Image))
                    {
                        graphics.Clear(Color.Transparent);
                         .Watermark.qwX22fd3AV9(new FRPaintEventArgs(graphics, 1f, 1f, base.Report.GraphicCache), new RectangleF(0f, 0f, obj2.Width, obj2.Height), base.Report, true);
                    }
                    obj2.Transparency =  .Watermark.ImageTransparency;
                    obj2.Fill = new SolidFill(Color.Transparent);
                    obj2.FillColor = Color.Transparent;
                    this.Hyu2tl1HUKb(obj2, false, this.VOm2Rc4WfUf,  );
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private StringBuilder f8D2tQ5WLaS(Color  , StringBuilder  )
        {
              = this.sTx2tdnnBbn( ,  );
              = this.z1f2ty0bpX5( ,  );
             .AppendLine(" rg");
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Fgb2t86mISW(KKWWHnPlWvmYmduUihl  )
        {
            long num = ( .or72C7NdcbA == null) ?  .hNS2CnKM2aY : this.iHx2tzvWokD();
            StringBuilder builder = new StringBuilder();
            builder.AppendLine(this.iuo2tcXSuQc(num));
            builder.AppendLine("<<");
            if ( .fug2CkJw6Dh != string.Empty)
            {
                builder.Append("/Title ");
                builder = this.gNp2tmtb1ut( .fug2CkJw6Dh, this.AVw2RA8Yw9H, this.qr52RG5rrKO, num, builder);
                builder.AppendLine();
            }
            if ( .or72C7NdcbA != null)
            {
                builder.Append("/Parent ").AppendLine(this.wVG2tJ8HTN9( .or72C7NdcbA.hNS2CnKM2aY));
            }
            if ( .nZJ2CM0mvoO > 0)
            {
                builder.Append("/Count ").AppendLine( .nZJ2CM0mvoO.ToString());
            }
            if ( .LYq2Ci2AMvD != null)
            {
                builder.Append("/First ").AppendLine(this.wVG2tJ8HTN9( .LYq2Ci2AMvD.hNS2CnKM2aY));
            }
            if ( .Cha2CSeRCF4 != null)
            {
                builder.Append("/Last ").AppendLine(this.wVG2tJ8HTN9( .Cha2CSeRCF4.hNS2CnKM2aY));
            }
            if ( .Gie2C4YU5mw != null)
            {
                builder.Append("/Prev ").AppendLine(this.wVG2tJ8HTN9( .Gie2C4YU5mw.hNS2CnKM2aY));
            }
            if ( .pwZ2C1VtJZa != null)
            {
                builder.Append("/Next ").AppendLine(this.wVG2tJ8HTN9( .pwZ2C1VtJZa.hNS2CnKM2aY));
            }
            if ( .icx2C83CD1q < this.uAh2RPKmmvo.Count)
            {
                builder.Append("/Dest [");
                builder.Append(this.wVG2tJ8HTN9(this.uAh2RPKmmvo[ .icx2C83CD1q]));
                builder.Append(" /XYZ 0 ");
                builder.Append(Math.Round((double) (this.lTg2Rf4shZ1[ .icx2C83CD1q] -  .jQ62C5wvOAs)).ToString());
                builder.Append(" 0]");
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, builder.ToString());
            }
            builder.AppendLine(">>");
            builder.AppendLine("endobj");
            this.NKx2t0RjDx5(this.OyV2Ryx2SO4, builder.ToString());
            if ( .LYq2Ci2AMvD != null)
            {
                this.Fgb2t86mISW( .LYq2Ci2AMvD);
            }
            if ( .pwZ2C1VtJZa != null)
            {
                this.Fgb2t86mISW( .pwZ2C1VtJZa);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Finish()
        {
            this.gML2teskLy4();
            foreach (YhMPniT2ZCnq4JAUQCP cnqjauqcp in this.O3q2RV6AApV)
            {
                cnqjauqcp.Dispose();
            }
            if (this.rSl2RuNr0rk)
            {
                ((MemoryStream) this.OyV2Ryx2SO4).WriteTo(base.Stream);
            }
            this.xAM2CABP8hT.Dispose();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private StringBuilder Fu22tH5eJ6q(string  , StringBuilder  )
        {
            if (!string.IsNullOrEmpty( ))
            {
                 .Append("FEFF");
                foreach (char ch in  )
                {
                     .Append(((int) ch).ToString("X4"));
                }
            }
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fxo2suDJLVF(int  , Font  , float  , float  , float  , float  , Color  , bool  , StringBuilder  )
        {
            YhMPniT2ZCnq4JAUQCP cnqjauqcp = this.unw2RokcT3y[ ];
              = (  ? (  * 0.75f) : this.ag32tDedrd7( )) +  ;
              =   ? (-  * 0.75f) : this.BCr2tFO7PXH( );
            float num = ((this.NNK2RnescSD *  .Size) * this.cdQ2RBBd8PG) * 0.75f;
            float num2 = (this.Y6P2tfUOMW7( ) * 0.75f) - (cnqjauqcp.NUKg1Aeilkw().zXQgOxy6gaM * num);
            this.Cc72t27OixB( ,   - num2,   + (  * 0.75f),   - num2,  , cnqjauqcp.NUKg1Aeilkw().TEBgOHiErtr * num, LineStyle.Solid, null, null,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void g4P2tEH9I1S(BandBase  , StringBuilder  )
        {
            using (TextObject obj2 = new TextObject())
            {
                obj2.Left =  .AbsLeft;
                obj2.Top =  .AbsTop;
                obj2.Width =  .Width;
                obj2.Height =  .Height;
                obj2.Fill =  .Fill;
                obj2.Border =  .Border;
                this.r202tUopEFj(obj2, true,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetFileFilter() => 
            new MyRes("FileFilters").Get("PdfFile");

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gML2teskLy4()
        {
            foreach (YhMPniT2ZCnq4JAUQCP cnqjauqcp in this.O3q2RV6AApV)
            {
                this.LCA2tMDAI3W(cnqjauqcp);
            }
            this.c2O2RDEAf2k = 1L;
            this.XBQ2R0hUTAy[0] = this.OyV2Ryx2SO4.Position;
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, this.iuo2tcXSuQc(this.c2O2RDEAf2k));
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "<<");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Type /Pages");
            this.NKx2t0RjDx5(this.OyV2Ryx2SO4, "/Kids [");
            foreach (long num in this.uAh2RPKmmvo)
            {
                this.NKx2t0RjDx5(this.OyV2Ryx2SO4, this.wVG2tJ8HTN9(num) + " ");
            }
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "]");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Count " + this.uAh2RPKmmvo.Count.ToString());
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, ">>");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "endobj");
            if (this.Ywc2R1ve2y9)
            {
                STnK3mH1fm9VMlEWwCs outline = base.Report.PreparedPages.Outline;
                this.UHw2RqKFadV = this.iHx2tzvWokD();
                this.LRt2RgO72L6 = new KKWWHnPlWvmYmduUihl();
                this.LRt2RgO72L6.hNS2CnKM2aY = this.UHw2RqKFadV;
                this.xSV2tkN90hK(this.LRt2RgO72L6, outline.Xml);
                this.Fgb2t86mISW(this.LRt2RgO72L6);
            }
            if (this.aNX2RzVK6r1 != MagnificationFactor.Default)
            {
                this.p4m2tWWwoOU(this.G9l2CZPRowM, this.aNX2RzVK6r1);
            }
            this.jqM2tvqg810();
            if (this.nuW2Cgw85ZU)
            {
                this.NSG2tb7GfGj();
                this.HoE2th0nolJ();
                this.cX12twSZ4XD();
            }
            this.ESG2RKB7rB1 = this.iHx2tzvWokD();
            StringBuilder builder = new StringBuilder(0x400);
            builder.AppendLine(this.iuo2tcXSuQc(this.ESG2RKB7rB1));
            builder.Append("<<");
            builder.Append("/Title ");
            builder = this.gNp2tmtb1ut(this.Bji2RXAxb8k, this.AVw2RA8Yw9H, this.qr52RG5rrKO, this.ESG2RKB7rB1, builder);
            builder.Append("/Author ");
            builder = this.gNp2tmtb1ut(this.hMT2RMaG3qF, this.AVw2RA8Yw9H, this.qr52RG5rrKO, this.ESG2RKB7rB1, builder);
            builder.Append("/Subject ");
            builder = this.gNp2tmtb1ut(this.X9m2RiXRO3v, this.AVw2RA8Yw9H, this.qr52RG5rrKO, this.ESG2RKB7rB1, builder);
            builder.Append("/Keywords ");
            builder = this.gNp2tmtb1ut(this.Xvq2RSpqa6V, this.AVw2RA8Yw9H, this.qr52RG5rrKO, this.ESG2RKB7rB1, builder);
            builder.Append("/Creator ");
            builder = this.gNp2tmtb1ut(this.V542R7SZ0rD, this.AVw2RA8Yw9H, this.qr52RG5rrKO, this.ESG2RKB7rB1, builder);
            builder.Append("/Producer ");
            builder = this.gNp2tmtb1ut(this.li02R4F3NFL, this.AVw2RA8Yw9H, this.qr52RG5rrKO, this.ESG2RKB7rB1, builder);
            string str = "D:" + DateTime.Now.ToString("yyyyMMddHHmmss");
            if (!this.qr52RG5rrKO)
            {
                builder.AppendLine("/CreationDate (" + str + ")");
                builder.AppendLine("/ModDate (" + str + ")");
            }
            else
            {
                builder.Append("/CreationDate ");
                builder = this.gNp2tmtb1ut(str, this.AVw2RA8Yw9H, this.qr52RG5rrKO, this.ESG2RKB7rB1, builder);
                builder.Append("/ModDate ");
                builder = this.gNp2tmtb1ut(str, this.AVw2RA8Yw9H, this.qr52RG5rrKO, this.ESG2RKB7rB1, builder);
            }
            builder.AppendLine(">>");
            builder.AppendLine("endobj");
            this.NKx2t0RjDx5(this.OyV2Ryx2SO4, builder.ToString());
            this.EFZ2RF7t0Cl = this.iHx2tzvWokD();
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, this.iuo2tcXSuQc(this.EFZ2RF7t0Cl));
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "<<");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Type /Catalog");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Version /1.5");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/MarkInfo << /Marked true >>");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Pages " + this.wVG2tJ8HTN9(this.c2O2RDEAf2k));
            if (this.aNX2RzVK6r1 != MagnificationFactor.Default)
            {
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/OpenAction " + this.wVG2tJ8HTN9(this.tbu2Rm3RifD));
            }
            this.NKx2t0RjDx5(this.OyV2Ryx2SO4, "/PageMode ");
            if (!this.Ywc2R1ve2y9)
            {
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/UseNone");
            }
            else
            {
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/UseOutlines");
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Outlines " + this.wVG2tJ8HTN9(this.UHw2RqKFadV));
            }
            if (this.nuW2Cgw85ZU)
            {
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Metadata " + this.wVG2tJ8HTN9(this.Hvg2CV5RuEU));
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/OutputIntents [ " + this.wVG2tJ8HTN9(this.lFW2CpyiLb2) + " ]");
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/StructTreeRoot " + this.wVG2tJ8HTN9(this.mW52CoitCWr));
            }
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/ViewerPreferences <<");
            if (this.UCL2ROD7aAp && !string.IsNullOrEmpty(this.Bji2RXAxb8k))
            {
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/DisplayDocTitle true");
            }
            if (this.Kk52RvWytiu)
            {
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/HideToolbar true");
            }
            if (this.F5O2RNBiPuK)
            {
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/HideMenubar true");
            }
            if (this.kh72RLiuy3X)
            {
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/HideWindowUI true");
            }
            if (this.vke2RTlyQmg)
            {
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/FitWindow true");
            }
            if (this.OlY2Rskpqyx)
            {
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/CenterWindow true");
            }
            if (!this.U7v2RtZfNme)
            {
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/PrintScaling false");
            }
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, ">>");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, ">>");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "endobj");
            this.Tno2RaBYoYq = this.OyV2Ryx2SO4.Position;
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "xref");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "0 " + (this.XBQ2R0hUTAy.Count + 1).ToString());
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "0000000000 65535 f");
            foreach (long num2 in this.XBQ2R0hUTAy)
            {
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, this.I7s2trfTNrr(num2) + " 00000 n");
            }
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "trailer");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "<<");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Size " + (this.XBQ2R0hUTAy.Count + 1).ToString());
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Root " + this.wVG2tJ8HTN9(this.EFZ2RF7t0Cl));
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Info " + this.wVG2tJ8HTN9(this.ESG2RKB7rB1));
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/ID [<" + this.mWX2RhxShQZ + "><" + this.mWX2RhxShQZ + ">]");
            if (this.qr52RG5rrKO)
            {
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, this.rKB2t1mjItV());
            }
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, ">>");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "startxref");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, this.Tno2RaBYoYq.ToString());
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "%%EOF");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private StringBuilder gNp2tmtb1ut(string  , byte[]  , bool  , long  , StringBuilder  )
        {
            string str =   ? this.oxY2tiDPf3O(this.PUp2ta1SO9U( ),  ,  ) : this.PUp2ta1SO9U( );
             .Append("(");
              = this.tlB2txF8YrB(str,  );
             .Append(")");
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GYu2tRTwu80(TableBase  , bool  , StringBuilder  )
        {
            float num = 0f;
            StringBuilder builder = new StringBuilder(0x400);
            int num2 = 0;
            while (num2 <  .RowCount)
            {
                float num3 = 0f;
                int num4 = 0;
                while (true)
                {
                    if (num4 >=  .ColumnCount)
                    {
                        num +=  .Rows[num2].Height;
                        num2++;
                        break;
                    }
                    if (! .N9128DmGeAF( [num4, num2]))
                    {
                        TableCell cell =  [num4, num2];
                        cell.Left = num3;
                        cell.Top = num;
                        if (! )
                        {
                            this.dUr2tVKsfiY(cell.Border, cell.AbsLeft, cell.AbsTop, cell.Width, cell.Height, builder);
                        }
                        else
                        {
                            Border border = cell.Border.Clone();
                            cell.Border.Lines = BorderLines.None;
                            if (cell != null)
                            {
                                this.r202tUopEFj(cell, false,  );
                            }
                            else
                            {
                                this.Hyu2tl1HUKb(cell, false, this.VOm2Rc4WfUf,  );
                            }
                            cell.Border = border;
                        }
                    }
                    num3 +=  .Columns[num4].Width;
                    num4++;
                }
            }
             .Append(builder);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HoE2th0nolJ()
        {
            ywQFk5Tpnp5C8EroABj bj = new ywQFk5Tpnp5C8EroABj {
                Creator = this.Creator,
                Description = this.Subject,
                Keywords = this.Keywords,
                Title = this.Title,
                Producer = this.Producer
            };
            bj.tdBgvkqsKWJ(DateTime.Now.ToString("yyyy-MM-ddTHH:mm:sszzz"));
            bj.f9Lgvnct64X(this.mWX2RhxShQZ);
            bj.FpJgvix0P57(this.mWX2RhxShQZ);
            switch (this.PdfACompliance)
            {
                case PdfAStandard.PdfA_2b:
                    bj.oTtgv4ilt4r("2");
                    bj.QMbgvvZAiHR("B");
                    break;

                case PdfAStandard.PdfA_3a:
                    bj.oTtgv4ilt4r("3");
                    bj.QMbgvvZAiHR("A");
                    break;

                case PdfAStandard.PdfA_3b:
                    bj.oTtgv4ilt4r("3");
                    bj.QMbgvvZAiHR("B");
                    break;

                default:
                    bj.oTtgv4ilt4r("2");
                    bj.QMbgvvZAiHR("A");
                    break;
            }
            this.Hvg2CV5RuEU = this.iHx2tzvWokD();
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, this.iuo2tcXSuQc(this.Hvg2CV5RuEU));
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "<< /Type /Metadata /Subtype /XML ");
            MemoryStream stream = new MemoryStream();
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, bj.N2MgOcLE89w());
            this.iKp2RZcdST7(this.OyV2Ryx2SO4, stream, this.Hvg2CV5RuEU, false, this.qr52RG5rrKO, false, true, true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hwP2tCV0VOi(ShapeObject  , StringBuilder  )
        {
            switch ( .Shape)
            {
                case (( .Shape == ShapeKind.Rectangle) && (SolidFill _)):
                    this.jJL2scV5OYi(this.ag32tDedrd7( .AbsLeft), this.BCr2tFO7PXH( .AbsTop),  .Width * 0.75f,  .Height * 0.75f,  .Fill,  );
                    this.aVs2sraX0eE(this.ag32tDedrd7( .AbsLeft), this.BCr2tFO7PXH( .AbsTop), this.ag32tDedrd7( .AbsLeft +  .Width), this.BCr2tFO7PXH( .AbsTop +  .Height),  .Border.Color,  .Border.Width * 0.75f,  .Border.Style,  );
                    break;

                case (( .Shape == ShapeKind.Triangle) && (SolidFill _)):
                    this.Kss2sJpV1MR(this.ag32tDedrd7( .AbsLeft), this.BCr2tFO7PXH( .AbsTop),  .Width * 0.75f,  .Height * 0.75f,  .FillColor,  .Border.Color,  .Border.Width * 0.75f,  .Border.Style,  );
                    break;

                case (( .Shape == ShapeKind.Diamond) && (SolidFill _)):
                    this.Oob2sz2VrSg(this.ag32tDedrd7( .AbsLeft), this.BCr2tFO7PXH( .AbsTop),  .Width * 0.75f,  .Height * 0.75f,  .FillColor,  .Border.Color,  .Border.Width * 0.75f,  .Border.Style,  );
                    break;

                case (( .Shape == ShapeKind.Ellipse) && (SolidFill _)):
                    this.jPg2tZLfWda(this.ag32tDedrd7( .AbsLeft), this.BCr2tFO7PXH( .AbsTop),  .Width * 0.75f,  .Height * 0.75f,  .FillColor,  .Border.Color,  .Border.Width * 0.75f,  .Border.Style,  );
                    break;

                default:
                    this.Hyu2tl1HUKb( , true, this.VOm2Rc4WfUf,  );
                    break;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Hyu2tl1HUKb(ReportComponentBase  , bool  , int  , StringBuilder  )
        {
            if (( .Width >= 0.5f) && ( .Height >= 0.5f))
            {
                long num = -1L;
                float scaleX = this.dOA2Rw4CLf2 ? ((float) 4) : ((float) 1);
                Border border =  .Border.Clone();
                 .Border.Lines = BorderLines.None;
                float num3 = ( .Width > this.sgj2C2P1l2W) ? this.sgj2C2P1l2W :  .Width;
                float num4 = ( .Height > this.QXR2CIHnH65) ? this.QXR2CIHnH65 :  .Height;
                float num5 = (num3 == 0f) ? 1f : ( .Width * 0.75f);
                float num6 = (num4 == 0f) ? 1f : ( .Height * 0.75f);
                using (Bitmap bitmap = new Bitmap((int) Math.Round((double) (num3 * scaleX)), (int) Math.Round((double) (num4 * scaleX))))
                {
                    using (Graphics graphics = Graphics.FromImage(bitmap))
                    {
                        graphics.TranslateTransform(- .AbsLeft * scaleX, - .AbsTop * scaleX);
                        graphics.Clear(this.SoL2CloXGJ8 ? Color.Transparent : Color.White);
                         .Draw(new FRPaintEventArgs(graphics, scaleX, scaleX, base.Report.GraphicCache));
                        using (MemoryStream stream = new MemoryStream())
                        {
                            w263TxfTVOCeGs55XTA.TD4IE01O0rT(bitmap, stream,  );
                            int[] numArray = this.lbJ2tYHSvYV(bitmap);
                            string str = this.QZW2tAisqq3(numArray);
                            MemoryStream stream2 = null;
                            if ((this.nJJ2toqk2Pp(str) == -1L) && this.SoL2CloXGJ8)
                            {
                                bool flag = false;
                                if (bitmap.PixelFormat == PixelFormat.Format32bppArgb)
                                {
                                    byte[] buffer = new byte[bitmap.Width * bitmap.Height];
                                    int num7 = 0;
                                    int index = 0;
                                    while (true)
                                    {
                                        if (index >= numArray.Length)
                                        {
                                            if (flag)
                                            {
                                                stream2 = new MemoryStream(buffer) {
                                                    Position = 0L
                                                };
                                            }
                                            break;
                                        }
                                        byte num8 = (byte) (numArray[index] >> 0x18);
                                        if (!flag && (num8 != 0xff))
                                        {
                                            flag = true;
                                        }
                                        buffer[num7++] = num8;
                                        index++;
                                    }
                                }
                            }
                            stream.Position = 0L;
                            num = this.t8O2tpRRSnw(stream, str, bitmap.Width, bitmap.Height, stream2);
                            if (stream2 != null)
                            {
                                stream2.Dispose();
                                stream2 = null;
                            }
                        }
                    }
                }
                StringBuilder builder = new StringBuilder(0x100);
                builder.AppendLine("q");
                if (  is PictureObject)
                {
                    builder = this.sTx2tdnnBbn(Color.FromArgb((byte) ((1f - (  as PictureObject).Transparency) * 255f), Color.Black), builder);
                }
                builder.Append(this.nlS2tqZyuQ6((double) num5)).Append(" 0 0 ");
                builder.Append(this.nlS2tqZyuQ6((double) num6)).Append(" ");
                builder.Append(this.nlS2tqZyuQ6((double) this.ag32tDedrd7( .AbsLeft))).Append(" ");
                builder.Append(this.nlS2tqZyuQ6((double) this.BCr2tFO7PXH( .AbsTop + num4)));
                builder.AppendLine(" cm");
                builder.Append("/Im").Append(num.ToString()).AppendLine(" Do");
                builder.AppendLine("Q");
                 .Append(builder);
                 .Border = border;
                if ( )
                {
                    this.dUr2tVKsfiY( .Border,  .AbsLeft,  .AbsTop, num3, num4,  );
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private StringBuilder I6j2tBVUOxL(Color  , StringBuilder  )
        {
            string item = this.nlS2tqZyuQ6((double) (((float)  .A) / 255f));
            int index = this.YoW2RxrGT1h.IndexOf(item);
            if (index == -1)
            {
                this.YoW2RxrGT1h.Add(item);
                index = this.YoW2RxrGT1h.Count - 1;
            }
            return  .Append("/GS").Append(index.ToString()).AppendLine("F gs");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string I7s2trfTNrr(long  )
        {
            string str =  .ToString();
            return (new string('0', 10 - str.Length) + str);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private long iHx2tzvWokD()
        {
            this.XBQ2R0hUTAy.Add(this.OyV2Ryx2SO4.Position);
            return (long) this.XBQ2R0hUTAy.Count;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void iKp2RZcdST7(Stream  , MemoryStream  , long  , bool  , bool  , bool  , bool  , bool  )
        {
            MemoryStream stream;
            if ( )
            {
                this.NKx2t0RjDx5( , "<<");
            }
            if ( )
            {
                this.NKx2t0RjDx5( , "/Length " +  .Length.ToString());
            }
            if (! )
            {
                stream =  ;
            }
            else
            {
                stream = new MemoryStream();
                w263TxfTVOCeGs55XTA.xaOIE96UaIC( , stream);
                if ( )
                {
                    this.NKx2t0RjDx5(this.OyV2Ryx2SO4, "/Length1 " + stream.Length.ToString());
                }
                else
                {
                    this.NKx2t0RjDx5( , "/Length " + stream.Length.ToString());
                }
                this.NKx2t0RjDx5(this.OyV2Ryx2SO4, "/Filter/FlateDecode");
            }
            if ( )
            {
                this.WXv2tP6VXdB( , ">>");
            }
            else
            {
                this.WXv2tP6VXdB( , "");
            }
            this.WXv2tP6VXdB( , "stream");
            if ( )
            {
                this.Ivt2tSbFK5K(stream,  , this.AVw2RA8Yw9H,  );
            }
            else
            {
                stream.WriteTo( );
            }
             .WriteByte(10);
            this.WXv2tP6VXdB( , "endstream");
            this.WXv2tP6VXdB( , "endobj");
             .Dispose();
              = null;
            if ( )
            {
                stream.Dispose();
                stream = null;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string IPb2t3Qk6h6(int  , float  ) => 
            $" /XYZ 0 {Math.Round((double) (this.lTg2Rf4shZ1[  - 1] + this.uPE2RQVJORj[  - 1])).ToString()} {this.nlS2tqZyuQ6((double)  )}";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ISZ2tNKCiFW(ReportComponentBase  , string  )
        {
            if ((( .Hyperlink.Kind == HyperlinkKind.Bookmark) || (( .Hyperlink.Kind == HyperlinkKind.PageNumber) || ( .Hyperlink.Kind == HyperlinkKind.URL))) && !string.IsNullOrEmpty( .Hyperlink.Value))
            {
                long num = this.iHx2tzvWokD();
                this.wpl2R5jqYKr.AppendLine(this.wVG2tJ8HTN9(num));
                qHZx60RcZXyA71XRQ0Y item = new qHZx60RcZXyA71XRQ0Y {
                    DdyIHp7Bh0e = num,
                    trdIHYk8BvN =  
                };
                this.QRp2R8M3KAT.Add(item);
                switch ( .Hyperlink.Kind)
                {
                    case HyperlinkKind.URL:
                        item.nCDIHAeK0Cf =  .Hyperlink.Value;
                        return;

                    case HyperlinkKind.PageNumber:
                        item.LjJIHlObffe = int.Parse( .Hyperlink.Value) - 1;
                        item.osCIHkKrlIJ = 0;
                        break;

                    case HyperlinkKind.Bookmark:
                    {
                        JQesg60QvXLytjaOOvB.pJpOXi0oS3jcDhloKCT okct = base.Report.PreparedPages.QdnI2hH3xvY().Bdg2QCoqmry( .Hyperlink.Value);
                        if (okct == null)
                        {
                            break;
                        }
                        item.LjJIHlObffe = okct.X1H2QhNiQ06;
                        item.osCIHkKrlIJ = (int) (okct.co72QFtgDbT * 0.75f);
                        return;
                    }
                    default:
                        return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string iuo2tcXSuQc(long  ) => 
             .ToString() + " 0 obj";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Ivt2tSbFK5K(Stream  , Stream  , byte[]  , long  )
        {
            byte[] destinationArray = new byte[0x15];
            Array.Copy( , 0, destinationArray, 0, 0x10);
            destinationArray[0x10] = (byte)  ;
            destinationArray[0x11] = (byte) (  >> 8);
            destinationArray[0x12] = (byte) (  >> 0x10);
            byte[] buffer2 = new byte[0x10];
            Array.Copy(new MD5CryptoServiceProvider().ComputeHash(destinationArray), buffer2, 0x10);
            byte[] buffer = new byte[ .Length];
             .Position = 0L;
             .Read(buffer, 0, (int)  .Length);
            KQLkRCfBFX9U1Q24hr2 fbfxuqhr = new KQLkRCfBFX9U1Q24hr2();
            fbfxuqhr.DX9IU1hFO4u(buffer2);
            byte[] buffer4 = fbfxuqhr.HrZIUOE5GWK(buffer);
             .Write(buffer4, 0, buffer4.Length);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jJL2scV5OYi(float  , float  , float  , float  , FillBase  , StringBuilder  )
        {
            if ((  is SolidFill) && ((  as SolidFill).Color != Color.Transparent))
            {
                  = this.f8D2tQ5WLaS((  as SolidFill).Color,  );
                 .Append(this.nlS2tqZyuQ6((double)  )).Append(" ").Append(this.nlS2tqZyuQ6((double) (  -  ))).Append(" ").Append(this.nlS2tqZyuQ6((double)  )).Append(" ").Append(this.nlS2tqZyuQ6((double)  )).AppendLine(" re");
                 .AppendLine("f");
            }
            else if (  is GlassFill)
            {
                  = this.f8D2tQ5WLaS((  as GlassFill).Color,  );
                 .Append(this.nlS2tqZyuQ6((double)  )).Append(" ").Append(this.nlS2tqZyuQ6((double) (  -  ))).Append(" ").Append(this.nlS2tqZyuQ6((double)  )).Append(" ").Append(this.nlS2tqZyuQ6((double) (  / 2f))).AppendLine(" re");
                 .AppendLine("f");
                Color color = (  as GlassFill).Color;
                color = Color.FromArgb(0xff, (int) Math.Round((double) (color.R + ((0xff - color.R) * (  as GlassFill).Blend))), (int) Math.Round((double) (color.G + ((0xff - color.G) * (  as GlassFill).Blend))), (int) Math.Round((double) (color.B + ((0xff - color.B) * (  as GlassFill).Blend))));
                  = this.f8D2tQ5WLaS(color,  );
                 .Append(this.nlS2tqZyuQ6((double)  )).Append(" ").Append(this.nlS2tqZyuQ6((double) (  - (  / 2f)))).Append(" ").Append(this.nlS2tqZyuQ6((double)  )).Append(" ").Append(this.nlS2tqZyuQ6((double) (  / 2f))).AppendLine(" re");
                 .AppendLine("f");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jjU2t5o8vWI(StringBuilder  , int  , float  , Color  )
        {
            if (!this.KYg2RWdLQbv)
            {
                YhMPniT2ZCnq4JAUQCP cnqjauqcp = this.unw2RokcT3y[ ];
                 .Append(cnqjauqcp.Name).Append(" ").Append(this.nlS2tqZyuQ6((double)  )).AppendLine(" Tf");
                  = this.f8D2tQ5WLaS( ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jPg2tZLfWda(float  , float  , float  , float  , Color  , Color  , float  , LineStyle  , StringBuilder  )
        {
            if (  != Color.Transparent)
            {
                  = this.f8D2tQ5WLaS( ,  );
            }
            if (  != Color.Transparent)
            {
                  = this.VKx2t6N1emZ( ,  );
            }
             .Append(this.nlS2tqZyuQ6((double) (  * 0.75f))).AppendLine(" w");
             .AppendLine(this.oI12tgMOxmQ( ,  ));
            float num =   / 2f;
            float num2 =   / 2f;
             .Append(this.nlS2tqZyuQ6((double) (  +  ))).Append(" ").Append(this.nlS2tqZyuQ6((double) (  - num2))).AppendLine(" m");
             .Append(this.nlS2tqZyuQ6((double) (  +  ))).Append(" ").Append(this.nlS2tqZyuQ6((double) (  - (num2 * 1.552285f)))).Append(" ").Append(this.nlS2tqZyuQ6((double) (  + (num * 1.552285f)))).Append(" ").Append(this.nlS2tqZyuQ6((double) (  -  ))).Append(" ").Append(this.nlS2tqZyuQ6((double) (  + num))).Append(" ").Append(this.nlS2tqZyuQ6((double) (  -  ))).AppendLine(" c");
             .Append(this.nlS2tqZyuQ6((double) (  + (num * 0.4477153f)))).Append(" ").Append(this.nlS2tqZyuQ6((double) (  -  ))).Append(" ").Append(this.nlS2tqZyuQ6((double)  )).Append(" ").Append(this.nlS2tqZyuQ6((double) (  - (num2 * 1.552285f)))).Append(" ").Append(this.nlS2tqZyuQ6((double)  )).Append(" ").Append(this.nlS2tqZyuQ6((double) (  - num2))).AppendLine(" c");
             .Append(this.nlS2tqZyuQ6((double)  )).Append(" ").Append(this.nlS2tqZyuQ6((double) (  - (num2 * 0.4477153f)))).Append(" ").Append(this.nlS2tqZyuQ6((double) (  + (num * 0.4477153f)))).Append(" ").Append(this.nlS2tqZyuQ6((double)  )).Append(" ").Append(this.nlS2tqZyuQ6((double) (  + num))).Append(" ").Append(this.nlS2tqZyuQ6((double)  )).AppendLine(" c");
             .Append(this.nlS2tqZyuQ6((double) (  + (num * 1.552285f)))).Append(" ").Append(this.nlS2tqZyuQ6((double)  )).Append(" ").Append(this.nlS2tqZyuQ6((double) (  +  ))).Append(" ").Append(this.nlS2tqZyuQ6((double) (  - (num2 * 0.4477153f)))).Append(" ").Append(this.nlS2tqZyuQ6((double) (  +  ))).Append(" ").Append(this.nlS2tqZyuQ6((double) (  - num2))).AppendLine(" c");
            if (  == Color.Transparent)
            {
                 .AppendLine("S");
            }
            else
            {
                 .AppendLine("B");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool jPQ2tuHwk7s(Font  , Font  ) => 
            ( .Name ==  .Name) &&  .Style.Equals( .Style);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jqM2tvqg810()
        {
            foreach (qHZx60RcZXyA71XRQ0Y yaxrqy in this.QRp2R8M3KAT)
            {
                this.XBQ2R0hUTAy[((int) yaxrqy.DdyIHp7Bh0e) - 1] = this.OyV2Ryx2SO4.Position;
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, this.iuo2tcXSuQc(yaxrqy.DdyIHp7Bh0e));
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "<<");
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Type /Annot");
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Subtype /Link");
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Rect [" + yaxrqy.trdIHYk8BvN + "]");
                if (string.IsNullOrEmpty(yaxrqy.nCDIHAeK0Cf))
                {
                    this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Border [16 16 0]");
                    this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Dest [" + this.uAh2RPKmmvo[yaxrqy.LjJIHlObffe].ToString() + " 0 R /XYZ null " + (((int) this.lTg2Rf4shZ1[yaxrqy.LjJIHlObffe]) - yaxrqy.osCIHkKrlIJ).ToString() + " null]");
                }
                else
                {
                    this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/BS << /W 0 >>");
                    this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/A <<");
                    this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/URI (" + yaxrqy.nCDIHAeK0Cf + ")");
                    this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Type /Action");
                    this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/S /URI");
                    this.WXv2tP6VXdB(this.OyV2Ryx2SO4, ">>");
                }
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, ">>");
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "endobj");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int JXD2tnVx1AE(Font  )
        {
            if (this.KYg2RWdLQbv)
            {
                return 0;
            }
            int num = 0;
            while ((num < this.unw2RokcT3y.Count) && !this.jPQ2tuHwk7s( , this.unw2RokcT3y[num].g5gg156PXIF()))
            {
                num++;
            }
            if (num < this.unw2RokcT3y.Count)
            {
                return num;
            }
            this.unw2RokcT3y.Add(this.WDj2tXDo3A2( ));
            return (this.unw2RokcT3y.Count - 1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Kss2sJpV1MR(float  , float  , float  , float  , Color  , Color  , float  , LineStyle  , StringBuilder  )
        {
            if (  != Color.Transparent)
            {
                  = this.f8D2tQ5WLaS( ,  );
            }
            if (  != Color.Transparent)
            {
                  = this.VKx2t6N1emZ( ,  );
            }
             .Append(this.nlS2tqZyuQ6((double) (  * 0.75f))).AppendLine(" w").AppendLine("1 J");
             .AppendLine(this.oI12tgMOxmQ( ,  ));
             .Append(this.nlS2tqZyuQ6((double) (  + (  / 2f)))).Append(" ").Append(this.nlS2tqZyuQ6((double)  )).Append(" m ").Append(this.nlS2tqZyuQ6((double) (  +  ))).Append(" ").Append(this.nlS2tqZyuQ6((double) (  -  ))).Append(" l ").Append(this.nlS2tqZyuQ6((double)  )).Append(" ").Append(this.nlS2tqZyuQ6((double) (  -  ))).Append(" l ").Append(this.nlS2tqZyuQ6((double) (  + (  / 2f)))).Append(" ").Append(this.nlS2tqZyuQ6((double)  )).AppendLine(" l");
            if (  == Color.Transparent)
            {
                 .AppendLine("S");
            }
            else
            {
                 .AppendLine("B");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int[] lbJ2tYHSvYV(Bitmap  )
        {
            int length =  .Width *  .Height;
            int[] destination = new int[length];
            BitmapData bitmapdata =  .LockBits(new Rectangle(0, 0,  .Width,  .Height), ImageLockMode.ReadOnly,  .PixelFormat);
            Marshal.Copy(bitmapdata.Scan0, destination, 0, length);
             .UnlockBits(bitmapdata);
            return destination;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LCA2tMDAI3W(YhMPniT2ZCnq4JAUQCP  )
        {
            long num = 0L;
            string str =  .ouvg4rmMtGq();
            if (this.qan2R3baUVN)
            {
                num = this.iHx2tzvWokD();
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, this.iuo2tcXSuQc(num));
                byte[] buffer =  .DUQg4yAdcxg();
                MemoryStream stream = new MemoryStream();
                stream.Write(buffer, 0, buffer.Length);
                this.iKp2RZcdST7(this.OyV2Ryx2SO4, stream, num, this.FWo2ReS1ydp, this.qr52RG5rrKO, true, true, false);
            }
            long num2 = this.iHx2tzvWokD();
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, this.iuo2tcXSuQc(num2));
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "<<");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Type /FontDescriptor");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/FontName /" + str);
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Flags 32");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/FontBBox [" +  .NUKg1Aeilkw().VPNgOhJ9O1r.gFog1z1FVPf.ToString() + " " +  .NUKg1Aeilkw().VPNgOhJ9O1r.XtRgOIOMcfY.ToString() + " " +  .NUKg1Aeilkw().VPNgOhJ9O1r.eEKgO2g2UGa.ToString() + " " +  .NUKg1Aeilkw().VPNgOhJ9O1r.TEngOZWsk0e.ToString() + " ]");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/ItalicAngle " +  .NUKg1Aeilkw().R3GgO9rfaHL.ToString());
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Ascent " +  .NUKg1Aeilkw().A0egO3TSIw3.ToString());
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Descent " +  .NUKg1Aeilkw().H6ggOWpfnvu.ToString());
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Leading " +  .NUKg1Aeilkw().odMgOsGLgvk.Sq1gOAm0QSA.ToString());
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/CapHeight " +  .NUKg1Aeilkw().odMgOsGLgvk.JlpgOo3vTyw.ToString());
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/StemV " + (50.0 + Math.Round(Math.Sqrt((double) ( .NUKg1Aeilkw().odMgOsGLgvk.gSVgO5r9o59 / 0x41)))).ToString());
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/AvgWidth " +  .NUKg1Aeilkw().odMgOsGLgvk.JpkgOkO1ehR.ToString());
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/MxWidth " +  .NUKg1Aeilkw().odMgOsGLgvk.X1EgO8eHWBT.ToString());
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/MissingWidth " +  .NUKg1Aeilkw().odMgOsGLgvk.JpkgOkO1ehR.ToString());
            if (this.qan2R3baUVN)
            {
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/FontFile2 " + this.wVG2tJ8HTN9(num));
            }
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, ">>");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "endobj");
            long num3 = this.iHx2tzvWokD();
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, this.iuo2tcXSuQc(num3));
            StringBuilder builder = new StringBuilder(0x800);
            builder.AppendLine("/CIDInit /ProcSet findresource begin");
            builder.AppendLine("12 dict begin");
            builder.AppendLine("begincmap");
            builder.AppendLine("/CIDSystemInfo");
            builder.AppendLine("<< /Registry (Adobe)");
            builder.AppendLine("/Ordering (UCS)");
            builder.AppendLine("/Ordering (Identity)");
            builder.AppendLine("/Supplement 0");
            builder.AppendLine(">> def");
            builder.Append("/CMapName /").Append( .ouvg4rmMtGq().Replace(',', '+')).AppendLine(" def");
            builder.AppendLine("/CMapType 2 def");
            builder.AppendLine("1 begincodespacerange");
            builder.AppendLine("<0000> <FFFF>");
            builder.AppendLine("endcodespacerange");
            builder.Append( .iGng1VBPNgo().Count.ToString()).AppendLine(" beginbfchar");
            for (int i = 0; i <  .iGng1VBPNgo().Count; i++)
            {
                ushort num22 =  .iGng1VBPNgo()[i];
                ushort num23 =  .BEMg1pwLfw6()[i];
                builder.Append("<").Append(num22.ToString("X4")).Append("> <").Append(num23.ToString("X4")).AppendLine(">");
            }
            builder.AppendLine("endbfchar");
            builder.AppendLine("endcmap");
            builder.AppendLine("CMapName currentdict /CMap defineresource pop");
            builder.AppendLine("end");
            builder.AppendLine("end");
            MemoryStream stream2 = new MemoryStream();
            this.NKx2t0RjDx5(stream2, builder.ToString());
            this.iKp2RZcdST7(this.OyV2Ryx2SO4, stream2, num3, this.FWo2ReS1ydp, this.qr52RG5rrKO, true, true, false);
            long num5 = this.iHx2tzvWokD();
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, this.iuo2tcXSuQc(num5));
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "<<");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Registry (Adobe) /Ordering (Identity) /Supplement 0");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, ">>");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "endobj");
            long num6 = this.iHx2tzvWokD();
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, this.iuo2tcXSuQc(num6));
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "<<");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Type /Font");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Subtype /CIDFontType2");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/BaseFont /" + str);
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/CIDToGIDMap /Identity");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/CIDSystemInfo " + this.wVG2tJ8HTN9(num5));
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/FontDescriptor " + this.wVG2tJ8HTN9(num2));
            this.NKx2t0RjDx5(this.OyV2Ryx2SO4, "/W [ ");
            for (int j = 0; j <  .iGng1VBPNgo().Count; j++)
            {
                this.NKx2t0RjDx5(this.OyV2Ryx2SO4,  .iGng1VBPNgo()[j].ToString() + " [" +  .B8Cg1I6Whjj()[j].ToString() + "] ");
            }
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "]");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, ">>");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "endobj");
            this.XBQ2R0hUTAy[(int) ( .KIrg1X6EmS9() - 1L)] = this.OyV2Ryx2SO4.Position;
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, this.iuo2tcXSuQc( .KIrg1X6EmS9()));
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "<<");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Type /Font");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Subtype /Type0");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/BaseFont /" + str);
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Encoding /Identity-H");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/DescendantFonts [" + this.wVG2tJ8HTN9(num6) + "]");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/ToUnicode " + this.wVG2tJ8HTN9(num3));
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, ">>");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "endobj");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private long nJJ2toqk2Pp(string  )
        {
            long num = -1L;
            return (!this.Kdi2R2L1Yio.TryGetValue( , out num) ? -1L : num);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NKx2t0RjDx5(Stream  , string  )
        {
             .Write(w263TxfTVOCeGs55XTA.iYFIEhsUd9v( ), 0,  .Length);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string nlS2tqZyuQ6(double  ) => 
            Convert.ToString(Math.Round( , 2), this.PJO2RJXc5tD);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string NMt2tIW9Eyp(CapSettings  , float  , float  , float  , float  , float  )
        {
            float num6;
            float num7;
            float num8;
            float num9;
            float num10;
            float num11;
            float num12 = ( .Width *  ) * 0.75f;
            float num13 = ( .Height *  ) * 0.75f;
            if (Math.Abs((float) (  -  )) <= 0f)
            {
                num6 =  ;
                num7 =   - num13;
                if (((num7 >  ) && (num7 >  )) || ((num7 <  ) && (num7 <  )))
                {
                    num7 =   + num13;
                }
                num8 = num6 - num12;
                num9 = num7;
                num10 = num6 + num12;
                num11 = num7;
            }
            else
            {
                float num = (  -  ) / (  -  );
                float num2 = ((float) Math.Pow((double) num, 2.0)) + 1f;
                float num3 = 2f * ((num * ((((  *  ) - (  *  )) / (  -  )) -  )) -  );
                float num4 = (((((float) Math.Pow((double)  , 2.0)) + ((float) Math.Pow((double)  , 2.0))) - ((float) Math.Pow((double) num13, 2.0))) + ((float) Math.Pow((double) (((  *  ) - (  *  )) / (  -  )), 2.0))) - (((2f *  ) * ((  *  ) - (  *  ))) / (  -  ));
                float num5 = ((float) Math.Pow((double) num3, 2.0)) - ((4f * num2) * num4);
                num6 = (-num3 + ((float) Math.Sqrt((double) num5))) / (2f * num2);
                if (((num6 >  ) && (num6 >  )) || ((num6 <  ) && (num6 <  )))
                {
                    num6 = (-num3 - ((float) Math.Sqrt((double) num5))) / (2f * num2);
                }
                num7 = (num6 * num) + (((  *  ) - (  *  )) / (  -  ));
                if (  !=  )
                {
                    num8 = num6 + (num12 * ((float) Math.Sin(Math.Atan((double) num))));
                    num9 = num7 - (num12 * ((float) Math.Cos(Math.Atan((double) num))));
                    num10 = num6 - (num12 * ((float) Math.Sin(Math.Atan((double) num))));
                    num11 = num7 + (num12 * ((float) Math.Cos(Math.Atan((double) num))));
                }
                else
                {
                    num8 = num6;
                    num9 = num7 - num12;
                    num10 = num6;
                    num11 = num7 + num12;
                }
            }
            StringBuilder builder = new StringBuilder(0x40);
            builder.AppendLine("2 J").AppendLine("[] 0 d").Append(this.nlS2tqZyuQ6((double) num8)).Append(" ").Append(this.nlS2tqZyuQ6((double) num9)).AppendLine(" m").Append(this.nlS2tqZyuQ6((double)  )).Append(" ").Append(this.nlS2tqZyuQ6((double)  )).AppendLine(" l").Append(this.nlS2tqZyuQ6((double) num10)).Append(" ").Append(this.nlS2tqZyuQ6((double) num11)).AppendLine(" l").AppendLine("S");
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NSG2tb7GfGj()
        {
            long num = this.iHx2tzvWokD();
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, this.iuo2tcXSuQc(num));
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "<<\n/Footnote /Note\n/Endnote /Note\n/Textbox /Sect\n/Header /Sect\n/Footer /Sect\n/InlineShape /Sect\n/Annotation /Sect\n/Artifact /Sect\n/Workbook /Document\n/Worksheet /Part\n/Macrosheet /Part\n/Chartsheet /Part\n/Dialogsheet /Part\n/Slide /Part\n/Chart /Sect\n/Diagram /Figure\n>>\nendobj");
            this.mW52CoitCWr = this.iHx2tzvWokD();
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, this.iuo2tcXSuQc(this.mW52CoitCWr));
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "<<\n/Type /StructTreeRoot");
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/RoleMap " + this.wVG2tJ8HTN9(num));
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, ">>\nendobj");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string oI12tgMOxmQ(LineStyle  , float  )
        {
            if (  == LineStyle.Solid)
            {
                return "[] 0 d";
            }
            string str = this.nlS2tqZyuQ6((double) (  * 2f)) + " ";
            string str2 = this.nlS2tqZyuQ6((double) (  * 0.05f)) + " ";
            StringBuilder builder = new StringBuilder(0x40);
            switch ( )
            {
                case LineStyle.Dash:
                    builder.Append(str);
                    break;

                case LineStyle.Dot:
                    builder.Append(str2).Append(str);
                    break;

                case LineStyle.DashDot:
                    builder.Append(str).Append(str).Append(str2).Append(str);
                    break;

                case LineStyle.DashDotDot:
                    builder.Append(str).Append(str).Append(str2).Append(str).Append(str2).Append(str);
                    break;

                default:
                    break;
            }
            return $"[{builder.ToString()}] 0 d";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Oob2sz2VrSg(float  , float  , float  , float  , Color  , Color  , float  , LineStyle  , StringBuilder  )
        {
            if (  != Color.Transparent)
            {
                  = this.f8D2tQ5WLaS( ,  );
            }
            if (  != Color.Transparent)
            {
                  = this.VKx2t6N1emZ( ,  );
            }
             .Append(this.nlS2tqZyuQ6((double) (  * 0.75f))).AppendLine(" w").AppendLine("1 J");
             .AppendLine(this.oI12tgMOxmQ( ,  ));
             .Append(this.nlS2tqZyuQ6((double) (  + (  / 2f)))).Append(" ").Append(this.nlS2tqZyuQ6((double)  )).Append(" m ").Append(this.nlS2tqZyuQ6((double) (  +  ))).Append(" ").Append(this.nlS2tqZyuQ6((double) (  - (  / 2f)))).Append(" l ").Append(this.nlS2tqZyuQ6((double) (  + (  / 2f)))).Append(" ").Append(this.nlS2tqZyuQ6((double) (  -  ))).Append(" l ").Append(this.nlS2tqZyuQ6((double)  )).Append(" ").Append(this.nlS2tqZyuQ6((double) (  - (  / 2f)))).Append(" l ").Append(this.nlS2tqZyuQ6((double) (  + (  / 2f)))).Append(" ").Append(this.nlS2tqZyuQ6((double)  )).AppendLine(" l");
            if (  == Color.Transparent)
            {
                 .AppendLine("S");
            }
            else
            {
                 .AppendLine("B");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string oxY2tiDPf3O(string  , byte[]  , long  )
        {
            byte[] destinationArray = new byte[0x15];
            Array.Copy( , 0, destinationArray, 0, 0x10);
            destinationArray[0x10] = (byte)  ;
            destinationArray[0x11] = (byte) (  >> 8);
            destinationArray[0x12] = (byte) (  >> 0x10);
            byte[] buffer2 = new byte[0x10];
            Array.Copy(new MD5CryptoServiceProvider().ComputeHash(destinationArray), buffer2, 0x10);
            KQLkRCfBFX9U1Q24hr2 fbfxuqhr = new KQLkRCfBFX9U1Q24hr2();
            fbfxuqhr.DX9IU1hFO4u(buffer2);
            return w263TxfTVOCeGs55XTA.avUIEDjAR9o(fbfxuqhr.HrZIUOE5GWK(w263TxfTVOCeGs55XTA.iYFIEhsUd9v( )));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void p4m2tWWwoOU(int  , MagnificationFactor  )
        {
            if (  != MagnificationFactor.Default)
            {
                string str = "";
                this.tbu2Rm3RifD = this.iHx2tzvWokD();
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, this.iuo2tcXSuQc(this.tbu2Rm3RifD));
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "<<");
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/S /GoTo");
                switch ( )
                {
                    case MagnificationFactor.ActualSize:
                        str = this.IPb2t3Qk6h6( , 1f);
                        break;

                    case MagnificationFactor.FitPage:
                        str = " /Fit";
                        break;

                    case MagnificationFactor.FitWidth:
                        str = " /FitH 0";
                        break;

                    case MagnificationFactor.Percent_10:
                        str = this.IPb2t3Qk6h6( , 0.1f);
                        break;

                    case MagnificationFactor.Percent_25:
                        str = this.IPb2t3Qk6h6( , 0.25f);
                        break;

                    case MagnificationFactor.Percent_50:
                        str = this.IPb2t3Qk6h6( , 0.5f);
                        break;

                    case MagnificationFactor.Percent_75:
                        str = this.IPb2t3Qk6h6( , 0.75f);
                        break;

                    case MagnificationFactor.Percent_100:
                        str = this.IPb2t3Qk6h6( , 1f);
                        break;

                    case MagnificationFactor.Percent_125:
                        str = this.IPb2t3Qk6h6( , 1.25f);
                        break;

                    case MagnificationFactor.Percent_150:
                        str = this.IPb2t3Qk6h6( , 1.5f);
                        break;

                    case MagnificationFactor.Percent_200:
                        str = this.IPb2t3Qk6h6( , 2f);
                        break;

                    case MagnificationFactor.Percent_400:
                        str = this.IPb2t3Qk6h6( , 4f);
                        break;

                    case MagnificationFactor.Percent_800:
                        str = this.IPb2t3Qk6h6( , 8f);
                        break;

                    default:
                        break;
                }
                string str2 = this.wVG2tJ8HTN9(this.uAh2RPKmmvo[  - 1]);
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, $"/D [{str2}{str}]");
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, ">>");
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "endobj");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string PUp2ta1SO9U(string  )
        {
            StringBuilder builder = new StringBuilder(( .Length * 2) + 2);
            builder.Append('\x00fe').Append('\x00ff');
            foreach (char ch in  )
            {
                builder.Append(ch >> 8).Append((char) (ch & '\x00ff'));
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qho2ttYI5hb(ReportPage  , StringBuilder  )
        {
            if (!string.IsNullOrEmpty( .Watermark.Text))
            {
                using (TextObject obj2 = new TextObject())
                {
                    obj2.HorzAlign = HorzAlign.Center;
                    obj2.VertAlign = VertAlign.Center;
                    obj2.Left = -this.iVQ2Rdc4fJc / 0.75f;
                    obj2.Top = (- .TopMargin * 2.8357f) / 0.75f;
                    obj2.Width = ( .PaperWidth * 2.8357f) / 0.75f;
                    obj2.Height = ( .PaperHeight * 2.8357f) / 0.75f;
                    obj2.Text =  .Watermark.Text;
                    obj2.TextFill =  .Watermark.TextFill;
                    if ( .Watermark.TextRotation == WatermarkTextRotation.Vertical)
                    {
                        obj2.Angle = 270;
                    }
                    else if ( .Watermark.TextRotation == WatermarkTextRotation.ForwardDiagonal)
                    {
                        obj2.Angle = 360 - ((int) (Math.Atan((double) (obj2.Height / obj2.Width)) * 57.295779513082323));
                    }
                    else if ( .Watermark.TextRotation == WatermarkTextRotation.BackwardDiagonal)
                    {
                        obj2.Angle = (int) (Math.Atan((double) (obj2.Height / obj2.Width)) * 57.295779513082323);
                    }
                    obj2.Font =  .Watermark.Font;
                    if ( .Watermark.TextFill is SolidFill)
                    {
                        obj2.TextColor = ( .Watermark.TextFill as SolidFill).Color;
                    }
                    obj2.Fill = new SolidFill(Color.Transparent);
                    obj2.FillColor = Color.Transparent;
                    this.r202tUopEFj(obj2, false,  );
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string QZW2tAisqq3(int[]  )
        {
            Random random = new Random(0x25e9);
            long num = 0L;
            for (int i = 0; i < 100; i++)
            {
                num +=  [random.Next() %  .Length] * random.Next();
            }
            return Math.Abs(num).ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void r202tUopEFj(TextObject  , bool  , StringBuilder  )
        {
            this.nlS2tqZyuQ6((double) ( .Width * 0.75f));
            this.nlS2tqZyuQ6((double) ( .Height * 0.75f));
            this.ISZ2tNKCiFW( , this.nlS2tqZyuQ6((double) this.ag32tDedrd7( .AbsLeft)) + " " + this.nlS2tqZyuQ6((double) this.BCr2tFO7PXH( .AbsTop +  .Height)) + " " + this.nlS2tqZyuQ6((double) this.ag32tDedrd7( .AbsLeft +  .Width)) + " " + this.nlS2tqZyuQ6((double) this.BCr2tFO7PXH( .AbsTop)));
            StringBuilder builder = new StringBuilder(0x100);
            builder.AppendLine("q");
            builder.Append(this.nlS2tqZyuQ6((double) this.ag32tDedrd7( .AbsLeft))).Append(" ");
            builder.Append(this.nlS2tqZyuQ6((double) this.BCr2tFO7PXH( .AbsTop +  .Height))).Append(" ");
            builder.Append(this.nlS2tqZyuQ6((double) ( .Width * 0.75f))).Append(" ");
            builder.Append(this.nlS2tqZyuQ6((double) ( .Height * 0.75f))).AppendLine(" re");
            builder.AppendLine("W").AppendLine("n");
            if (( .Fill is SolidFill) || (( .Fill is GlassFill) && !( .Fill as GlassFill).Hatch))
            {
                this.jJL2scV5OYi(this.ag32tDedrd7( .AbsLeft), this.BCr2tFO7PXH( .AbsTop),  .Width * 0.75f,  .Height * 0.75f,  .Fill, builder);
            }
            else if (( .Width > 0f) && ( .Height > 0f))
            {
                using (PictureObject obj2 = new PictureObject())
                {
                    obj2.Left =  .AbsLeft;
                    obj2.Top =  .AbsTop;
                    obj2.Width =  .Width;
                    obj2.Height =  .Height;
                    obj2.Image = new Bitmap((int) obj2.Width, (int) obj2.Height);
                    using (Graphics graphics = Graphics.FromImage(obj2.Image))
                    {
                        graphics.Clear(Color.Transparent);
                        graphics.TranslateTransform(- .AbsLeft, - .AbsTop);
                        BorderLines lines =  .Border.Lines;
                         .Border.Lines = BorderLines.None;
                        string text =  .Text;
                         .Text = string.Empty;
                         .Draw(new FRPaintEventArgs(graphics, 1f, 1f, base.Report.GraphicCache));
                         .Text = text;
                         .Border.Lines = lines;
                    }
                    this.Hyu2tl1HUKb(obj2, false, this.VOm2Rc4WfUf,  );
                }
            }
            if ( .Underlines)
            {
                this.aUr2t9p318L(builder,  );
            }
            if (!string.IsNullOrEmpty( .Text))
            {
                int num = this.JXD2tnVx1AE( .Font);
                if (! .HtmlTags)
                {
                    this.jjU2t5o8vWI(builder, num,  .Font.Size,  .TextColor);
                }
                using (Font font = new Font( .Font.Name,  .Font.Size * this.cdQ2RBBd8PG,  .Font.Style))
                {
                    RectangleF ef = new RectangleF( .AbsLeft +  .Padding.Left,  .AbsTop +  .Padding.Top,  .Width -  .Padding.Horizontal,  .Height -  .Padding.Vertical);
                    bool flag = ( .Angle != 0) || !( .FontWidthRatio == 1f);
                    if (flag)
                    {
                        ef.X = -ef.Width / 2f;
                        ef.Y = -ef.Height / 2f;
                        float num2 = (float) (((360 -  .Angle) * 3.1415926535897931) / 180.0);
                        float num3 = (float) Math.Sin((double) num2);
                        float num4 = (float) Math.Cos((double) num2);
                        float num5 = this.ag32tDedrd7( .AbsLeft + ( .Width / 2f));
                        float num6 = this.BCr2tFO7PXH( .AbsTop + ( .Height / 2f));
                        builder.Append(this.nlS2tqZyuQ6((double) num4)).Append(" ").Append(this.nlS2tqZyuQ6((double) num3)).Append(" ").Append(this.nlS2tqZyuQ6((double) -num3)).Append(" ").Append(this.nlS2tqZyuQ6((double) num4)).Append(" ").Append(this.nlS2tqZyuQ6((double) num5)).Append(" ").Append(this.nlS2tqZyuQ6((double) num6)).AppendLine(" cm");
                        if ( .FontWidthRatio != 1f)
                        {
                            builder.Append(this.nlS2tqZyuQ6((double)  .FontWidthRatio)).AppendLine(" 0 0 1 0 0 cm");
                        }
                    }
                    WVkqXOJp4YCsooDZ2vT vt = new WVkqXOJp4YCsooDZ2vT( .Text, this.xAM2CABP8hT, font, base.Report.GraphicCache.GetBrush( .TextColor), null, ef,  .AaB2ZuNyGyK(base.Report.GraphicCache, 0),  .HorzAlign,  .VertAlign,  .LineHeight,  .Angle,  .FontWidthRatio,  .ForceJustify,  .Wysiwyg,  .HtmlTags, true);
                    float num7 = font.Height * 0.1f;
                    if ( .RightToLeft)
                    {
                        num7 = -num7;
                    }
                    if ( .HorzAlign == HorzAlign.Center)
                    {
                        num7 = 0f;
                    }
                    foreach (WVkqXOJp4YCsooDZ2vT.dtkchDJUM11tCf3B7rl cfbrl in vt.t1UIOWMdg0m())
                    {
                        foreach (WVkqXOJp4YCsooDZ2vT.KNkMvwJimxeAYxX9FAE xxfae in cfbrl.CGoIvUVYxv1())
                        {
                            foreach (RectangleF ef2 in xxfae.Underlines)
                            {
                                this.dbD2syjc9xr(num, font, ef2.Left, ef2.Top, ef2.Width, num7,  .TextColor, flag, builder);
                            }
                            foreach (RectangleF ef3 in xxfae.dPYINIWebEA())
                            {
                                this.fxo2suDJLVF(num, font, ef3.Left, ef3.Top, ef3.Width, num7,  .TextColor, flag, builder);
                            }
                            foreach (WVkqXOJp4YCsooDZ2vT.HaRnGyJXiC35KvvhNjd njd in xxfae.Fo8IvPBmYi0())
                            {
                                if (!vt.HtmlTags)
                                {
                                    this.cr72tGtsyj8(builder, num, font, njd.Left, njd.Top, num7, njd.Text,  .RightToLeft, flag);
                                    continue;
                                }
                                foreach (WVkqXOJp4YCsooDZ2vT.zlXyTUJE5d6ThKkfWU4 fwu in njd.KcPINNNQDNd())
                                {
                                    using (Font font2 = fwu.HQmINFYrFeM())
                                    {
                                        num = this.JXD2tnVx1AE(font2);
                                        this.jjU2t5o8vWI(builder, num, font2.Size / this.cdQ2RBBd8PG, fwu.Style.Color);
                                        this.cr72tGtsyj8(builder, num, font2, fwu.Left, fwu.Top, num7, fwu.Text,  .RightToLeft, flag);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            builder.AppendLine("Q");
            if ( )
            {
                this.dUr2tVKsfiY( .Border,  .AbsLeft,  .AbsTop,  .Width,  .Height, builder);
            }
             .Append(builder);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string rKB2t1mjItV()
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("/Encrypt <<");
            builder.AppendLine("/Filter /Standard");
            builder.AppendLine("/V 2");
            builder.AppendLine("/R 3");
            builder.AppendLine("/Length 128");
            builder.AppendLine("/P " + this.QVd2RY5Tijm.ToString());
            builder.AppendLine("/O (");
            builder = this.tlB2txF8YrB(w263TxfTVOCeGs55XTA.avUIEDjAR9o(this.nwk2Rl4Z8pm), builder);
            builder.Append(")");
            builder.AppendLine("/U (");
            builder = this.tlB2txF8YrB(w263TxfTVOCeGs55XTA.avUIEDjAR9o(this.jtR2Rko7WHL), builder);
            builder.Append(")");
            builder.AppendLine(">>");
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            base.Serialize(writer);
            writer.WriteBool("PdfA", this.PdfA);
            writer.WriteBool("Compressed", this.Compressed);
            writer.WriteBool("Background", this.Background);
            writer.WriteBool("EmbeddingFonts", this.EmbeddingFonts);
            writer.WriteBool("TextInCurves", this.TextInCurves);
            writer.WriteBool("PrintOptimized", this.PrintOptimized);
            writer.WriteValue("PdfACompliance", this.PdfACompliance);
            writer.WriteStr("Title", this.Title);
            writer.WriteStr("Author", this.Author);
            writer.WriteStr("Subject", this.Subject);
            writer.WriteStr("Keywords", this.Keywords);
            writer.WriteStr("Creator", this.Creator);
            writer.WriteStr("Producer", this.Producer);
            writer.WriteBool("AllowPrint", this.AllowPrint);
            writer.WriteBool("AllowModify", this.AllowModify);
            writer.WriteBool("AllowCopy", this.AllowCopy);
            writer.WriteBool("AllowAnnotate", this.AllowAnnotate);
            writer.WriteBool("HideToolbar", this.HideToolbar);
            writer.WriteBool("HideMenubar", this.HideMenubar);
            writer.WriteBool("HideWindowUI", this.HideWindowUI);
            writer.WriteBool("FitWindow", this.FitWindow);
            writer.WriteBool("CenterWindow", this.CenterWindow);
            writer.WriteBool("PrintScaling", this.PrintScaling);
            writer.WriteBool("Outline", this.Outline);
            writer.WriteValue("DefaultZoom", this.DefaultZoom);
            writer.WriteInt("JpegQuality", this.JpegQuality);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool ShowDialog()
        {
            using (JrFaK8HTJfo1pWkcHry hry = new JrFaK8HTJfo1pWkcHry())
            {
                hry.Init(this);
                return (hry.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Sit2tLx9JqX()
        {
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "%PDF-1.5");
            byte[] buffer = new byte[] { 0x25, 0xe2, 0xe3, 0xcf, 0xd3, 13, 10 };
            this.OyV2Ryx2SO4.Write(buffer, 0, buffer.Length);
            this.iHx2tzvWokD();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Start()
        {
            this.xAM2CABP8hT = Graphics.FromHwnd(IntPtr.Zero);
            this.XBQ2R0hUTAy = new List<long>();
            this.uAh2RPKmmvo = new List<long>();
            this.uPE2RQVJORj = new List<float>();
            this.lTg2Rf4shZ1 = new List<float>();
            this.O3q2RV6AApV = new List<YhMPniT2ZCnq4JAUQCP>();
            this.Kdi2R2L1Yio = new Dictionary<string, long>();
            this.wpl2R5jqYKr = new StringBuilder();
            this.QRp2R8M3KAT = new List<qHZx60RcZXyA71XRQ0Y>();
            this.mWX2RhxShQZ = w263TxfTVOCeGs55XTA.uOIIEbapShW().Replace("-", "");
            if (!string.IsNullOrEmpty(this.lIw2RCMKZvE) || !string.IsNullOrEmpty(this.JYX2RROe9YL))
            {
                this.qr52RG5rrKO = true;
                this.qan2R3baUVN = true;
                this.dgW2t4Mlfvs();
            }
            this.OyV2Ryx2SO4 = !this.rSl2RuNr0rk ? base.Stream : new MemoryStream();
            if (base.Report.PreparedPages.Outline.Xml.Count == 0)
            {
                this.Ywc2R1ve2y9 = false;
            }
            this.Sit2tLx9JqX();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private StringBuilder sTx2tdnnBbn(Color  , StringBuilder  )
        {
            string item = this.nlS2tqZyuQ6((double) (((float)  .A) / 255f));
            int index = this.yGX2RHJRP09.IndexOf(item);
            if (index == -1)
            {
                this.yGX2RHJRP09.Add(item);
                index = this.yGX2RHJRP09.Count - 1;
            }
             .Append("/GS").Append(index.ToString()).AppendLine("S gs");
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private long t8O2tpRRSnw(MemoryStream  , string  , int  , int  , MemoryStream  )
        {
            long num = 0L;
            long num2 = this.nJJ2toqk2Pp( );
            if (num2 == -1L)
            {
                if (  != null)
                {
                    num = this.iHx2tzvWokD();
                    this.WXv2tP6VXdB(this.OyV2Ryx2SO4, this.iuo2tcXSuQc(num));
                    this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "<< /Type /XObject");
                    this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Subtype /Image");
                    this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Width " +  .ToString());
                    this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Height " +  .ToString());
                    this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/ColorSpace /DeviceGray /Matte[ 0 0 0] ");
                    this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/BitsPerComponent 8");
                    this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Interpolate false");
                    this.iKp2RZcdST7(this.OyV2Ryx2SO4,  , num, this.FWo2ReS1ydp, this.qr52RG5rrKO, false, true, false);
                }
                num2 = this.iHx2tzvWokD();
                this.Kdi2R2L1Yio.Add( , num2);
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, this.iuo2tcXSuQc(num2));
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "<< /Type /XObject");
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Subtype /Image");
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Width " +  .ToString());
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Height " +  .ToString());
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/ColorSpace /DeviceRGB");
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/BitsPerComponent 8");
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Filter /DCTDecode");
                this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/Interpolate false");
                if (  != null)
                {
                    this.WXv2tP6VXdB(this.OyV2Ryx2SO4, "/SMask " + this.wVG2tJ8HTN9(num));
                }
                this.iKp2RZcdST7(this.OyV2Ryx2SO4,  , num2, false, this.qr52RG5rrKO, false, true, true);
            }
            if (this.VhX2RIjjil7.IndexOf(num2) == -1)
            {
                this.VhX2RIjjil7.Add(num2);
            }
            return num2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private StringBuilder tlB2txF8YrB(string  , StringBuilder  )
        {
            int num = 0;
            goto TR_000F;
        TR_0001:
            num++;
        TR_000F:
            while (true)
            {
                if (num >=  .Length)
                {
                    return  ;
                }
                char ch =  [num];
                if (ch > '\r')
                {
                    switch (ch)
                    {
                        case '(':
                             .Append(@"\(");
                            goto TR_0001;

                        case ')':
                             .Append(@"\)");
                            goto TR_0001;

                        default:
                            if (ch != '\\')
                            {
                                break;
                            }
                             .Append(@"\\");
                            goto TR_0001;
                    }
                }
                else
                {
                    if (ch == '\n')
                    {
                         .Append(@"\n");
                        break;
                    }
                    if (ch == '\r')
                    {
                         .Append(@"\r");
                        break;
                    }
                }
                 .Append( [num]);
                break;
            }
            goto TR_0001;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string uDk2tOEJIsc() => 
            "/Annots [" + this.wpl2R5jqYKr.ToString() + "]";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private StringBuilder VKx2t6N1emZ(Color  , StringBuilder  )
        {
              = this.I6j2tBVUOxL( ,  );
              = this.z1f2ty0bpX5( ,  );
             .AppendLine(" RG");
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private byte[] Vlr2t7QbraX(string  )
        {
            byte[] buffer = w263TxfTVOCeGs55XTA.iYFIEhsUd9v( );
            byte[] buffer2 = new byte[0x20];
            int num = (buffer.Length < 0x20) ? buffer.Length : 0x20;
            for (int i = 0; i < num; i++)
            {
                buffer2[i] = buffer[i];
            }
            if (num < 0x20)
            {
                for (int j = num; j < 0x20; j++)
                {
                    buffer2[j] = this.zbN2RpU8auw[j - num];
                }
            }
            return buffer2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VsD2tTUd8WJ(ReportPage  )
        {
            this.unw2RokcT3y = new List<YhMPniT2ZCnq4JAUQCP>();
            this.yGX2RHJRP09 = new List<string>();
            this.YoW2RxrGT1h = new List<string>();
            this.VhX2RIjjil7 = new List<long>();
            this.sgj2C2P1l2W =  .PaperWidth * Units.Millimeters;
            this.QXR2CIHnH65 =  .PaperHeight * Units.Millimeters;
            this.R7R2R6e1e9v = ( .PaperHeight -  .TopMargin) * 2.8357f;
            this.iVQ2Rdc4fJc =  .LeftMargin * 2.8357f;
            this.lTg2Rf4shZ1.Add(this.R7R2R6e1e9v);
            this.uPE2RQVJORj.Add( .TopMargin * 2.8357f);
            long num = 0L;
            StringBuilder builder = new StringBuilder(0xffff);
            if (this.x7Y2RbGalaU)
            {
                using (TextObject obj2 = new TextObject())
                {
                    obj2.Fill =  .Fill;
                    obj2.Left = -this.iVQ2Rdc4fJc / 0.75f;
                    obj2.Top = (- .TopMargin * 2.8357f) / 0.75f;
                    obj2.Width = ( .PaperWidth * 2.8357f) / 0.75f;
                    obj2.Height = ( .PaperHeight * 2.8357f) / 0.75f;
                    this.r202tUopEFj(obj2, false, builder);
                }
            }
            if ( .Watermark.Enabled && ! .Watermark.ShowImageOnTop)
            {
                this.F602ts7i33A( , builder);
            }
            if ( .Watermark.Enabled && ! .Watermark.ShowTextOnTop)
            {
                this.qho2ttYI5hb( , builder);
            }
            if ( .Border.Lines != BorderLines.None)
            {
                using (TextObject obj3 = new TextObject())
                {
                    obj3.Border =  .Border;
                    obj3.Left = 0f;
                    obj3.Top = 0f;
                    obj3.Width = ((( .PaperWidth -  .LeftMargin) -  .RightMargin) * 2.8357f) / 0.75f;
                    obj3.Height = ((( .PaperHeight -  .TopMargin) -  .BottomMargin) * 2.8357f) / 0.75f;
                    this.r202tUopEFj(obj3, true, builder);
                }
            }
            foreach (Base base2 in  .AllObjects)
            {
                switch (base2)
                {
                    case (ReportComponentBase _):
                    {
                        ReportComponentBase base3 = base2 as ReportComponentBase;
                        if (base3 is CellularTextObject)
                        {
                            base3 = (base3 as CellularTextObject).EXf22UbSxIM();
                        }
                        if (!(base3 is TableCell))
                        {
                            if (!(base3 is TableBase))
                            {
                                if ((base3 is TextObject) && !(base3 as TextObject).TextOutline.Enabled)
                                {
                                    this.r202tUopEFj(base3 as TextObject, true, builder);
                                }
                                else if (base3 is BandBase)
                                {
                                    this.g4P2tEH9I1S(base3 as BandBase, builder);
                                }
                                else if (base3 is LineObject)
                                {
                                    this.YeQ2tjWWB0I(base3 as LineObject, builder);
                                }
                                else if (base3 is ShapeObject)
                                {
                                    this.hwP2tCV0VOi(base3 as ShapeObject, builder);
                                }
                                else if (base3 is RichObject)
                                {
                                    this.Hyu2tl1HUKb(base3, true, this.FDq2RrZ8dLy, builder);
                                }
                                else
                                {
                                    this.Hyu2tl1HUKb(base3, true, this.VOm2Rc4WfUf, builder);
                                }
                            }
                            else
                            {
                                TableBase base4 = base3 as TableBase;
                                if ((base4.ColumnCount > 0) && (base4.RowCount > 0))
                                {
                                    StringBuilder builder2 = new StringBuilder(0x40);
                                    using (TextObject obj4 = new TextObject())
                                    {
                                        obj4.Border = base4.Border;
                                        obj4.Fill = base4.Fill;
                                        obj4.FillColor = base4.FillColor;
                                        obj4.Left = base4.AbsLeft;
                                        obj4.Top = base4.AbsTop;
                                        float num2 = 0f;
                                        float num3 = 0f;
                                        int num4 = 0;
                                        while (true)
                                        {
                                            if (num4 >= base4.ColumnCount)
                                            {
                                                int num5 = 0;
                                                while (true)
                                                {
                                                    if (num5 >= base4.RowCount)
                                                    {
                                                        obj4.Width = (num2 < base4.Width) ? num2 : base4.Width;
                                                        obj4.Height = num3;
                                                        this.r202tUopEFj(obj4, false, builder);
                                                        this.dUr2tVKsfiY(obj4.Border, obj4.AbsLeft, obj4.AbsTop, obj4.Width, obj4.Height, builder2);
                                                        break;
                                                    }
                                                    num3 += base4.Rows[num5].Height;
                                                    num5++;
                                                }
                                                break;
                                            }
                                            num2 += base4[num4, 0].Width;
                                            num4++;
                                        }
                                    }
                                    this.GYu2tRTwu80(base4, true, builder);
                                    this.GYu2tRTwu80(base4, false, builder);
                                    builder.Append(builder2);
                                }
                            }
                        }
                        break;
                    }
                }
            }
            if ( .Watermark.Enabled &&  .Watermark.ShowImageOnTop)
            {
                this.F602ts7i33A( , builder);
            }
            if ( .Watermark.Enabled &&  .Watermark.ShowTextOnTop)
            {
                this.qho2ttYI5hb( , builder);
            }
            num = this.iHx2tzvWokD();
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, this.iuo2tcXSuQc(num));
            using (MemoryStream stream = new MemoryStream())
            {
                this.NKx2t0RjDx5(stream, builder.ToString());
                stream.Position = 0L;
                this.iKp2RZcdST7(this.OyV2Ryx2SO4, stream, num, this.FWo2ReS1ydp, this.qr52RG5rrKO, true, true, false);
            }
            if (this.unw2RokcT3y.Count > 0)
            {
                for (int k = 0; k < this.unw2RokcT3y.Count; k++)
                {
                    if (!this.unw2RokcT3y[k].Pc8g1SsSslK())
                    {
                        this.unw2RokcT3y[k].Qy3g1MouYDu(this.iHx2tzvWokD());
                        this.unw2RokcT3y[k].kipg17GlUvu(true);
                    }
                }
            }
            long item = this.iHx2tzvWokD();
            this.uAh2RPKmmvo.Add(item);
            this.WXv2tP6VXdB(this.OyV2Ryx2SO4, this.iuo2tcXSuQc(item));
            StringBuilder builder3 = new StringBuilder(0x200);
            builder3.AppendLine("<<").AppendLine("/Type /Page");
            builder3.Append("/MediaBox [0 0 ").Append(this.nlS2tqZyuQ6((double) ( .PaperWidth * 2.8357f))).Append(" ");
            builder3.Append(this.nlS2tqZyuQ6((double) ( .PaperHeight * 2.8357f))).AppendLine(" ]");
            builder3.AppendLine("/Parent 1 0 R");
            builder3.AppendLine("/Group << /Type /Group /S /Transparency /CS /DeviceRGB >>");
            builder3.AppendLine("/Resources << ");
            if (this.unw2RokcT3y.Count > 0)
            {
                builder3.Append("/Font << ");
                foreach (YhMPniT2ZCnq4JAUQCP cnqjauqcp in this.unw2RokcT3y)
                {
                    builder3.Append(cnqjauqcp.Name).Append(" ").Append(this.wVG2tJ8HTN9(cnqjauqcp.KIrg1X6EmS9())).Append(" ");
                }
                builder3.AppendLine(" >>");
            }
            builder3.AppendLine("/ExtGState <<");
            for (int i = 0; i < this.yGX2RHJRP09.Count; i++)
            {
                builder3.Append("/GS").Append(i.ToString()).Append("S << /Type /ExtGState /ca ").Append(this.yGX2RHJRP09[i]).AppendLine(" >>");
            }
            for (int j = 0; j < this.YoW2RxrGT1h.Count; j++)
            {
                builder3.Append("/GS").Append(j.ToString()).Append("F << /Type /ExtGState /CA ").Append(this.YoW2RxrGT1h[j]).AppendLine(" >>");
            }
            builder3.AppendLine(">>");
            if (this.VhX2RIjjil7.Count > 0)
            {
                builder3.Append("/XObject << ");
                foreach (long num10 in this.VhX2RIjjil7)
                {
                    builder3.Append("/Im").Append(num10.ToString()).Append(" ").Append(this.wVG2tJ8HTN9(num10)).Append(" ");
                }
                builder3.AppendLine(" >>");
            }
            builder3.AppendLine("/ProcSet [/PDF /Text /ImageC ]");
            builder3.AppendLine(">>");
            builder3.Append("/Contents ").AppendLine(this.wVG2tJ8HTN9(num));
            if (this.wpl2R5jqYKr.Length > 0)
            {
                builder3.AppendLine(this.uDk2tOEJIsc());
                this.wpl2R5jqYKr.Length = 0;
            }
            builder3.AppendLine(">>");
            builder3.AppendLine("endobj");
            this.NKx2t0RjDx5(this.OyV2Ryx2SO4, builder3.ToString());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private YhMPniT2ZCnq4JAUQCP WDj2tXDo3A2(Font  )
        {
            int num = 0;
            while ((num < this.O3q2RV6AApV.Count) && !this.jPQ2tuHwk7s( , this.O3q2RV6AApV[num].g5gg156PXIF()))
            {
                num++;
            }
            if (num < this.O3q2RV6AApV.Count)
            {
                return this.O3q2RV6AApV[num];
            }
            YhMPniT2ZCnq4JAUQCP item = new YhMPniT2ZCnq4JAUQCP( );
            item.zOUg46GORd0();
            this.O3q2RV6AApV.Add(item);
            item.Name = "/F" + (this.O3q2RV6AApV.Count - 1).ToString();
            return item;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string wVG2tJ8HTN9(long  ) => 
             .ToString() + " 0 R";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void WXv2tP6VXdB(Stream  , string  )
        {
             .Write(w263TxfTVOCeGs55XTA.iYFIEhsUd9v( ), 0,  .Length);
             .WriteByte(13);
             .WriteByte(10);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private long xSV2tkN90hK(KKWWHnPlWvmYmduUihl  , XmlItem  )
        {
            KKWWHnPlWvmYmduUihl uihl = null;
            KKWWHnPlWvmYmduUihl uihl2 = null;
            long num =  .hNS2CnKM2aY;
            for (int i = 0; i <  .Count; i++)
            {
                int num3 = 0;
                float num4 = 0f;
                string prop =  [i].GetProp("Page");
                if (prop != "")
                {
                    num3 = int.Parse(prop);
                    prop =  [i].GetProp("Offset");
                    if (prop != "")
                    {
                        num4 = ((float) Converter.FromString(typeof(float), prop)) * 0.75f;
                    }
                }
                uihl2 = new KKWWHnPlWvmYmduUihl {
                    fug2CkJw6Dh =  [i].GetProp("Text"),
                    icx2C83CD1q = num3,
                    jQ62C5wvOAs = num4,
                    Gie2C4YU5mw = uihl
                };
                if (uihl != null)
                {
                    uihl.pwZ2C1VtJZa = uihl2;
                }
                else
                {
                     .LYq2Ci2AMvD = uihl2;
                }
                uihl = uihl2;
                uihl2.or72C7NdcbA =  ;
                uihl2.hNS2CnKM2aY = num + 1L;
                num = this.xSV2tkN90hK(uihl2,  [i]);
                 .nZJ2CM0mvoO++;
                 .mHc2CXu6TSL += uihl2.mHc2CXu6TSL + 1;
            }
             .Cha2CSeRCF4 = uihl2;
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float Y6P2tfUOMW7(Font  )
        {
            float num = ( .SizeInPoints / ((float)  .FontFamily.GetEmHeight( .Style))) *  .FontFamily.GetCellAscent( .Style);
            return ((((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X()) / 72f) * num);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void YeQ2tjWWB0I(LineObject  , StringBuilder  )
        {
            this.Cc72t27OixB(this.ag32tDedrd7( .AbsLeft), this.BCr2tFO7PXH( .AbsTop), this.ag32tDedrd7( .AbsLeft +  .Width), this.BCr2tFO7PXH( .AbsTop +  .Height),  .Border.Color,  .Border.Width * 0.75f,  .Border.Style,  .StartCap,  .EndCap,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string yfV2tKRcYg2(double  , int  ) => 
            Convert.ToString(Math.Round( ,  ), this.PJO2RJXc5tD);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private StringBuilder z1f2ty0bpX5(Color  , StringBuilder  )
        {
            if (  == Color.Black)
            {
                 .Append("0 0 0");
            }
            else if (  == Color.White)
            {
                 .Append("1 1 1");
            }
            else
            {
                 .Append(this.yfV2tKRcYg2((double) (((float)  .R) / 255f), 3)).Append(" ").Append(this.yfV2tKRcYg2((double) (((float)  .G) / 255f), 3)).Append(" ").Append(this.yfV2tKRcYg2((double) (((float)  .B) / 255f), 3));
            }
            return  ;
        }

        public int JpegQuality
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.VOm2Rc4WfUf;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.VOm2Rc4WfUf = value;
                this.RichTextQuality = value;
            }
        }

        public int RichTextQuality
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.FDq2RrZ8dLy;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.FDq2RrZ8dLy = value;
        }

        public bool PdfA
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.nuW2Cgw85ZU;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.nuW2Cgw85ZU = value;
                if (this.nuW2Cgw85ZU)
                {
                    this.EmbeddingFonts = true;
                    this.TextInCurves = false;
                    this.OwnerPassword = "";
                    this.UserPassword = "";
                    this.qr52RG5rrKO = false;
                }
            }
        }

        public PdfAStandard PdfACompliance
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.cmt2CYQJCQ0;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.cmt2CYQJCQ0 = value;
        }

        public bool Compressed
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.FWo2ReS1ydp;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.FWo2ReS1ydp = value;
        }

        public bool EmbeddingFonts
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.qan2R3baUVN;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.qan2R3baUVN = value;
                if (this.qan2R3baUVN)
                {
                    this.KYg2RWdLQbv = false;
                }
            }
        }

        public bool TextInCurves
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.KYg2RWdLQbv;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.KYg2RWdLQbv = value;
                if (this.KYg2RWdLQbv)
                {
                    this.qan2R3baUVN = false;
                }
            }
        }

        public bool Background
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.x7Y2RbGalaU;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.x7Y2RbGalaU = value;
        }

        public bool PrintOptimized
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dOA2Rw4CLf2;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.dOA2Rw4CLf2 = value;
        }

        public bool TransparentImages
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.SoL2CloXGJ8;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.SoL2CloXGJ8 = value;
        }

        public string Title
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Bji2RXAxb8k;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Bji2RXAxb8k = value;
        }

        public string Author
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.hMT2RMaG3qF;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.hMT2RMaG3qF = value;
        }

        public string Subject
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.X9m2RiXRO3v;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.X9m2RiXRO3v = value;
        }

        public string Keywords
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Xvq2RSpqa6V;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Xvq2RSpqa6V = value;
        }

        public string Creator
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.V542R7SZ0rD;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.V542R7SZ0rD = value;
        }

        public string Producer
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.li02R4F3NFL;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.li02R4F3NFL = value;
        }

        public bool Outline
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Ywc2R1ve2y9;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Ywc2R1ve2y9 = value;
        }

        public bool DisplayDocTitle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.UCL2ROD7aAp;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.UCL2ROD7aAp = value;
        }

        public bool HideToolbar
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Kk52RvWytiu;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Kk52RvWytiu = value;
        }

        public bool HideMenubar
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.F5O2RNBiPuK;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.F5O2RNBiPuK = value;
        }

        public bool HideWindowUI
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.kh72RLiuy3X;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.kh72RLiuy3X = value;
        }

        public bool FitWindow
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.vke2RTlyQmg;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.vke2RTlyQmg = value;
        }

        public bool CenterWindow
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.OlY2Rskpqyx;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.OlY2Rskpqyx = value;
        }

        public bool PrintScaling
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.U7v2RtZfNme;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.U7v2RtZfNme = value;
        }

        public string UserPassword
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.JYX2RROe9YL;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.JYX2RROe9YL = value;
        }

        public string OwnerPassword
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.lIw2RCMKZvE;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.lIw2RCMKZvE = value;
        }

        public bool AllowPrint
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dXS2RjByKyT;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.dXS2RjByKyT = value;
        }

        public bool AllowModify
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.LHC2RECbS7Z;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.LHC2RECbS7Z = value;
        }

        public bool AllowCopy
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.GPj2RUwTnwx;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.GPj2RUwTnwx = value;
        }

        public bool AllowAnnotate
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.jny2R9hpJBN;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.jny2R9hpJBN = value;
        }

        public MagnificationFactor DefaultZoom
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.aNX2RzVK6r1;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.aNX2RzVK6r1 = value;
        }

        public int DefaultPage
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.G9l2CZPRowM;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.G9l2CZPRowM = value;
        }

        private class KKWWHnPlWvmYmduUihl
        {
            public string fug2CkJw6Dh = string.Empty;
            public int icx2C83CD1q;
            public float jQ62C5wvOAs = -1f;
            public long hNS2CnKM2aY = 0L;
            public int mHc2CXu6TSL = 0;
            public int nZJ2CM0mvoO = 0;
            public PDFExport.KKWWHnPlWvmYmduUihl LYq2Ci2AMvD;
            public PDFExport.KKWWHnPlWvmYmduUihl Cha2CSeRCF4;
            public PDFExport.KKWWHnPlWvmYmduUihl or72C7NdcbA;
            public PDFExport.KKWWHnPlWvmYmduUihl Gie2C4YU5mw;
            public PDFExport.KKWWHnPlWvmYmduUihl pwZ2C1VtJZa;
        }

        public enum MagnificationFactor
        {
            ActualSize,
            FitPage,
            FitWidth,
            Default,
            Percent_10,
            Percent_25,
            Percent_50,
            Percent_75,
            Percent_100,
            Percent_125,
            Percent_150,
            Percent_200,
            Percent_400,
            Percent_800
        }

        public enum PdfAStandard
        {
            PdfA_2a,
            PdfA_2b,
            PdfA_3a,
            PdfA_3b
        }
    }
}

