namespace SZWkQRAPI5ytg7sENgd
{
    using eDkmJ2AqoIBHL9kXQ1o;
    using FastReport;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Globalization;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;

    internal class HQ1pYlA6f9tswgLsWVC
    {
        private List<pY2SJNAAsjmeIPdQYqM> TIj29hCMkTb = new List<pY2SJNAAsjmeIPdQYqM>();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public HQ1pYlA6f9tswgLsWVC(string  , int  )
        {
            string str = "";
            foreach (string str2 in  .Split(new char[] { ' ' }))
            {
                if (str2 == "")
                {
                    str = str + " ";
                }
                else
                {
                    str = str + str2;
                    this.TIj29hCMkTb.Add(new pY2SJNAAsjmeIPdQYqM(str,  ));
                      += str.Length + 1;
                    str = "";
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float fdX29WlSpQY(Graphics  , Font  , float  , float  , float  , HorzAlign  , float  , bool  , bool  , StringTrimming  , out int  )
        {
            float num = 0f;
            int num2 = 0;
            float height =  .GetHeight( );
            string text = "";
              = -1;
            int num4 = 0;
            while (num4 < this.TIj29hCMkTb.Count)
            {
                pY2SJNAAsjmeIPdQYqM qm = this.TIj29hCMkTb[num4];
                text = text + qm.pli29DNN7Ye;
                SizeF ef =  .MeasureString(text,  );
                float width = ef.Width;
                qm.oCJ29qfObNH = num;
                qm.L0o29KXAy72 =  ;
                qm.tDA29ao4XDE = width - num;
                if ((  + height) > (  + 0.1f))
                {
                      = qm.z5h29mgY73E;
                }
                if (qm.Right <=  )
                {
                    text = text + " ";
                    num = width;
                }
                else
                {
                    int num6 = num4 - num2;
                    if (! )
                    {
                        switch ( )
                        {
                            case StringTrimming.None:
                            case StringTrimming.Character:
                                this.stt29GBlyly( ,  ,   - qm.oCJ29qfObNH, num4);
                                if (num4 < this.TIj29hCMkTb.Count)
                                {
                                    this.TIj29hCMkTb[num4 + 1].xJA290GjDmr = false;
                                }
                                break;

                            case StringTrimming.Word:
                                qm.xJA290GjDmr = false;
                                break;

                            case StringTrimming.EllipsisCharacter:
                            {
                                this.stt29GBlyly( ,  , (  - qm.oCJ29qfObNH) -  .MeasureString("..",  ).Width, num4);
                                pY2SJNAAsjmeIPdQYqM local3 = this.TIj29hCMkTb[num4];
                                local3.pli29DNN7Ye = local3.pli29DNN7Ye + "...";
                                if (num4 < this.TIj29hCMkTb.Count)
                                {
                                    this.TIj29hCMkTb[num4 + 1].xJA290GjDmr = false;
                                }
                                break;
                            }
                            case StringTrimming.EllipsisWord:
                                if (num6 > 0)
                                {
                                    pY2SJNAAsjmeIPdQYqM local2 = this.TIj29hCMkTb[num4 - 1];
                                    local2.pli29DNN7Ye = local2.pli29DNN7Ye + "...";
                                }
                                qm.xJA290GjDmr = false;
                                break;

                            default:
                                break;
                        }
                        break;
                    }
                    text = "";
                    num = 0f;
                    if (num6 != 0)
                    {
                        this.PYT299b9SgA(num2, num6,  ,  );
                        num2 = num4;
                          +=  ;
                        num4--;
                    }
                    else if (qm.pli29DNN7Ye.Length == 1)
                    {
                        num2 = num4 + 1;
                          +=  ;
                    }
                    else
                    {
                        this.stt29GBlyly( ,  ,  , num4);
                        num4--;
                    }
                }
                num4++;
            }
            this.PYT299b9SgA(num2, num4 - num2,  , ((  != HorzAlign.Justify) ||  ) ?   : HorzAlign.Left);
              +=  ;
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void LNN293FYrYl(float  )
        {
            foreach (pY2SJNAAsjmeIPdQYqM qm in this.TIj29hCMkTb)
            {
                qm.oCJ29qfObNH =   - qm.oCJ29qfObNH;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public List<pY2SJNAAsjmeIPdQYqM> N7K29biPB52() => 
            this.TIj29hCMkTb;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void nk629e3A9sm(Graphics  , Font  , Brush  , float  , float  , float  , float  , StringFormat  )
        {
             .GetHeight( );
            StringAlignment alignment =  .Alignment;
            StringAlignment lineAlignment =  .LineAlignment;
             .Alignment = StringAlignment.Near;
             .LineAlignment = StringAlignment.Near;
            try
            {
                foreach (pY2SJNAAsjmeIPdQYqM qm in this.TIj29hCMkTb)
                {
                    if (qm.xJA290GjDmr)
                    {
                         .DrawString(qm.pli29DNN7Ye,  ,  , qm.oCJ29qfObNH +  , qm.L0o29KXAy72 +  ,  );
                    }
                }
            }
            finally
            {
                 .Alignment = alignment;
                 .LineAlignment = lineAlignment;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PYT299b9SgA(int  , int  , float  , HorzAlign  )
        {
            if (  != 0)
            {
                int num = (  +  ) - 1;
                float right = this.TIj29hCMkTb[num].Right;
                if (  == HorzAlign.Justify)
                {
                    float num3 = (  - right) / ((float) (  - 1));
                    float num4 = num3;
                    for (int i = 1; i <  ; i++)
                    {
                        pY2SJNAAsjmeIPdQYqM local2 = this.TIj29hCMkTb[i +  ];
                        local2.oCJ29qfObNH += num4;
                        num4 += num3;
                    }
                }
                else
                {
                    float num6 = 0f;
                    if (  == HorzAlign.Center)
                    {
                        num6 = (  - right) / 2f;
                    }
                    else if (  == HorzAlign.Right)
                    {
                        num6 =   - right;
                    }
                    for (int i = 0; i <  ; i++)
                    {
                        pY2SJNAAsjmeIPdQYqM local3 = this.TIj29hCMkTb[i +  ];
                        local3.oCJ29qfObNH += num6;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void stt29GBlyly(Graphics  , Font  , float  , int  )
        {
            string textElement;
            pY2SJNAAsjmeIPdQYqM qm = this.TIj29hCMkTb[ ];
            TextElementEnumerator textElementEnumerator = StringInfo.GetTextElementEnumerator(qm.pli29DNN7Ye);
            for (string str = ""; textElementEnumerator.MoveNext(); str = str + textElement)
            {
                textElement = textElementEnumerator.GetTextElement();
                SizeF ef =  .MeasureString(str + textElement,  );
                if (ef.Width >  )
                {
                    if (str == "")
                    {
                        str = textElement;
                    }
                    pY2SJNAAsjmeIPdQYqM item = new pY2SJNAAsjmeIPdQYqM(qm.pli29DNN7Ye.Substring(str.Length), qm.z5h29mgY73E + str.Length);
                    qm.pli29DNN7Ye = str;
                    this.TIj29hCMkTb.Insert(  + 1, item);
                    return;
                }
            }
        }
    }
}

