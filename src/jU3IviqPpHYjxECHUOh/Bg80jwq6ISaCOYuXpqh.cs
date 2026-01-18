namespace jU3IviqPpHYjxECHUOh
{
    using GiquxiqxoQIJI87ykVg;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;
    using System.Text;

    internal class Bg80jwq6ISaCOYuXpqh : X2Nm0bqsJUECI6bJ3VH
    {
        public string Rtd2Dq90NAe;
        public string QR72DKJ3vjN;
        public string mgh2DaBAbr5;
        public string VGF2DmZDGva;
        public string awb2D0Jud3Y;
        public string Yim2DPZ1q6N;
        public string vvr2DHuGnsA;
        public string GPf2DxI1GSg;
        public string dHc2DfLWH9E;
        public string KVT2DQIK2yM;
        public string z5G2DdhuVfy;
        public string t6F2D6DQl85;
        public string QKq2DBxakSu;
        public string Xsd2DySGZsN;
        public string kLn2Du8cND0;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Bg80jwq6ISaCOYuXpqh()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Bg80jwq6ISaCOYuXpqh(string  ) : base( )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void frijmg3MGgt(string  )
        {
            string[] separator = new string[] { "\n" };
            foreach (string str in  .Split(separator, StringSplitOptions.RemoveEmptyEntries))
            {
                string[] strArray7 = new string[] { ":" };
                string[] strArray2 = str.Split(strArray7, 2, StringSplitOptions.None);
                string key = strArray2[0];
                if (key != null)
                {
                    int num2;
                    if (<PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x6001b16-1 == null)
                    {
                        Dictionary<string, int> dictionary1 = new Dictionary<string, int>(11);
                        dictionary1.Add("FN", 0);
                        dictionary1.Add("N", 1);
                        dictionary1.Add("TITLE", 2);
                        dictionary1.Add("ORG", 3);
                        dictionary1.Add("URL", 4);
                        dictionary1.Add("TEL;CELL", 5);
                        dictionary1.Add("TEL;WORK;VOICE", 6);
                        dictionary1.Add("TEL;HOME;VOICE", 7);
                        dictionary1.Add("EMAIL;HOME;INTERNET", 8);
                        dictionary1.Add("EMAIL;WORK;INTERNET", 9);
                        dictionary1.Add("ADR", 10);
                        <PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x6001b16-1 = dictionary1;
                    }
                    if (<PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x6001b16-1.TryGetValue(key, out num2))
                    {
                        switch (num2)
                        {
                            case 0:
                                this.vvr2DHuGnsA = strArray2[1];
                                break;

                            case 1:
                            {
                                string[] strArray8 = new string[] { ";" };
                                string[] strArray3 = strArray2[1].Split(strArray8, StringSplitOptions.None);
                                this.QR72DKJ3vjN = strArray3[0];
                                this.Rtd2Dq90NAe = strArray3[1];
                                break;
                            }
                            case 2:
                                this.GPf2DxI1GSg = strArray2[1];
                                break;

                            case 3:
                                this.dHc2DfLWH9E = strArray2[1];
                                break;

                            case 4:
                                this.KVT2DQIK2yM = strArray2[1];
                                break;

                            case 5:
                                this.z5G2DdhuVfy = strArray2[1];
                                break;

                            case 6:
                                this.t6F2D6DQl85 = strArray2[1];
                                break;

                            case 7:
                                this.QKq2DBxakSu = strArray2[1];
                                break;

                            case 8:
                                this.Xsd2DySGZsN = strArray2[1];
                                break;

                            case 9:
                                this.kLn2Du8cND0 = strArray2[1];
                                break;

                            case 10:
                            {
                                string[] strArray9 = new string[] { ";" };
                                string[] strArray4 = strArray2[1].Split(strArray9, StringSplitOptions.None);
                                this.mgh2DaBAbr5 = strArray4[2];
                                this.awb2D0Jud3Y = strArray4[3];
                                this.VGF2DmZDGva = strArray4[5];
                                this.Yim2DPZ1q6N = strArray4[6];
                                break;
                            }
                            default:
                                break;
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string v2S2DDhmlRy(string  , string  ) => 
            ((  == null) || (  == "")) ? "" : (  +   + "\n");

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string zvrjmiok5lI()
        {
            StringBuilder builder = new StringBuilder("BEGIN:VCARD\nVERSION:2.1\n");
            if (((this.Rtd2Dq90NAe != null) && (this.Rtd2Dq90NAe != "")) || ((this.QR72DKJ3vjN != null) && (this.QR72DKJ3vjN != "")))
            {
                builder.Append("FN:" + this.Rtd2Dq90NAe + " " + this.QR72DKJ3vjN + "\n");
                builder.Append("N:" + this.QR72DKJ3vjN + ";" + this.Rtd2Dq90NAe + "\n");
            }
            builder.Append(this.v2S2DDhmlRy("TITLE:", this.GPf2DxI1GSg));
            builder.Append(this.v2S2DDhmlRy("ORG:", this.dHc2DfLWH9E));
            builder.Append(this.v2S2DDhmlRy("URL:", this.KVT2DQIK2yM));
            builder.Append(this.v2S2DDhmlRy("TEL;CELL:", this.z5G2DdhuVfy));
            builder.Append(this.v2S2DDhmlRy("TEL;WORK;VOICE:", this.t6F2D6DQl85));
            builder.Append(this.v2S2DDhmlRy("TEL;HOME;VOICE:", this.QKq2DBxakSu));
            builder.Append(this.v2S2DDhmlRy("EMAIL;HOME;INTERNET:", this.Xsd2DySGZsN));
            builder.Append(this.v2S2DDhmlRy("EMAIL;WORK;INTERNET:", this.kLn2Du8cND0));
            if ((((this.mgh2DaBAbr5 != null) && (this.mgh2DaBAbr5 != "")) || (((this.VGF2DmZDGva != null) && (this.VGF2DmZDGva != "")) || ((this.awb2D0Jud3Y != null) && (this.awb2D0Jud3Y != "")))) || ((this.Yim2DPZ1q6N != null) && (this.Yim2DPZ1q6N != "")))
            {
                builder.Append("ADR:;;" + this.mgh2DaBAbr5 + ";" + this.awb2D0Jud3Y + ";;" + this.VGF2DmZDGva + ";" + this.Yim2DPZ1q6N + "\n");
            }
            builder.Append("END:VCARD");
            return builder.ToString();
        }
    }
}

