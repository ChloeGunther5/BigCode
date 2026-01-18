namespace FastReport
{
    using System;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;

    [StructLayout(LayoutKind.Sequential)]
    public struct Variant : IConvertible
    {
        private object tNE2c17DIiw;
        private static char nds2cOiOjx9;
        [MethodImpl(MethodImplOptions.NoInlining)]
        public Variant(object value)
        {
            if (value == DBNull.Value)
            {
                value = null;
            }
            if ((value != null) && (value.GetType() == typeof(Variant)))
            {
                this.tNE2c17DIiw = ((Variant) value).Value;
            }
            else
            {
                this.tNE2c17DIiw = value;
            }
        }

        public object Value =>
            this.tNE2c17DIiw;
        public System.Type Type =>
            this.tNE2c17DIiw?.GetType();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public TypeCode GetTypeCode() => 
            System.Type.GetTypeCode(this.Type);

        private string String =>
            this.tNE2c17DIiw.ToString();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public object ToType(System.Type type) => 
            this.Oie2cicFfBr(type, false, null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public object ToType(System.Type type, IFormatProvider provider) => 
            this.Oie2cicFfBr(type, false, provider);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private object X9F2cMR2DTa(System.Type  , bool  ) => 
            this.Oie2cicFfBr( ,  , null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private object Oie2cicFfBr(System.Type  , bool  , IFormatProvider  )
        {
            object obj2;
            MethodInfo[] methods;
            int num;
            if (  == this.Type)
            {
                return this.tNE2c17DIiw;
            }
            if (!  && (  == null))
            {
                return this.Aow2cSafOQQ( );
            }
            try
            {
                obj2 = (  == null) ? Convert.ChangeType(this.tNE2c17DIiw,  ) : Convert.ChangeType(this.tNE2c17DIiw,  ,  );
            }
            catch
            {
                methods = this.Type.GetMethods();
                num = 0;
                goto TR_000E;
            }
            return obj2;
        TR_0005:
            num++;
        TR_000E:
            while (true)
            {
                if (num >= methods.Length)
                {
                    if ( )
                    {
                        throw new InvalidCastException("Cannot determine conversion method.");
                    }
                    return this.Aow2cSafOQQ( );
                }
                MethodInfo info = methods[num];
                if (info.Name.ToLower() == ("to" +  .Name.ToLower()))
                {
                    try
                    {
                        if ((  == null) || ((info.GetParameters().Length != 1) || !info.GetParameters()[0].ParameterType.IsSubclassOf(typeof(IFormatProvider))))
                        {
                            obj2 = info.Invoke(this.tNE2c17DIiw, new object[0]);
                        }
                        else
                        {
                            object[] parameters = new object[] {   };
                            obj2 = info.Invoke(this.tNE2c17DIiw, parameters);
                        }
                    }
                    catch
                    {
                        goto TR_0005;
                    }
                    break;
                }
                goto TR_0005;
            }
            return obj2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private object Aow2cSafOQQ(System.Type  )
        {
            System.Type type =  ;
            return (!(type == typeof(bool)) ? (!(type == typeof(string)) ? (!(type == typeof(char)) ? (!(type == typeof(byte)) ? (!(type == typeof(short)) ? (!(type == typeof(int)) ? (!(type == typeof(long)) ? (!(type == typeof(sbyte)) ? (!(type == typeof(ushort)) ? (!(type == typeof(uint)) ? (!(type == typeof(ulong)) ? (!(type == typeof(float)) ? (!(type == typeof(double)) ? (!(type == typeof(decimal)) ? (!(type == typeof(DateTime)) ? (!(type == typeof(TimeSpan)) ? this.X9F2cMR2DTa( , true) : this.ToTimeSpan()) : this.ToDateTime()) : this.ToDecimal()) : this.ToDouble()) : this.ToSingle()) : this.ToUInt64()) : this.ToUInt32()) : this.ToUInt16()) : this.ToSByte()) : this.ToInt64()) : this.ToInt32()) : this.ToInt16()) : this.ToByte()) : this.ToChar()) : this.ToString()) : this.ToBoolean());
        }

        public bool ImplementsIConvertible =>
            this.Type.IsSubclassOf(typeof(IConvertible));
        public bool IsNumeric
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                System.Type type = this.Type;
                return ((type == typeof(byte)) || ((type == typeof(sbyte)) || ((type == typeof(short)) || ((type == typeof(int)) || ((type == typeof(long)) || ((type == typeof(ushort)) || ((type == typeof(uint)) || ((type == typeof(ulong)) || ((type == typeof(float)) || ((type == typeof(double)) || (type == typeof(decimal))))))))))));
            }
        }
        public bool IsNumberable
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                bool flag;
                if (this.IsNumeric)
                {
                    return true;
                }
                System.Type type = this.Type;
                if (type == typeof(bool))
                {
                    return true;
                }
                if ((type != typeof(string)) && !(type == typeof(char)))
                {
                    return false;
                }
                try
                {
                    char[] chArray = this.ToString().ToCharArray();
                    int index = 0;
                    while (true)
                    {
                        if (index >= chArray.Length)
                        {
                            flag = true;
                        }
                        else
                        {
                            char c = chArray[index];
                            if (char.IsDigit(c) || (c == nds2cOiOjx9))
                            {
                                index++;
                                continue;
                            }
                            flag = false;
                        }
                        break;
                    }
                }
                catch
                {
                    flag = false;
                }
                return flag;
            }
        }
        public bool IsDate
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                System.Type type = this.Type;
                if (type == typeof(DateTime))
                {
                    return true;
                }
                if (type == typeof(string))
                {
                    try
                    {
                        bool flag;
                        if (this.ToString().Length < 6)
                        {
                            flag = false;
                        }
                        else
                        {
                            DateTime.Parse(this.ToString());
                            flag = true;
                        }
                        return flag;
                    }
                    catch
                    {
                    }
                }
                return false;
            }
        }
        public bool IsTimeSpan =>
            this.Type == typeof(TimeSpan);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool ToBoolean() => 
            (this.tNE2c17DIiw != null) ? (!(this.Type == typeof(bool)) ? CBln(this.tNE2c17DIiw) : ((bool) this.tNE2c17DIiw)) : false;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool ToBoolean(IFormatProvider formatProvider) => 
            (bool) this.Oie2cicFfBr(typeof(bool), false, formatProvider);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public byte ToByte()
        {
            if (this.tNE2c17DIiw == null)
            {
                return 0;
            }
            System.Type type = this.Type;
            return (!(type == typeof(byte)) ? (((type == typeof(string)) || (type == typeof(char))) ? byte.Parse(this.tNE2c17DIiw.ToString()) : (!(type == typeof(bool)) ? (!(type == typeof(DateTime)) ? (!(type == typeof(TimeSpan)) ? ((byte) this.X9F2cMR2DTa(typeof(byte), true)) : ((byte) ((TimeSpan) this.tNE2c17DIiw).Ticks)) : ((byte) ((DateTime) this.tNE2c17DIiw).Ticks)) : (!((bool) this.tNE2c17DIiw) ? 0 : 1))) : ((byte) this.tNE2c17DIiw));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public byte ToByte(IFormatProvider formatProvider) => 
            (byte) this.Oie2cicFfBr(typeof(byte), false, formatProvider);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public short ToInt16()
        {
            if (this.tNE2c17DIiw == null)
            {
                return 0;
            }
            System.Type type = this.Type;
            return (!(type == typeof(short)) ? (((type == typeof(string)) || (type == typeof(char))) ? short.Parse(this.tNE2c17DIiw.ToString()) : (!(type == typeof(bool)) ? (!(type == typeof(DateTime)) ? (!(type == typeof(TimeSpan)) ? ((short) this.X9F2cMR2DTa(typeof(short), true)) : ((short) ((TimeSpan) this.tNE2c17DIiw).Ticks)) : ((short) ((DateTime) this.tNE2c17DIiw).Ticks)) : (!((bool) this.tNE2c17DIiw) ? 0 : 1))) : ((short) this.tNE2c17DIiw));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public short ToInt16(IFormatProvider formatProvider) => 
            (short) this.Oie2cicFfBr(typeof(short), false, formatProvider);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int ToInt32()
        {
            if (this.tNE2c17DIiw == null)
            {
                return 0;
            }
            System.Type type = this.Type;
            return (!(type == typeof(int)) ? (((type == typeof(string)) || (type == typeof(char))) ? int.Parse(this.tNE2c17DIiw.ToString()) : (!(type == typeof(bool)) ? (!(type == typeof(DateTime)) ? (!(type == typeof(TimeSpan)) ? ((int) this.X9F2cMR2DTa(typeof(int), true)) : ((int) ((TimeSpan) this.tNE2c17DIiw).Ticks)) : ((int) ((DateTime) this.tNE2c17DIiw).Ticks)) : (!((bool) this.tNE2c17DIiw) ? 0 : 1))) : ((int) this.tNE2c17DIiw));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int ToInt32(IFormatProvider formatProvider) => 
            (int) this.Oie2cicFfBr(typeof(int), false, formatProvider);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public long ToInt64()
        {
            if (this.tNE2c17DIiw == null)
            {
                return 0L;
            }
            System.Type type = this.Type;
            return (!(type == typeof(long)) ? (((type == typeof(string)) || (type == typeof(char))) ? long.Parse(this.tNE2c17DIiw.ToString()) : (!(type == typeof(bool)) ? (!(type == typeof(DateTime)) ? (!(type == typeof(TimeSpan)) ? ((long) this.X9F2cMR2DTa(typeof(long), true)) : ((TimeSpan) this.tNE2c17DIiw).Ticks) : ((DateTime) this.tNE2c17DIiw).Ticks) : (!((bool) this.tNE2c17DIiw) ? 0L : 1L))) : ((long) this.tNE2c17DIiw));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public long ToInt64(IFormatProvider formatProvider) => 
            (long) this.Oie2cicFfBr(typeof(long), false, formatProvider);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public double ToDouble()
        {
            if (this.tNE2c17DIiw == null)
            {
                return 0.0;
            }
            System.Type type = this.Type;
            return (!(type == typeof(double)) ? (((type == typeof(string)) || (type == typeof(char))) ? double.Parse(this.tNE2c17DIiw.ToString()) : (!(type == typeof(bool)) ? (!(type == typeof(DateTime)) ? (!(type == typeof(TimeSpan)) ? ((double) this.X9F2cMR2DTa(typeof(double), true)) : ((double) ((TimeSpan) this.tNE2c17DIiw).Ticks)) : ((double) ((DateTime) this.tNE2c17DIiw).Ticks)) : (!((bool) this.tNE2c17DIiw) ? 0.0 : 1.0))) : ((double) this.tNE2c17DIiw));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public double ToDouble(IFormatProvider formatProvider) => 
            (double) this.Oie2cicFfBr(typeof(double), false, formatProvider);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float ToSingle()
        {
            if (this.tNE2c17DIiw == null)
            {
                return 0f;
            }
            System.Type type = this.Type;
            return (!(type == typeof(float)) ? (((type == typeof(string)) || (type == typeof(char))) ? float.Parse(this.tNE2c17DIiw.ToString()) : (!(type == typeof(bool)) ? (!(type == typeof(DateTime)) ? (!(type == typeof(TimeSpan)) ? ((float) this.X9F2cMR2DTa(typeof(float), true)) : ((float) ((TimeSpan) this.tNE2c17DIiw).Ticks)) : ((float) ((DateTime) this.tNE2c17DIiw).Ticks)) : (!((bool) this.tNE2c17DIiw) ? 0f : 1f))) : ((float) this.tNE2c17DIiw));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float ToSingle(IFormatProvider formatProvider) => 
            (float) this.Oie2cicFfBr(typeof(float), false, formatProvider);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public decimal ToDecimal()
        {
            if (this.tNE2c17DIiw == null)
            {
                return 0M;
            }
            System.Type type = this.Type;
            return (!(type == typeof(decimal)) ? (((type == typeof(string)) || (type == typeof(char))) ? decimal.Parse(this.tNE2c17DIiw.ToString()) : (!(type == typeof(bool)) ? (!(type == typeof(DateTime)) ? (!(type == typeof(TimeSpan)) ? ((decimal) this.X9F2cMR2DTa(typeof(decimal), true)) : ((TimeSpan) this.tNE2c17DIiw).Ticks) : ((DateTime) this.tNE2c17DIiw).Ticks) : (!((bool) this.tNE2c17DIiw) ? 0M : 1M))) : ((decimal) this.tNE2c17DIiw));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public decimal ToDecimal(IFormatProvider formatProvider) => 
            (decimal) this.Oie2cicFfBr(typeof(decimal), false, formatProvider);

        [MethodImpl(MethodImplOptions.NoInlining), CLSCompliant(false)]
        public sbyte ToSByte()
        {
            if (this.tNE2c17DIiw == null)
            {
                return 0;
            }
            System.Type type = this.Type;
            return (!(type == typeof(sbyte)) ? (((type == typeof(string)) || (type == typeof(char))) ? sbyte.Parse(this.tNE2c17DIiw.ToString()) : (!(type == typeof(bool)) ? (!(type == typeof(DateTime)) ? (!(type == typeof(TimeSpan)) ? ((sbyte) this.X9F2cMR2DTa(typeof(sbyte), true)) : ((sbyte) ((TimeSpan) this.tNE2c17DIiw).Ticks)) : ((sbyte) ((DateTime) this.tNE2c17DIiw).Ticks)) : (!((bool) this.tNE2c17DIiw) ? 0 : 1))) : ((sbyte) this.tNE2c17DIiw));
        }

        [MethodImpl(MethodImplOptions.NoInlining), CLSCompliant(false)]
        public sbyte ToSByte(IFormatProvider formatProvider) => 
            (sbyte) this.Oie2cicFfBr(typeof(sbyte), false, formatProvider);

        [MethodImpl(MethodImplOptions.NoInlining), CLSCompliant(false)]
        public ushort ToUInt16()
        {
            if (this.tNE2c17DIiw == null)
            {
                return 0;
            }
            System.Type type = this.Type;
            return (!(type == typeof(ushort)) ? (((type == typeof(string)) || (type == typeof(char))) ? ushort.Parse(this.tNE2c17DIiw.ToString()) : (!(type == typeof(bool)) ? (!(type == typeof(DateTime)) ? (!(type == typeof(TimeSpan)) ? ((ushort) this.X9F2cMR2DTa(typeof(ushort), true)) : ((ushort) ((TimeSpan) this.tNE2c17DIiw).Ticks)) : ((ushort) ((DateTime) this.tNE2c17DIiw).Ticks)) : (!((bool) this.tNE2c17DIiw) ? 0 : 1))) : ((ushort) this.tNE2c17DIiw));
        }

        [MethodImpl(MethodImplOptions.NoInlining), CLSCompliant(false)]
        public ushort ToUInt16(IFormatProvider formatProvider) => 
            (ushort) this.Oie2cicFfBr(typeof(ushort), false, formatProvider);

        [MethodImpl(MethodImplOptions.NoInlining), CLSCompliant(false)]
        public uint ToUInt32()
        {
            if (this.tNE2c17DIiw == null)
            {
                return 0;
            }
            System.Type type = this.Type;
            return (!(type == typeof(uint)) ? (((type == typeof(string)) || (type == typeof(char))) ? uint.Parse(this.tNE2c17DIiw.ToString()) : (!(type == typeof(bool)) ? (!(type == typeof(DateTime)) ? (!(type == typeof(TimeSpan)) ? ((uint) this.X9F2cMR2DTa(typeof(uint), true)) : ((uint) ((TimeSpan) this.tNE2c17DIiw).Ticks)) : ((uint) ((DateTime) this.tNE2c17DIiw).Ticks)) : (!((bool) this.tNE2c17DIiw) ? 0 : 1))) : ((uint) this.tNE2c17DIiw));
        }

        [MethodImpl(MethodImplOptions.NoInlining), CLSCompliant(false)]
        public uint ToUInt32(IFormatProvider formatProvider) => 
            (uint) this.Oie2cicFfBr(typeof(uint), false, formatProvider);

        [MethodImpl(MethodImplOptions.NoInlining), CLSCompliant(false)]
        public ulong ToUInt64()
        {
            if (this.tNE2c17DIiw == null)
            {
                return 0UL;
            }
            System.Type type = this.Type;
            return (!(type == typeof(ulong)) ? (((type == typeof(string)) || (type == typeof(char))) ? ulong.Parse(this.tNE2c17DIiw.ToString()) : (!(type == typeof(bool)) ? (!(type == typeof(DateTime)) ? (!(type == typeof(TimeSpan)) ? ((ulong) this.X9F2cMR2DTa(typeof(ulong), true)) : ((ulong) ((TimeSpan) this.tNE2c17DIiw).Ticks)) : ((ulong) ((DateTime) this.tNE2c17DIiw).Ticks)) : (!((bool) this.tNE2c17DIiw) ? 0UL : 1UL))) : ((ulong) this.tNE2c17DIiw));
        }

        [MethodImpl(MethodImplOptions.NoInlining), CLSCompliant(false)]
        public ulong ToUInt64(IFormatProvider formatProvider) => 
            (ulong) this.Oie2cicFfBr(typeof(ulong), false, formatProvider);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DateTime ToDateTime()
        {
            if (this.tNE2c17DIiw == null)
            {
                return DateTime.MinValue;
            }
            System.Type type = this.Type;
            return (!(type == typeof(DateTime)) ? (!(type == typeof(TimeSpan)) ? ((((type != typeof(string)) && (type != typeof(char))) || !this.IsDate) ? (!this.IsNumberable ? ((DateTime) this.X9F2cMR2DTa(typeof(DateTime), true)) : new DateTime(this.ToInt64())) : DateTime.Parse(this.tNE2c17DIiw.ToString())) : new DateTime(((TimeSpan) this.tNE2c17DIiw).Ticks)) : ((DateTime) this.tNE2c17DIiw));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DateTime ToDateTime(IFormatProvider formatProvider) => 
            (DateTime) this.Oie2cicFfBr(typeof(DateTime), false, formatProvider);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public TimeSpan ToTimeSpan()
        {
            if (this.tNE2c17DIiw == null)
            {
                return TimeSpan.MinValue;
            }
            System.Type type = this.Type;
            return (!(type == typeof(TimeSpan)) ? (!(type == typeof(DateTime)) ? ((((type != typeof(string)) && (type != typeof(char))) || !this.IsDate) ? (!this.IsNumberable ? ((TimeSpan) this.X9F2cMR2DTa(typeof(TimeSpan), true)) : new TimeSpan(this.ToInt64())) : new TimeSpan(DateTime.Parse(this.tNE2c17DIiw.ToString()).Ticks)) : new TimeSpan(((DateTime) this.tNE2c17DIiw).Ticks)) : ((TimeSpan) this.tNE2c17DIiw));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public TimeSpan ToTimeSpan(IFormatProvider formatProvider) => 
            (TimeSpan) this.Oie2cicFfBr(typeof(TimeSpan), false, formatProvider);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public char ToChar()
        {
            char ch;
            if (this.tNE2c17DIiw == null)
            {
                return '\0';
            }
            System.Type type = this.Type;
            if (type == typeof(char))
            {
                return (char) this.tNE2c17DIiw;
            }
            if ((type == typeof(float)) || ((type == typeof(double)) || (type == typeof(decimal))))
            {
                return (char) this.ToInt32();
            }
            if (type == typeof(string))
            {
                return char.Parse((string) this.tNE2c17DIiw);
            }
            if (type == typeof(bool))
            {
                return (!((bool) this.tNE2c17DIiw) ? '0' : '1');
            }
            try
            {
                ch = (char) this.X9F2cMR2DTa(typeof(char), true);
            }
            catch
            {
                try
                {
                    ch = char.Parse(this.tNE2c17DIiw.ToString());
                }
                catch
                {
                    try
                    {
                        ch = this.tNE2c17DIiw.ToString().ToCharArray()[0];
                    }
                    catch
                    {
                        throw new InvalidCastException();
                    }
                }
            }
            return ch;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public char ToChar(IFormatProvider formatProvider) => 
            (char) this.Oie2cicFfBr(typeof(char), false, formatProvider);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static object MOg2c7TEFVu(jFsEoUad7qYC5MEuQbq  , object  , object  )
        {
            object obj2 = null;
            Variant variant = new Variant( );
            Variant variant2 = new Variant( );
            if (variant.IsNumberable && variant2.IsNumberable)
            {
                double num = variant.ToDouble();
                double num2 = variant2.ToDouble();
                long num3 = (long) num;
                long num4 = (long) num2;
                System.Type type = variant.Type;
                switch ( )
                {
                    case ((jFsEoUad7qYC5MEuQbq) 0):
                        num += num2;
                        break;

                    case ((jFsEoUad7qYC5MEuQbq) 1):
                        num -= num2;
                        break;

                    case ((jFsEoUad7qYC5MEuQbq) 2):
                        num *= num2;
                        break;

                    case ((jFsEoUad7qYC5MEuQbq) 3):
                        num /= num2;
                        break;

                    case ((jFsEoUad7qYC5MEuQbq) 4):
                        num = num % num2;
                        break;

                    case ((jFsEoUad7qYC5MEuQbq) 5):
                        num = num3 & num4;
                        break;

                    case ((jFsEoUad7qYC5MEuQbq) 6):
                        num = num3 | num4;
                        break;

                    default:
                        break;
                }
                if (!variant.IsNumeric)
                {
                    obj2 = new Variant(num).ToType(variant.Type);
                }
                else
                {
                    bool flag = !(num == Math.Round(num, 0));
                    bool flag2 = false;
                    bool flag3 = false;
                    bool flag4 = ((type == typeof(sbyte)) || ((type == typeof(short)) || ((type == typeof(int)) || ((type == typeof(long)) || ((type == typeof(float)) || (type == typeof(double))))))) || (type == typeof(decimal));
                    if (((type == typeof(byte)) && ((num < 0.0) || (num > 255.0))) || (((type == typeof(sbyte)) && ((num < -128.0) || (num > 127.0))) || (((type == typeof(short)) && ((num < -32768.0) || (num > 32767.0))) || (((type == typeof(ushort)) && ((num < 0.0) || (num > 65535.0))) || (((type == typeof(int)) && ((num < -2147483648.0) || (num > 2147483647.0))) || (((type == typeof(uint)) && ((num < 0.0) || (num > 4294967295))) || (((type == typeof(long)) && ((num < -9.2233720368547758E+18) || (num > 9.2233720368547758E+18))) || (((type == typeof(ulong)) && ((num < 0.0) || (num > 1.8446744073709552E+19))) || (((type == typeof(float)) && ((num < -3.4028234663852886E+38) || (num > 3.4028234663852886E+38))) || ((type == typeof(decimal)) && ((num < -7.9228162514264338E+28) || (num > 7.9228162514264338E+28))))))))))))
                    {
                        flag2 = true;
                    }
                    if (flag && ((type == typeof(byte)) || ((type == typeof(sbyte)) || ((type == typeof(short)) || ((type == typeof(ushort)) || ((type == typeof(int)) || ((type == typeof(uint)) || ((type == typeof(long)) || (type == typeof(ulong))))))))))
                    {
                        flag3 = true;
                    }
                    if (flag3)
                    {
                        obj2 = ((num < -7.9228162514264338E+28) || (num > 7.9228162514264338E+28)) ? ((object) num) : (((((float) num) < float.MinValue) || (num > 3.4028234663852886E+38)) ? ((object) ((decimal) num)) : ((object) ((float) num)));
                    }
                    else if (!flag2)
                    {
                        obj2 = Convert.ChangeType(num, variant.Type);
                    }
                    else if ((type != typeof(byte)) && ((type != typeof(sbyte)) && ((type != typeof(short)) && ((type != typeof(ushort)) && ((type != typeof(int)) && ((type != typeof(uint)) && ((type != typeof(long)) && (type != typeof(ulong)))))))))
                    {
                        obj2 = num;
                    }
                    else if ((num >= 0.0) && !flag4)
                    {
                        ulong maxValue = ulong.MaxValue;
                        if (type == typeof(byte))
                        {
                            maxValue = 0xffUL;
                        }
                        if (type == typeof(ushort))
                        {
                            maxValue = 0xffffUL;
                        }
                        if (type == typeof(uint))
                        {
                            maxValue = 0xffffffffUL;
                        }
                        if ((num < 0.0) || ((num > 1.8446744073709552E+19) || (maxValue > ulong.MaxValue)))
                        {
                            obj2 = num;
                        }
                        else if ((num < 0.0) || ((num > 4294967295) || (maxValue > 0xffffffffUL)))
                        {
                            obj2 = (ulong) num;
                        }
                        else if ((num < 0.0) || ((num > 65535.0) || (maxValue > 0xffffL)))
                        {
                            obj2 = (uint) num;
                        }
                        else if ((num < 0.0) || ((num > 255.0) || (maxValue > 0xffL)))
                        {
                            obj2 = (ushort) num;
                        }
                    }
                    else
                    {
                        long num5 = -9223372036854775808L;
                        long num6 = 0x7fffffffffffffffL;
                        if (type == typeof(sbyte))
                        {
                            num5 = -128;
                            num6 = 0x7f;
                        }
                        if (type == typeof(short))
                        {
                            num5 = -32768L;
                            num6 = 0x7fffL;
                        }
                        if (type == typeof(int))
                        {
                            num5 = -2147483648L;
                            num6 = 0x7fffffffL;
                        }
                        if ((num < -9.2233720368547758E+18) || ((num > 9.2233720368547758E+18) || ((num5 < -9223372036854775808L) || (num6 > 0x7fffffffffffffffL))))
                        {
                            obj2 = num;
                        }
                        else if ((num < -2147483648.0) || ((num > 2147483647.0) || ((num5 < -2147483648L) || (num6 > 0x7fffffffL))))
                        {
                            obj2 = (long) num;
                        }
                        else if ((num < -32768.0) || ((num > 32767.0) || ((num5 < -32768L) || (num6 > 0x7fffL))))
                        {
                            obj2 = (int) num;
                        }
                        else if ((num < -128.0) || ((num > 127.0) || ((num5 < -128) || (num6 > 0x7f))))
                        {
                            obj2 = (short) num;
                        }
                    }
                }
            }
            return obj2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Variant operator +(Variant subjectVariant, object value)
        {
            System.Type type;
            if (value.GetType() == typeof(Variant))
            {
                value = ((Variant) value).Value;
            }
            Variant variant = subjectVariant;
            Variant variant2 = new Variant(value);
            if ((value.GetType() == typeof(bool)) && variant.IsNumeric)
            {
                value = !((bool) value) ? 0 : 1;
                type = value.GetType();
            }
            if (((((variant.Type == typeof(string)) || (variant.Type == typeof(char))) && !variant.IsNumberable) || (type == typeof(string))) || (type == typeof(char)))
            {
                return new Variant(variant.ToString() + value.ToString());
            }
            if ((variant.IsDate && variant2.IsDate) || ((variant.IsDate && variant2.IsTimeSpan) || ((variant.IsTimeSpan && variant2.IsDate) || (variant.IsDate && variant2.IsNumberable))))
            {
                return new Variant(new DateTime(variant.ToTimeSpan().Ticks + variant2.ToTimeSpan().Ticks));
            }
            if ((variant.Type == typeof(TimeSpan)) && (type == typeof(TimeSpan)))
            {
                return new Variant(variant.ToTimeSpan() + variant2.ToTimeSpan());
            }
            if (type == typeof(bool))
            {
                Variant variant3 = new Variant(variant.ToBoolean());
                if ((bool) value)
                {
                    variant3 = new Variant(!variant3.ToBoolean());
                }
                return variant3;
            }
            object obj2 = MOg2c7TEFVu((jFsEoUad7qYC5MEuQbq) 0, variant, value);
            if (obj2 == null)
            {
                throw new InvalidOperationException("Cannot implicitly add value to unidentified type.");
            }
            return new Variant(obj2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Variant operator -(Variant subjectVariant, object value)
        {
            System.Type type;
            if (value.GetType() == typeof(Variant))
            {
                value = ((Variant) value).Value;
            }
            Variant variant = subjectVariant;
            Variant variant2 = new Variant(value);
            if ((value.GetType() == typeof(bool)) && variant.IsNumeric)
            {
                value = !((bool) value) ? 0 : 1;
                type = value.GetType();
            }
            if ((variant.IsDate && variant2.IsDate) || ((variant.IsDate && variant2.IsTimeSpan) || ((variant.IsTimeSpan && variant2.IsDate) || (variant.IsDate && variant2.IsNumberable))))
            {
                return new Variant(new DateTime(variant.ToTimeSpan().Ticks - variant2.ToTimeSpan().Ticks));
            }
            if ((variant.Type == typeof(TimeSpan)) && (type == typeof(TimeSpan)))
            {
                return new Variant(variant.ToTimeSpan() - variant2.ToTimeSpan());
            }
            if (type == typeof(string))
            {
                throw new InvalidOperationException("Objects of type System.ToString() cannot subtract.");
            }
            if (type == typeof(char))
            {
                throw new InvalidOperationException("Objects of type System.ToChar() cannot subtract.");
            }
            if (type == typeof(bool))
            {
                Variant variant3 = new Variant(variant.ToBoolean());
                if (!((bool) value))
                {
                    variant3 = new Variant(!variant3.ToBoolean());
                }
                return variant3;
            }
            object obj2 = MOg2c7TEFVu((jFsEoUad7qYC5MEuQbq) 1, variant, value);
            if (obj2 == null)
            {
                throw new InvalidOperationException("Cannot implicitly add value to unidentified type.");
            }
            return new Variant(obj2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Variant operator -(Variant subjectVariant) => 
            0 - subjectVariant;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool operator >(Variant subjectVariant, object value)
        {
            if (value.GetType() == typeof(Variant))
            {
                value = ((Variant) value).Value;
            }
            Variant variant = subjectVariant;
            Variant variant2 = new Variant(value);
            return ((!variant.IsNumeric || !variant2.IsNumeric) ? ((!variant.IsDate || !variant2.IsDate) ? (variant.IsTimeSpan && (variant2.IsTimeSpan && (variant.ToTimeSpan() > variant2.ToTimeSpan()))) : (variant.ToDateTime() > variant2.ToDateTime())) : (variant.ToDouble() > variant2.ToDouble()));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool operator >=(Variant subjectVariant, object value) => 
            (subjectVariant > value) || (subjectVariant == value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool operator <(Variant subjectVariant, object value) => 
            (subjectVariant <= value) && (subjectVariant != value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool operator <=(Variant subjectVariant, object value) => 
            subjectVariant <= value;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Variant operator *(Variant subjectVariant, object value)
        {
            System.Type type;
            if (value.GetType() == typeof(Variant))
            {
                value = ((Variant) value).Value;
            }
            Variant variant = subjectVariant;
            Variant variant2 = new Variant(value);
            if ((value.GetType() == typeof(bool)) && variant.IsNumeric)
            {
                value = !((bool) value) ? 0 : 1;
                type = value.GetType();
            }
            if ((variant.IsDate && variant2.IsDate) || ((variant.IsDate && variant2.IsTimeSpan) || ((variant.IsTimeSpan && variant2.IsDate) || (variant.IsDate && variant2.IsNumberable))))
            {
                return new Variant(new DateTime(variant.ToTimeSpan().Ticks * variant2.ToTimeSpan().Ticks));
            }
            if ((variant.Type == typeof(TimeSpan)) && (type == typeof(TimeSpan)))
            {
                return new Variant(new TimeSpan(variant.ToTimeSpan().Ticks * variant2.ToTimeSpan().Ticks));
            }
            if (type == typeof(string))
            {
                throw new InvalidOperationException("Objects of type System.ToString() cannot multiply.");
            }
            if (type == typeof(char))
            {
                throw new InvalidOperationException("Objects of type System.ToChar() cannot multiply.");
            }
            if (type == typeof(bool))
            {
                Variant variant3 = new Variant(variant.ToBoolean());
                if (!((bool) value))
                {
                    variant3 = new Variant(!variant3.ToBoolean());
                }
                return variant3;
            }
            object obj2 = MOg2c7TEFVu((jFsEoUad7qYC5MEuQbq) 2, variant, value);
            if (obj2 == null)
            {
                throw new InvalidOperationException("Cannot implicitly add value to unidentified type.");
            }
            return new Variant(obj2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Variant operator /(Variant subjectVariant, object value)
        {
            System.Type type;
            if (value.GetType() == typeof(Variant))
            {
                value = ((Variant) value).Value;
            }
            Variant variant = subjectVariant;
            Variant variant2 = new Variant(value);
            if ((value.GetType() == typeof(bool)) && variant.IsNumeric)
            {
                value = !((bool) value) ? 0 : 1;
                type = value.GetType();
            }
            if ((variant.IsDate && variant2.IsDate) || ((variant.IsDate && variant2.IsTimeSpan) || ((variant.IsTimeSpan && variant2.IsDate) || (variant.IsDate && variant2.IsNumberable))))
            {
                return new Variant(new DateTime(variant.ToTimeSpan().Ticks / variant2.ToTimeSpan().Ticks));
            }
            if ((variant.Type == typeof(TimeSpan)) && (type == typeof(TimeSpan)))
            {
                return new Variant(new TimeSpan(variant.ToTimeSpan().Ticks / variant2.ToTimeSpan().Ticks));
            }
            if (type == typeof(string))
            {
                throw new InvalidOperationException("Objects of type System.ToString() cannot divide.");
            }
            if (type == typeof(char))
            {
                throw new InvalidOperationException("Objects of type System.ToChar() cannot divide.");
            }
            if (type == typeof(bool))
            {
                throw new InvalidOperationException("Objects of type System.ToChar() cannot apply division.");
            }
            object obj2 = MOg2c7TEFVu((jFsEoUad7qYC5MEuQbq) 3, variant, value);
            if (obj2 == null)
            {
                throw new InvalidOperationException("Cannot implicitly add value to unidentified type.");
            }
            return new Variant(obj2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Variant operator %(Variant subjectVariant, object value)
        {
            System.Type type;
            if (value.GetType() == typeof(Variant))
            {
                value = ((Variant) value).Value;
            }
            Variant variant = subjectVariant;
            Variant variant2 = new Variant(value);
            if ((value.GetType() == typeof(bool)) && variant.IsNumeric)
            {
                value = !((bool) value) ? 0 : 1;
                type = value.GetType();
            }
            if ((variant.IsDate && variant2.IsDate) || ((variant.IsDate && variant2.IsTimeSpan) || ((variant.IsTimeSpan && variant2.IsDate) || (variant.IsDate && variant2.IsNumberable))))
            {
                return new Variant(new DateTime(variant.ToTimeSpan().Ticks / variant2.ToTimeSpan().Ticks));
            }
            if ((variant.Type == typeof(TimeSpan)) && (type == typeof(TimeSpan)))
            {
                return new Variant(new TimeSpan(variant.ToTimeSpan().Ticks % variant2.ToTimeSpan().Ticks));
            }
            if (type == typeof(string))
            {
                throw new InvalidOperationException("Objects of type System.ToString() cannot apply modulus.");
            }
            if (type == typeof(char))
            {
                throw new InvalidOperationException("Objects of type System.ToChar() cannot apply modulus.");
            }
            if (type == typeof(bool))
            {
                throw new InvalidOperationException("Objects of type System.Boolean cannot apply modulus.");
            }
            object obj2 = MOg2c7TEFVu((jFsEoUad7qYC5MEuQbq) 4, variant, value);
            if (obj2 == null)
            {
                throw new InvalidOperationException("Cannot implicitly add value to unidentified type.");
            }
            return new Variant(obj2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Variant operator &(Variant subjectVariant, object value)
        {
            if (value.GetType() == typeof(Variant))
            {
                value = ((Variant) value).Value;
            }
            Variant variant = subjectVariant;
            Variant variant2 = new Variant(value);
            System.Type type = value.GetType();
            if ((type == typeof(bool)) && variant.IsNumeric)
            {
                value = !((bool) value) ? 0 : 1;
                type = value.GetType();
            }
            if (type == typeof(float))
            {
                throw new InvalidOperationException("Operator '&' cannot be applied to operands of type 'float' and 'float'.");
            }
            if (type == typeof(double))
            {
                throw new InvalidOperationException("Operator '&' cannot be applied to operands of type 'double' and 'double'.");
            }
            if (type == typeof(decimal))
            {
                throw new InvalidOperationException("Operator '&' cannot be applied to operands of type 'decimal' and 'decimal'.");
            }
            if ((variant.IsDate && variant2.IsDate) || ((variant.IsDate && variant2.IsTimeSpan) || ((variant.IsTimeSpan && variant2.IsDate) || (variant.IsDate && variant2.IsNumberable))))
            {
                return new Variant(new DateTime(variant.ToTimeSpan().Ticks & variant2.ToTimeSpan().Ticks));
            }
            if ((variant.Type == typeof(TimeSpan)) && (type == typeof(TimeSpan)))
            {
                return new Variant(new TimeSpan(variant.ToTimeSpan().Ticks & variant2.ToTimeSpan().Ticks));
            }
            if (type == typeof(string))
            {
                throw new InvalidOperationException("Objects of type System.ToString() cannot apply '&' operator.");
            }
            if (type == typeof(char))
            {
                throw new InvalidOperationException("Objects of type System.ToChar() cannot apply '&' operator.");
            }
            if (type == typeof(bool))
            {
                return new Variant(variant.ToBoolean() & ((bool) value));
            }
            object obj2 = MOg2c7TEFVu((jFsEoUad7qYC5MEuQbq) 5, variant, value);
            if (obj2 == null)
            {
                throw new InvalidOperationException("Cannot implicitly add value to unidentified type.");
            }
            return new Variant(obj2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Variant operator |(Variant subjectVariant, object value)
        {
            if (value.GetType() == typeof(Variant))
            {
                value = ((Variant) value).Value;
            }
            Variant variant = subjectVariant;
            Variant variant2 = new Variant(value);
            System.Type type = value.GetType();
            if ((type == typeof(bool)) && variant.IsNumeric)
            {
                value = !((bool) value) ? 0 : 1;
                type = value.GetType();
            }
            if (type == typeof(float))
            {
                throw new InvalidOperationException("Operator '|' cannot be applied to operands of type 'float' and 'float'.");
            }
            if (type == typeof(double))
            {
                throw new InvalidOperationException("Operator '|' cannot be applied to operands of type 'double' and 'double'.");
            }
            if (type == typeof(decimal))
            {
                throw new InvalidOperationException("Operator '|' cannot be applied to operands of type 'decimal' and 'decimal'.");
            }
            if ((variant.IsDate && variant2.IsDate) || ((variant.IsDate && variant2.IsTimeSpan) || ((variant.IsTimeSpan && variant2.IsDate) || (variant.IsDate && variant2.IsNumberable))))
            {
                return new Variant(new DateTime(variant.ToTimeSpan().Ticks | variant2.ToTimeSpan().Ticks));
            }
            if (((variant.Type == typeof(TimeSpan)) && (type == typeof(TimeSpan))) || ((variant.IsNumberable && (type == typeof(TimeSpan))) || ((variant.Type == typeof(TimeSpan)) && variant2.IsNumberable)))
            {
                return new Variant(new TimeSpan(variant.ToTimeSpan().Ticks | variant2.ToTimeSpan().Ticks));
            }
            if (type == typeof(string))
            {
                throw new InvalidOperationException("Objects of type System.ToString() cannot apply '|' operator.");
            }
            if (type == typeof(char))
            {
                throw new InvalidOperationException("Objects of type System.ToChar() cannot apply '|' operator.");
            }
            if (type == typeof(bool))
            {
                return new Variant(variant.ToBoolean() | ((bool) value));
            }
            object obj2 = MOg2c7TEFVu((jFsEoUad7qYC5MEuQbq) 6, variant, value);
            if (obj2 == null)
            {
                throw new InvalidOperationException("Cannot implicitly add value to unidentified type.");
            }
            return new Variant(obj2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool operator !=(Variant subjectVariant, object value) => 
            subjectVariant != value;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool operator ==(Variant subjectVariant, object value)
        {
            if (value.GetType() == typeof(Variant))
            {
                value = ((Variant) value).Value;
            }
            Variant variant = subjectVariant;
            Variant variant2 = new Variant(value);
            Variant variant3 = variant2;
            if (variant.IsNumberable && variant2.IsNumberable)
            {
                variant = new Variant(variant.ToDouble());
                variant3 = new Variant(variant2.ToDouble());
            }
            if (variant.IsDate && variant2.IsDate)
            {
                return (variant.ToDateTime() == variant2.ToDateTime());
            }
            if (variant.IsTimeSpan && variant2.IsTimeSpan)
            {
                return (variant.ToTimeSpan() == variant3.ToTimeSpan());
            }
            System.Type type = variant3.Type;
            return ((((type != typeof(string)) && (type != typeof(char))) || (variant.ToString() != variant3.ToString())) ? (!variant2.IsNumeric ? (!(variant2.Type == typeof(bool)) ? (variant.Value == variant2.Value) : (variant.ToBoolean() == ((bool) value))) : (variant.ToDouble() == variant2.ToDouble())) : true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool operator ==(Variant subjectVariant, string value) => 
            subjectVariant.ToString() == value;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool operator !=(Variant subjectVariant, string value) => 
            subjectVariant.ToString() != value;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string ToString() => 
            (this.tNE2c17DIiw != null) ? this.String : null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string ToString(IFormatProvider formatProvider) => 
            (string) this.Oie2cicFfBr(typeof(string), false, formatProvider);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int GetHashCode() => 
            this.GetHashCode();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Equals(object obj) => 
            this.Equals(obj);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool CBln(object bln)
        {
            if (bln == null)
            {
                return false;
            }
            if (bln.GetType() == typeof(bool))
            {
                return (bool) bln;
            }
            if (!(bln.GetType() == typeof(string)))
            {
                return (((bln.GetType() == typeof(byte)) || ((bln.GetType() == typeof(ushort)) || ((bln.GetType() == typeof(decimal)) || ((bln.GetType() == typeof(sbyte)) || ((bln.GetType() == typeof(ulong)) || ((bln.GetType() == typeof(int)) || ((bln.GetType() == typeof(uint)) || ((bln.GetType() == typeof(long)) || ((bln.GetType() == typeof(short)) || ((bln.GetType() == typeof(double)) || (bln.GetType() == typeof(float)))))))))))) ? ((bln.ToString() != "0") && (bln.ToString() != "0.0")) : true);
            }
            bool flag = true;
            string str = ((string) bln).ToLower().Trim();
            string str2 = true.ToString().ToLower();
            string str3 = false.ToString().ToLower();
            if ((str == "") || ((str == "false") || ((str == "f") || ((str == "0") || ((str == "no") || ((str == "n") || ((str == "off") || ((str == "negative") || ((str == "neg") || ((str == "disabled") || ((str == "incorrect") || ((str == "wrong") || ((str == "left") || (str == str3))))))))))))))
            {
                return false;
            }
            if ((str == "true") || ((str == "t") || ((str == "1") || ((str == "-1") || ((str == "yes") || ((str == "y") || ((str == "positive") || ((str == "pos") || ((str == "on") || ((str == "enabled") || ((str == "correct") || ((str == "right") || (str == str2)))))))))))))
            {
                return true;
            }
            try
            {
                flag = bool.Parse(str);
            }
            catch
            {
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static implicit operator string(Variant v) => 
            v.ToString();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static implicit operator Variant(string v) => 
            new Variant(v);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static implicit operator char(Variant v) => 
            v.ToChar();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static implicit operator Variant(char v) => 
            new Variant(v);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static implicit operator byte(Variant v) => 
            v.ToByte();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static implicit operator Variant(byte v) => 
            new Variant(v);

        [MethodImpl(MethodImplOptions.NoInlining), CLSCompliant(false)]
        public static implicit operator sbyte(Variant v) => 
            v.ToSByte();

        [MethodImpl(MethodImplOptions.NoInlining), CLSCompliant(false)]
        public static implicit operator Variant(sbyte v) => 
            new Variant(v);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static implicit operator short(Variant v) => 
            v.ToInt16();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static implicit operator Variant(short v) => 
            new Variant(v);

        [MethodImpl(MethodImplOptions.NoInlining), CLSCompliant(false)]
        public static implicit operator ushort(Variant v) => 
            v.ToUInt16();

        [MethodImpl(MethodImplOptions.NoInlining), CLSCompliant(false)]
        public static implicit operator Variant(ushort v) => 
            new Variant(v);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static implicit operator int(Variant v) => 
            v.ToInt32();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static implicit operator Variant(int v) => 
            new Variant(v);

        [MethodImpl(MethodImplOptions.NoInlining), CLSCompliant(false)]
        public static implicit operator uint(Variant v) => 
            v.ToUInt32();

        [MethodImpl(MethodImplOptions.NoInlining), CLSCompliant(false)]
        public static implicit operator Variant(uint v) => 
            new Variant(v);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static implicit operator long(Variant v) => 
            v.ToInt64();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static implicit operator Variant(long v) => 
            new Variant(v);

        [MethodImpl(MethodImplOptions.NoInlining), CLSCompliant(false)]
        public static implicit operator ulong(Variant v) => 
            v.ToUInt64();

        [MethodImpl(MethodImplOptions.NoInlining), CLSCompliant(false)]
        public static implicit operator Variant(ulong v) => 
            new Variant(v);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static implicit operator float(Variant v) => 
            v.ToSingle();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static implicit operator Variant(float v) => 
            new Variant(v);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static implicit operator double(Variant v) => 
            v.ToDouble();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static implicit operator Variant(double v) => 
            new Variant(v);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static implicit operator decimal(Variant v) => 
            v.ToDecimal();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static implicit operator Variant(decimal v) => 
            new Variant(v);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static implicit operator bool(Variant v) => 
            v.ToBoolean();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static implicit operator Variant(bool v) => 
            new Variant(v);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static implicit operator DateTime(Variant v) => 
            v.ToDateTime();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static implicit operator Variant(DateTime v) => 
            new Variant(v);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static implicit operator TimeSpan(Variant v) => 
            v.ToTimeSpan();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static implicit operator Variant(TimeSpan v) => 
            new Variant(v);

        [MethodImpl(MethodImplOptions.NoInlining)]
        static Variant()
        {
            nds2cOiOjx9 = 1.1f.ToString().ToCharArray()[1];
        }
        private enum jFsEoUad7qYC5MEuQbq
        {
        }
    }
}

