namespace cw3pBFaoCehxRMpKYZV
{
    using FastReport.Format;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Globalization;
    using System.Runtime.CompilerServices;

    internal class VgpLLmaDCl8QJjobKhi : TypeConverter
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool CanConvertFrom(ITypeDescriptorContext  , Type  ) => 
            !(  == typeof(string)) ? base.CanConvertFrom( ,  ) : true;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool CanConvertTo(ITypeDescriptorContext  , Type  ) => 
            !(  == typeof(string)) ? base.CanConvertTo( ,  ) : true;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object ConvertFrom(ITypeDescriptorContext  , CultureInfo  , object  )
        {
            if (!(  is string))
            {
                return base.ConvertFrom( ,  ,  );
            }
            FormatBase base2 = null;
            string key = (string)  ;
            if (key != null)
            {
                int num;
                if (<PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x60020f4-1 == null)
                {
                    Dictionary<string, int> dictionary1 = new Dictionary<string, int>(8);
                    dictionary1.Add("Boolean", 0);
                    dictionary1.Add("Currency", 1);
                    dictionary1.Add("Custom", 2);
                    dictionary1.Add("Date", 3);
                    dictionary1.Add("General", 4);
                    dictionary1.Add("Number", 5);
                    dictionary1.Add("Percent", 6);
                    dictionary1.Add("Time", 7);
                    <PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x60020f4-1 = dictionary1;
                }
                if (<PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x60020f4-1.TryGetValue(key, out num))
                {
                    switch (num)
                    {
                        case 0:
                            base2 = new BooleanFormat();
                            break;

                        case 1:
                            base2 = new CurrencyFormat();
                            break;

                        case 2:
                            base2 = new CustomFormat();
                            break;

                        case 3:
                            base2 = new DateFormat();
                            break;

                        case 4:
                            base2 = new GeneralFormat();
                            break;

                        case 5:
                            base2 = new NumberFormat();
                            break;

                        case 6:
                            base2 = new PercentFormat();
                            break;

                        case 7:
                            base2 = new TimeFormat();
                            break;

                        default:
                            break;
                    }
                }
            }
            return base2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object ConvertTo(ITypeDescriptorContext  , CultureInfo  , object  , Type  )
        {
            if (!(  == typeof(string)))
            {
                return base.ConvertTo( ,  ,  ,  );
            }
            FormatBase base2 =   as FormatBase;
            return ((base2 != null) ? base2.Name : "");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext  , object  , Attribute[]  ) => 
            TypeDescriptor.GetProperties( ,  );

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool GetPropertiesSupported(ITypeDescriptorContext  ) => 
            true;
    }
}

