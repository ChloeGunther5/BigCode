namespace swr8jA6EMs6UCVYkkDX
{
    using FastReport.Export.PS;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Text;
    using UDVCqqf7l4GPQkmaFZk;

    internal class XuX9ka6Z5XlN5I4U5BD
    {
        protected float kSG2SVWVY2r;
        protected float aLu2SoZ4vWv;
        protected string mng2SpSYdAg;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public XuX9ka6Z5XlN5I4U5BD()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public XuX9ka6Z5XlN5I4U5BD(string  , float  , float  )
        {
            this.g8k2iPpiJve( ,  ,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void A0v2ir3jkCW(float  , float  , float  , float  , string  , float  )
        {
            string[] strArray = new string[] { this.TbS2Sg0hIx8((double)  ) + " setlinewidth ", this.TbS2Sg0hIx8((double)  ), " ", this.TbS2Sg0hIx8((double) (this.kSG2SVWVY2r -  )), " newpath moveto ", this.TbS2Sg0hIx8((double)  ), " ", this.TbS2Sg0hIx8((double) (this.kSG2SVWVY2r -  )), " lineto  " };
            strArray[9] = this.VWE2SIt3gwX( ) + " setrgbcolor ";
            strArray[10] = "stroke";
            string str4 = string.Concat(strArray);
            this.mng2SpSYdAg = this.mng2SpSYdAg + str4 + " ";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void a9n2S2RfGBW(Stream  )
        {
             .Write(Encoding.UTF8.GetBytes(this.mng2SpSYdAg), 0, Encoding.UTF8.GetBytes(this.mng2SpSYdAg).Length);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void B6m2idRMVoq(float  , float  , float  , float  , string  , string  , string  , float  , float  , float  , float  , float  , string  , string  , string  , string  , string  , string  , string  , string  , bool  , string  , float  , string  , string  , string  , string  , float  , float  , float  , float  , bool  , float  , bool  , string  , Font  )
        {
            bool flag = false;
            bool flag2 = false;
            bool flag3 = false;
            bool flag4 = false;
            bool flag5 = false;
            bool flag6 = false;
            flag = this.epO2ixPfMb9( , out flag2, out flag3, out flag4, out flag5, out flag6);
            if (flag && ((  ==  ) && ((  ==  ) && ((  ==  ) && ((  ==  ) && ((  ==  ) && ((  ==  ) && ((  == "Solid") && ((  ==  ) && ((  ==  ) && (  ==  )))))))))))
            {
                this.l8U2i6937fg( ,  ,  ,  ,  ,  ,  , false);
            }
            else
            {
                if (  != "none")
                {
                    this.l8U2i6937fg( ,  ,  ,  ,  , 0f,  , false);
                }
                if (flag3 || flag)
                {
                    if (  == "Solid")
                    {
                        this.A0v2ir3jkCW( ,  ,  ,   +  ,  ,  );
                    }
                    if (  == "Dash")
                    {
                        this.fer2icgNP0D( ,  ,  ,   +  ,  ,  , Dashes.Dash);
                    }
                    if (  == "Dot")
                    {
                        this.fer2icgNP0D( ,  ,  ,   +  ,  ,  , Dashes.Dot);
                    }
                    if (  == "DashDot")
                    {
                        this.fer2icgNP0D( ,  ,  ,   +  ,  ,  , Dashes.DashDot);
                    }
                    if (  == "DashDotDot")
                    {
                        this.fer2icgNP0D( ,  ,  ,   +  ,  ,  , Dashes.DashDotDot);
                    }
                    if (  == "Double")
                    {
                        this.A0v2ir3jkCW( ,  ,  ,   +  ,  ,  );
                        this.A0v2ir3jkCW(  - (  * 2f),   - (  * 2f),   - (  * 2f), (  +  ) + (  * 2f),  ,  );
                    }
                }
                if (flag4 || flag)
                {
                    if (  == "Solid")
                    {
                        this.A0v2ir3jkCW(  +  ,  ,   +  ,   +  ,  ,  );
                    }
                    if (  == "Dash")
                    {
                        this.fer2icgNP0D(  +  ,  ,   +  ,   +  ,  ,  , Dashes.Dash);
                    }
                    if (  == "Dot")
                    {
                        this.fer2icgNP0D(  +  ,  ,   +  ,   +  ,  ,  , Dashes.Dot);
                    }
                    if (  == "DashDot")
                    {
                        this.fer2icgNP0D(  +  ,  ,   +  ,   +  ,  ,  , Dashes.DashDot);
                    }
                    if (  == "DashDotDot")
                    {
                        this.fer2icgNP0D(  +  ,  ,   +  ,   +  ,  ,  , Dashes.DashDotDot);
                    }
                    if (  == "Double")
                    {
                        this.A0v2ir3jkCW(  +  ,  ,   +  ,   +  ,  ,  );
                        this.A0v2ir3jkCW((  +  ) + (  * 2f),   - (  * 2f), (  +  ) + (  * 2f), (  +  ) + (  * 2f),  ,  );
                    }
                }
                if (flag5 || flag)
                {
                    if (  == "Solid")
                    {
                        this.A0v2ir3jkCW( ,  ,   +  ,  ,  ,  );
                    }
                    if (  == "Dash")
                    {
                        this.fer2icgNP0D( ,  ,   +  ,  ,  ,  , Dashes.Dash);
                    }
                    if (  == "Dot")
                    {
                        this.fer2icgNP0D( ,  ,   +  ,  ,  ,  , Dashes.Dot);
                    }
                    if (  == "DashDot")
                    {
                        this.fer2icgNP0D( ,  ,   +  ,  ,  ,  , Dashes.DashDot);
                    }
                    if (  == "DashDotDot")
                    {
                        this.fer2icgNP0D( ,  ,   +  ,  ,  ,  , Dashes.DashDotDot);
                    }
                    if (  == "Double")
                    {
                        this.A0v2ir3jkCW( ,  ,   +  ,  ,  ,  );
                        this.A0v2ir3jkCW(  - (  * 2f),   - (  * 2f), (  +  ) + (  * 2f),   - (  * 2f),  ,  );
                    }
                }
                if (flag6 || flag)
                {
                    if (  == "Solid")
                    {
                        this.A0v2ir3jkCW( ,   +  ,   +  ,   +  ,  ,  );
                    }
                    if (  == "Dash")
                    {
                        this.fer2icgNP0D( ,   +  ,   +  ,   +  ,  ,  , Dashes.Dash);
                    }
                    if (  == "Dot")
                    {
                        this.fer2icgNP0D( ,   +  ,   +  ,   +  ,  ,  , Dashes.Dot);
                    }
                    if (  == "DashDot")
                    {
                        this.fer2icgNP0D( ,   +  ,   +  ,   +  ,  ,  , Dashes.DashDot);
                    }
                    if (  == "DashDotDot")
                    {
                        this.fer2icgNP0D( ,   +  ,   +  ,   +  ,  ,  , Dashes.DashDotDot);
                    }
                    if (  == "Double")
                    {
                        this.A0v2ir3jkCW( ,   +  ,   +  ,   +  ,  ,  );
                        this.A0v2ir3jkCW(  - (  * 2f), (  +  ) + (  * 2f), (  +  ) + (  * 2f), (  +  ) + (  * 2f),  ,  );
                    }
                }
            }
            if ( )
            {
                this.l8U2i6937fg( ,  ,  ,   / 2f,  , 0f,  , false);
                this.l8U2i6937fg( ,   + (  / 2f),  ,   / 2f,  , 0f,  , false);
            }
            if ( )
            {
                this.A0v2ir3jkCW(  +  , (  +  ) + (  / 2f), (  +  ) +  , (  +  ) + (  / 2f),  ,  );
                this.A0v2ir3jkCW((  +  ) + (  / 2f),   +  , (  +  ) + (  / 2f), (  +  ) +  ,  ,  );
            }
            float num =  ;
            this.PN72iHMRCbw( , ref num,  ,  ,  ,  ,  ,  ,  ,  ,  ,  ,  );
            if (  != null)
            {
                this.FoB2ifNXmSC( ,  ,  ,  ,  ,  ,  ,  ,  ,  ,  ,  ,  ,  ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool epO2ixPfMb9(string  , out bool  , out bool  , out bool  , out bool  , out bool  )
        {
            string[] strArray =  .Split(new char[] { ',', ' ' });
            bool flag = false;
              = false;
              = false;
              = false;
              = false;
              = false;
            for (int i = 0; i < strArray.Length; i++)
            {
                if (strArray[i] == "All")
                {
                    flag = true;
                }
                if (strArray[i] == "None")
                {
                      = true;
                }
                if (strArray[i] == "Left")
                {
                      = true;
                }
                if (strArray[i] == "Right")
                {
                      = true;
                }
                if (strArray[i] == "Top")
                {
                      = true;
                }
                if (strArray[i] == "Bottom")
                {
                      = true;
                }
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void fer2icgNP0D(float  , float  , float  , float  , string  , float  , Dashes  )
        {
            string str3 = this.VWE2SIt3gwX( );
            string str4 = "";
            if (  == Dashes.Dash)
            {
                str4 = " [5] 0 setdash ";
            }
            if (  == Dashes.Dot)
            {
                str4 = "[2 2] 0 setdash";
            }
            if (  == Dashes.DashDot)
            {
                str4 = "[2 2 5 2] 0 setdash";
            }
            if (  == Dashes.DashDotDot)
            {
                str4 = "[2 2 2 2 5 2] 0 setdash";
            }
            if (  == Dashes.Double)
            {
                str4 = "";
                this.A0v2ir3jkCW(  + 10f,   + 10f,   + 10f,   + 10f,  ,  );
            }
            string[] strArray = new string[] { this.TbS2Sg0hIx8((double)  ) + " setlinewidth " + str4 + " ", this.TbS2Sg0hIx8((double)  ), " ", this.TbS2Sg0hIx8((double) (this.kSG2SVWVY2r -  )), " newpath moveto ", this.TbS2Sg0hIx8((double)  ), " ", this.TbS2Sg0hIx8((double) (this.kSG2SVWVY2r -  )), " lineto  " };
            strArray[9] = str3 + " setrgbcolor ";
            strArray[10] = "stroke [ ] 0 setdash";
            string str5 = string.Concat(strArray);
            this.mng2SpSYdAg = this.mng2SpSYdAg + str5 + " ";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void FoB2ifNXmSC(float  , float  , string  , string  , float  , float  , Font  , string  , float  , float  , float  , float  , float  , string  , float  )
        {
            float num =  ;
            List<float> list = this.PN72iHMRCbw( , ref num,  ,  ,  ,  ,  ,  ,  ,  ,  ,  ,  );
            Graphics graphics = Graphics.FromImage(new Bitmap(1, 1));
            List<string> list2 = new List<string>();
            string[] strArray =  .Split(new char[] { ' ' });
            string item = "";
            for (int i = 0; i < strArray.Length; i++)
            {
                string text = item + strArray[i];
                SizeF ef = graphics.MeasureString(text,  );
                if ((ef.Width * 0.75f) <=  )
                {
                    item = text + " ";
                }
                else
                {
                    list2.Add(item);
                    item = strArray[i] + " ";
                }
            }
            if (list2.Count == 0)
            {
                list2.Add(item);
            }
            else if (list2[list2.Count - 1] != item)
            {
                list2.Add(item);
            }
            this.jNf2iQ1BGTS(list, num,  ,  ,  ,  , list2,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void foH2iBfcmK5(float  , float  , float  , float  , string  , float  , string  )
        {
            if ((  != 0f) || (  != "none"))
            {
                string str3 = "";
                string str4 = "";
                string str5 = "gsave ";
                string str6 = "grestore ";
                if (  != 0f)
                {
                    str4 = this.VWE2SIt3gwX( ) + " setrgbcolor ";
                }
                else
                {
                    str5 = "";
                    str6 = "";
                }
                if (  != "none")
                {
                    str3 = str5 + this.VWE2SIt3gwX( ) + " setrgbcolor fill " + str6;
                }
                this.TbS2Sg0hIx8((double)  ) + " setlinewidth ";
                string str7 = "";
                string[] strArray = new string[] { this.TbS2Sg0hIx8((double)  ), " setlinewidth ", this.TbS2Sg0hIx8((double) (  + (  / 2f))), " ", this.TbS2Sg0hIx8((double) ((this.kSG2SVWVY2r -  ) - (  / 2f))), " ", this.TbS2Sg0hIx8((double) (  / 2f)), " 0 360 arc closepath ", str3 };
                strArray[9] = str4;
                strArray[10] = "stroke";
                str7 = string.Concat(strArray);
                this.mng2SpSYdAg = this.mng2SpSYdAg + str7 + " ";
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void g8k2iPpiJve(string  , float  , float  )
        {
            this.kSG2SVWVY2r =  ;
            this.aLu2SoZ4vWv =  ;
            if ((Math.Round((double)  ) == 595.0) && (Math.Round((double)  ) == 842.0))
            {
                this.mng2SpSYdAg = this.mng2SpSYdAg + "a4 ";
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void hqr2iyWnBIm(float  , float  , float  , float  , string  , float  , string  )
        {
            if ((  != 0f) || (  != "none"))
            {
                float num =   +  ;
                float num2 =  ;
                float num3 =   + (  / 2f);
                float num4 =  ;
                string str3 = "";
                string str4 = "";
                string str5 = "gsave ";
                string str6 = "grestore ";
                if (  != 0f)
                {
                    str4 = this.VWE2SIt3gwX( ) + " setrgbcolor ";
                }
                else
                {
                    str5 = "";
                    str6 = "";
                }
                if (  != "none")
                {
                    str3 = str5 + this.VWE2SIt3gwX( ) + " setrgbcolor fill " + str6;
                }
                this.TbS2Sg0hIx8((double)  ) + " setlinewidth ";
                string[] strArray = new string[] { this.TbS2Sg0hIx8((double)  ), " setlinewidth ", this.TbS2Sg0hIx8((double)  ), " ", this.TbS2Sg0hIx8((double) ((this.kSG2SVWVY2r -  ) -  )), " newpath moveto ", this.TbS2Sg0hIx8((double) num), " ", this.TbS2Sg0hIx8((double) ((this.kSG2SVWVY2r -  ) - num2)) };
                strArray[9] = " lineto  ";
                strArray[10] = this.TbS2Sg0hIx8((double) num3);
                strArray[11] = " ";
                strArray[12] = this.TbS2Sg0hIx8((double) (this.kSG2SVWVY2r - num4));
                strArray[13] = " lineto  closepath ";
                strArray[14] = str3;
                strArray[15] = str4;
                strArray[0x10] = "stroke";
                string str7 = string.Concat(strArray);
                this.mng2SpSYdAg = this.mng2SpSYdAg + str7 + " ";
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jNf2iQ1BGTS(List<float> FL79l26KMhtbZU93ELX, float  , string  , Font  , float  , float  , List<string> alGd556IRYs6seQUFJc, float  )
        {
            bool flag = true;
            string str = "";
            float num = 0f;
            for (int i = 0; i < alGd556IRYs6seQUFJc.Count; i++)
            {
                string str4 = this.VWE2SIt3gwX( );
                if (  == 0f)
                {
                    string[] strArray = new string[] { "/",  .Name, " findfont ", this.TbS2Sg0hIx8((double)  .Size), " scalefont setfont ", this.TbS2Sg0hIx8((double) FL79l26KMhtbZU93ELX[i]), " ", this.TbS2Sg0hIx8((double) ((this.kSG2SVWVY2r -  ) -  )), " moveto " };
                    strArray[9] = str4;
                    strArray[10] = " setrgbcolor (";
                    strArray[11] = alGd556IRYs6seQUFJc[i];
                    strArray[12] = ") show ";
                    str = string.Concat(strArray);
                }
                else
                {
                    string str2;
                    string str3;
                    if (  <= 90f)
                    {
                        List<float> list;
                        int num3;
                        Graphics.FromImage(new Bitmap(1, 1));
                        (list = FL79l26KMhtbZU93ELX)[num3 = i] = list[num3] + (  / 2f);
                          -=   / 2f;
                    }
                    if (!flag)
                    {
                        str2 = "";
                        str3 = this.TbS2Sg0hIx8((double) (FL79l26KMhtbZU93ELX[i] - FL79l26KMhtbZU93ELX[0])) + " " + this.TbS2Sg0hIx8((double) num) + " moveto ";
                    }
                    else
                    {
                        str2 = " gsave ";
                        flag = false;
                        object[] objArray = new object[] { this.TbS2Sg0hIx8((double) FL79l26KMhtbZU93ELX[i]), " ", this.TbS2Sg0hIx8((double) ((this.kSG2SVWVY2r -  ) -  )), " translate 0 0 moveto ", - , " rotate " };
                        str3 = string.Concat(objArray);
                    }
                    num -=  .GetHeight() * 0.75f;
                    string[] strArray2 = new string[] { str2, "/",  .Name, " findfont ", this.TbS2Sg0hIx8((double)  .Size), " scalefont setfont ", str3, str4, " setrgbcolor (" };
                    strArray2[9] = alGd556IRYs6seQUFJc[i];
                    strArray2[10] = ") show ";
                    str = string.Concat(strArray2);
                    if (i == (alGd556IRYs6seQUFJc.Count - 1))
                    {
                        str = str + "grestore ";
                    }
                }
                this.mng2SpSYdAg = this.mng2SpSYdAg + str + " ";
                  +=  .GetHeight() * 0.75f;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void kIk2iJs7GV9(string  , float  , float  , float  , float  )
        {
            if (!string.IsNullOrEmpty( ))
            {
                string str3 = this.TbS2Sg0hIx8(Math.Round((double) (((double)  ) / 0.75)));
                string str4 = this.TbS2Sg0hIx8(Math.Round((double) (((double)  ) / 0.75)));
                string[] strArray = new string[] { " gsave ", this.TbS2Sg0hIx8((double)  ), " ", this.TbS2Sg0hIx8((double) ((this.kSG2SVWVY2r -  ) -  )), " translate ", this.TbS2Sg0hIx8(Math.Round((double)  )), " ", this.TbS2Sg0hIx8(Math.Round((double)  )), " scale " };
                strArray[9] = str3;
                strArray[10] = " ";
                strArray[11] = str4;
                strArray[12] = " 8 [";
                strArray[13] = str3;
                strArray[14] = " 0 0 -";
                strArray[15] = str4;
                strArray[0x10] = " 0 ";
                strArray[0x11] = str4;
                strArray[0x12] = "] (";
                strArray[0x13] =  ;
                strArray[20] = ") (r) file /DCTDecode filter false 3 colorimage grestore ";
                string str5 = string.Concat(strArray);
                this.mng2SpSYdAg = this.mng2SpSYdAg + str5;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void l8U2i6937fg(float  , float  , float  , float  , string  , float  , string  , bool  )
        {
            if ((  != 0f) || (  != "none"))
            {
                string str7;
                string str3 = "";
                string str4 = "";
                string str5 = "gsave ";
                string str6 = "grestore ";
                if (  != 0f)
                {
                    str4 = this.VWE2SIt3gwX( ) + " setrgbcolor ";
                }
                else
                {
                    str5 = "";
                    str6 = "";
                }
                if (  != "none")
                {
                    str3 = str5 + this.VWE2SIt3gwX( ) + " setrgbcolor fill " + str6;
                }
                this.TbS2Sg0hIx8((double)  ) + " setlinewidth ";
                if (! )
                {
                    string[] strArray2 = new string[] { this.TbS2Sg0hIx8((double)  ), " setlinewidth ", this.TbS2Sg0hIx8((double)  ), " ", this.TbS2Sg0hIx8((double) ((this.kSG2SVWVY2r -  ) -  )), " newpath moveto ", this.TbS2Sg0hIx8((double)  ), " ", this.TbS2Sg0hIx8((double) (this.kSG2SVWVY2r -  )) };
                    strArray2[9] = " lineto  ";
                    strArray2[10] = this.TbS2Sg0hIx8((double) (  +  ));
                    strArray2[11] = " ";
                    strArray2[12] = this.TbS2Sg0hIx8((double) (this.kSG2SVWVY2r -  ));
                    strArray2[13] = " lineto  ";
                    strArray2[14] = this.TbS2Sg0hIx8((double) (  +  ));
                    strArray2[15] = " ";
                    strArray2[0x10] = this.TbS2Sg0hIx8((double) ((this.kSG2SVWVY2r -  ) -  ));
                    strArray2[0x11] = " lineto  closepath ";
                    strArray2[0x12] = str3;
                    strArray2[0x13] = str4;
                    strArray2[20] = "stroke";
                    str7 = string.Concat(strArray2);
                }
                else
                {
                    string str8 = this.TbS2Sg0hIx8((double)  );
                    string str9 = this.TbS2Sg0hIx8((double) ((this.kSG2SVWVY2r -  ) -  ));
                    string str10 = this.TbS2Sg0hIx8((double)  );
                    string str11 = this.TbS2Sg0hIx8((double) (this.kSG2SVWVY2r -  ));
                    string str12 = this.TbS2Sg0hIx8((double) (  +  ));
                    string str13 = this.TbS2Sg0hIx8((double) (this.kSG2SVWVY2r -  ));
                    string str14 = this.TbS2Sg0hIx8((double) (  +  ));
                    string str15 = this.TbS2Sg0hIx8((double) ((this.kSG2SVWVY2r -  ) -  ));
                    string[] strArray = new string[] { this.TbS2Sg0hIx8((double)  ), " setlinewidth ", this.TbS2Sg0hIx8((double) (  + (  / 2f))), " ", this.TbS2Sg0hIx8((double) ((this.kSG2SVWVY2r -  ) -  )), " moveto ", str8, " ", str9 };
                    strArray[9] = " ";
                    strArray[10] = str10;
                    strArray[11] = " ";
                    strArray[12] = str11;
                    strArray[13] = " 5 arct ";
                    strArray[14] = str10;
                    strArray[15] = " ";
                    strArray[0x10] = str11;
                    strArray[0x11] = " ";
                    strArray[0x12] = str12;
                    strArray[0x13] = " ";
                    strArray[20] = str13;
                    strArray[0x15] = " 5 arct ";
                    strArray[0x16] = str12;
                    strArray[0x17] = " ";
                    strArray[0x18] = str13;
                    strArray[0x19] = " ";
                    strArray[0x1a] = str14;
                    strArray[0x1b] = " ";
                    strArray[0x1c] = str15;
                    strArray[0x1d] = " 5 arct ";
                    strArray[30] = str14;
                    strArray[0x1f] = " ";
                    strArray[0x20] = str15;
                    strArray[0x21] = " ";
                    strArray[0x22] = str8;
                    strArray[0x23] = " ";
                    strArray[0x24] = str9;
                    strArray[0x25] = " 5 arct closepath ";
                    strArray[0x26] = str3;
                    strArray[0x27] = str4;
                    strArray[40] = "stroke";
                    str7 = string.Concat(strArray);
                }
                this.mng2SpSYdAg = this.mng2SpSYdAg + str7 + " ";
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected List<float> PN72iHMRCbw(float  , ref float  , string  , string  , float  , float  , Font  , string  , float  , float  , float  , float  , float  )
        {
            float width = 0f;
            Graphics graphics = Graphics.FromImage(new Bitmap(1, 1));
            float num2 =  ;
            float num3 =  ;
            int num4 = 1;
            List<float> list = new List<float>();
            if (  != null)
            {
                string[] strArray =  .Split(new char[] { ' ' });
                string text = "";
                int index = 0;
                while (true)
                {
                    if (index >= strArray.Length)
                    {
                        if (list.Count < num4)
                        {
                            if (  == "Center")
                            {
                                list.Add((  + (  / 2f)) - ((graphics.MeasureString(text,  ).Width / 2f) * 0.75f));
                            }
                            else if (  == "Right")
                            {
                                list.Add((  +  ) - (graphics.MeasureString(text,  ).Width * 0.75f));
                            }
                            else if (  == "Left")
                            {
                                list.Add( );
                            }
                            else if (  == "Justify")
                            {
                                list.Add( );
                            }
                        }
                        break;
                    }
                    string str2 = text + strArray[index];
                    SizeF ef = graphics.MeasureString(str2,  );
                    width = ef.Width;
                    if ((width * 0.75f) <=  )
                    {
                        text = str2 + " ";
                    }
                    else
                    {
                        if (  == "Center")
                        {
                            list.Add((  + (  / 2f)) - ((graphics.MeasureString(text,  ).Width / 2f) * 0.75f));
                        }
                        else if (  == "Right")
                        {
                            list.Add((  +  ) - (graphics.MeasureString(text,  ).Width * 0.75f));
                        }
                        else if (  == "Left")
                        {
                            list.Add( );
                        }
                        else if (  == "Justify")
                        {
                            list.Add( );
                        }
                        num4++;
                        text = strArray[index] + " ";
                    }
                    index++;
                }
            }
            if (  == "Center")
            {
                  = (  - (  / 2f)) + ( .Size / 2f);
                if (num4 > 1)
                {
                      -= ( .Size / 2f) * num4;
                }
            }
            if (  == "Top")
            {
                  = (  -  ) +  .Size;
            }
            if ((  == "Bottom") && (num4 > 1))
            {
                  -=  .Size * num4;
            }
            if ((((num3 -  ) +  .Size) +  ) >  )
            {
                  = ((num3 -  ) +  .Size) +  ;
            }
            if ((num3 -  ) <  )
            {
                  = num3 -  ;
            }
            for (int i = 0; i < list.Count; i++)
            {
                if ((num2 +  ) > list[i])
                {
                    list[i] = num2 +  ;
                }
                if (((num2 +  ) -  ) < list[i])
                {
                    list[i] = (num2 +  ) -  ;
                }
            }
            return list;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void QFr2izNskAq()
        {
            this.mng2SpSYdAg = this.mng2SpSYdAg + "showpage";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string TbS2Sg0hIx8(double  ) => 
            w263TxfTVOCeGs55XTA.u4RIEiciERA( );

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string VWE2SIt3gwX(string  )
        {
            string[] strArray = new string[] { this.TbS2Sg0hIx8(((double) ColorTranslator.FromHtml( ).R) / 255.0), " ", this.TbS2Sg0hIx8(((double) ColorTranslator.FromHtml( ).G) / 255.0), " ", this.TbS2Sg0hIx8(((double) ColorTranslator.FromHtml( ).B) / 255.0) };
            return string.Concat(strArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ydi2iuxDNgd(float  , float  , float  , float  , string  , float  , string  )
        {
            float num = (  / 2f) +  ;
            float num2 =  ;
            float num3 =   +  ;
            float num4 = (  / 2f) +  ;
            float num5 = (  / 2f) +  ;
            float num6 =  ;
            float num7 =  ;
            float num8 = (  / 2f) +  ;
            string str3 = "";
            string str4 = "";
            string str5 = "gsave ";
            string str6 = "grestore ";
            if (  != 0f)
            {
                str4 = this.VWE2SIt3gwX( ) + " setrgbcolor ";
            }
            else
            {
                str5 = "";
                str6 = "";
            }
            if (  != "none")
            {
                str3 = str5 + this.VWE2SIt3gwX( ) + " setrgbcolor fill " + str6;
            }
            this.TbS2Sg0hIx8((double)  ) + " setlinewidth ";
            string[] strArray = new string[] { this.TbS2Sg0hIx8((double)  ), " setlinewidth ", this.TbS2Sg0hIx8((double) num), " ", this.TbS2Sg0hIx8((double) ((this.kSG2SVWVY2r - num2) -  )), " newpath moveto ", this.TbS2Sg0hIx8((double) num3), " ", this.TbS2Sg0hIx8((double) (this.kSG2SVWVY2r - num4)) };
            strArray[9] = " lineto  ";
            strArray[10] = this.TbS2Sg0hIx8((double) num5);
            strArray[11] = " ";
            strArray[12] = this.TbS2Sg0hIx8((double) (this.kSG2SVWVY2r - num6));
            strArray[13] = " lineto  ";
            strArray[14] = this.TbS2Sg0hIx8((double) num7);
            strArray[15] = " ";
            strArray[0x10] = this.TbS2Sg0hIx8((double) (this.kSG2SVWVY2r - num8));
            strArray[0x11] = " lineto  closepath ";
            strArray[0x12] = str3;
            strArray[0x13] = str4;
            strArray[20] = "stroke";
            string str7 = string.Concat(strArray);
            this.mng2SpSYdAg = this.mng2SpSYdAg + str7 + " ";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ySX2SZiiB46(string  )
        {
            File.WriteAllText( , this.mng2SpSYdAg);
        }
    }
}

