namespace ml27g4WJoxAZ25PusbB
{
    using FastReport.Utils;
    using System;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Text;

    internal class Pkd9g4WFCQ97BjR0nJa
    {
        private StreamReader s2WIf3vX6Gg;
        private Stream wZ3IfWcMkCu;
        private string urWIfeiypyL;
        private int r9XIfboMYSI;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Pkd9g4WFCQ97BjR0nJa(Stream  )
        {
            this.wZ3IfWcMkCu =  ;
            this.s2WIf3vX6Gg = new StreamReader(this.wZ3IfWcMkCu, Encoding.UTF8);
            this.urWIfeiypyL = "";
            this.r9XIfboMYSI = -1;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private pIc1oqW22sOY49KRCNv aUqIfCwi6g9(XmlItem  )
        {
            StringBuilder builder = new StringBuilder();
            oMd0H9WfM1TnUAbqV1V qvv = (oMd0H9WfM1TnUAbqV1V) 0;
            int num = 0;
            int length = 0;
            while (true)
            {
                int num3 = (this.r9XIfboMYSI == -1) ? this.s2WIf3vX6Gg.Read() : this.r9XIfboMYSI;
                this.r9XIfboMYSI = -1;
                if (num3 == -1)
                {
                    this.NyDIfU4bWuX();
                }
                if (qvv == ((oMd0H9WfM1TnUAbqV1V) 0))
                {
                    if (num3 == 60)
                    {
                        qvv = (oMd0H9WfM1TnUAbqV1V) 1;
                    }
                }
                else if (qvv != ((oMd0H9WfM1TnUAbqV1V) 1))
                {
                    if (qvv == ((oMd0H9WfM1TnUAbqV1V) 2))
                    {
                        if (num != 2)
                        {
                            num = (num3 != 0x2d) ? 0 : (num + 1);
                        }
                        else if (num3 == 0x3e)
                        {
                            qvv = (oMd0H9WfM1TnUAbqV1V) 0;
                        }
                    }
                }
                else
                {
                    if (num3 == 0x3e)
                    {
                        qvv = (oMd0H9WfM1TnUAbqV1V) 4;
                        if (builder[builder.Length - 1] == ' ')
                        {
                            builder.Length--;
                        }
                        pIc1oqW22sOY49KRCNv nv = (pIc1oqW22sOY49KRCNv) 0;
                        if (builder[0] == '/')
                        {
                            builder.Remove(0, 1);
                            nv = (pIc1oqW22sOY49KRCNv) 1;
                        }
                        else if (builder[builder.Length - 1] == '/')
                        {
                            builder.Length--;
                            nv = (pIc1oqW22sOY49KRCNv) 2;
                        }
                        string str = builder.ToString();
                        length = str.IndexOf(" ");
                        if (length != -1)
                        {
                             .Name = str.Substring(0, length);
                             .Text = str.Substring(length + 1);
                        }
                        else
                        {
                             .Name = str;
                             .Text = "";
                        }
                        return nv;
                    }
                    if (num3 == 60)
                    {
                        this.NyDIfU4bWuX();
                    }
                    else
                    {
                        builder.Append((char) num3);
                        if (((length + 1) == 3) && ((builder[0] == '!') && ((builder[1] == '-') && (builder[2] == '-'))))
                        {
                            qvv = (oMd0H9WfM1TnUAbqV1V) 2;
                            num = 0;
                            length = 0;
                            builder.Length = 0;
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cDCIf9n5ht2()
        {
            XmlItem item = new XmlItem();
            this.aUqIfCwi6g9(item);
            if (item.Name.IndexOf("?xml") != 0)
            {
                this.NyDIfU4bWuX();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool CRoIfj0nh3I(XmlItem  )
        {
            StringBuilder builder = new StringBuilder();
            oMd0H9WfM1TnUAbqV1V qvv = (oMd0H9WfM1TnUAbqV1V) 0;
            string str = "</" + this.urWIfeiypyL + ">";
            int length = str.Length;
            while (true)
            {
                int num2 = this.s2WIf3vX6Gg.Read();
                if (num2 == -1)
                {
                    this.NyDIfU4bWuX();
                }
                builder.Append((char) num2);
                if (qvv == ((oMd0H9WfM1TnUAbqV1V) 0))
                {
                    if (num2 == 60)
                    {
                        this.r9XIfboMYSI = 60;
                        return false;
                    }
                    if ((num2 != 0x20) && ((num2 != 13) && ((num2 != 10) && (num2 != 9))))
                    {
                        qvv = (oMd0H9WfM1TnUAbqV1V) 3;
                    }
                }
                else if ((qvv == ((oMd0H9WfM1TnUAbqV1V) 3)) && (builder.Length >= length))
                {
                    bool flag = true;
                    int num3 = 0;
                    while (true)
                    {
                        if (num3 < length)
                        {
                            if (builder[(builder.Length - length) + num3] == str[num3])
                            {
                                num3++;
                                continue;
                            }
                            flag = false;
                        }
                        if (!flag)
                        {
                            break;
                        }
                        builder.Length -= length;
                         .Value = builder.ToString();
                        return true;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool NMDIfE2ykmp(XmlItem  )
        {
            pIc1oqW22sOY49KRCNv nv = this.aUqIfCwi6g9( );
            this.urWIfeiypyL =  .Name;
            if (nv == ((pIc1oqW22sOY49KRCNv) 1))
            {
                return true;
            }
            if (nv == ((pIc1oqW22sOY49KRCNv) 2))
            {
                return false;
            }
            if (this.CRoIfj0nh3I( ))
            {
                return false;
            }
            bool flag = false;
            while (true)
            {
                XmlItem item = new XmlItem();
                flag = this.NMDIfE2ykmp(item);
                if (!flag)
                {
                     .AddItem(item);
                }
                else
                {
                    item.Dispose();
                }
                if (flag)
                {
                    if ((this.urWIfeiypyL != "") && (string.Compare(this.urWIfeiypyL,  .Name, true) != 0))
                    {
                        this.NyDIfU4bWuX();
                    }
                    return false;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NyDIfU4bWuX()
        {
            throw new FileFormatException();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void x1iIfGcj6qK(XmlItem  )
        {
            this.cDCIf9n5ht2();
            this.NMDIfE2ykmp( );
        }

        private enum oMd0H9WfM1TnUAbqV1V
        {
        }

        private enum pIc1oqW22sOY49KRCNv
        {
        }
    }
}

