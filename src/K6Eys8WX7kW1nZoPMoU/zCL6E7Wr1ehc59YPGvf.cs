namespace K6Eys8WX7kW1nZoPMoU
{
    using FastReport.Data;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    internal class zCL6E7Wr1ehc59YPGvf
    {
        private List<y8m5ewWNo5dJ08QcMZd> u9ZId0qIn3B = new List<y8m5ewWNo5dJ08QcMZd>();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void dEgIda9wTpD(y8m5ewWNo5dJ08QcMZd  )
        {
            this.u9ZId0qIn3B.Remove( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public y8m5ewWNo5dJ08QcMZd Fn9IdKTOJXb(object  , FilterOperation  )
        {
            y8m5ewWNo5dJ08QcMZd item = new y8m5ewWNo5dJ08QcMZd( ,  );
            this.u9ZId0qIn3B.Add(item);
            return item;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void kPvIdqSFLro()
        {
            this.u9ZId0qIn3B.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool RLsIdm3YsV2(object  )
        {
            using (List<y8m5ewWNo5dJ08QcMZd>.Enumerator enumerator = this.u9ZId0qIn3B.GetEnumerator())
            {
                y8m5ewWNo5dJ08QcMZd current;
                bool flag;
                string str;
                bool flag3;
                goto TR_002D;
            TR_0004:
                if (flag)
                {
                    goto TR_002D;
                }
                else
                {
                    flag3 = false;
                }
                return flag3;
            TR_0005:
                flag = current.X7rIdfWPPgm().ContainsKey(str);
                goto TR_0004;
            TR_002D:
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        current = enumerator.Current;
                        flag = false;
                        if (current.X7rIdfWPPgm() == null)
                        {
                            if (!(  is DateTime) || (!(current.Value is DateTime[]) || (((DateTime[]) current.Value).Length != 2)))
                            {
                                IComparable comparable =   as IComparable;
                                if (comparable != null)
                                {
                                    if (  is DateTime)
                                    {
                                        if (!(current.Value is DateTime))
                                        {
                                            return false;
                                        }
                                        else
                                        {
                                            DateTime time4 = (DateTime)  ;
                                            if (((DateTime) current.Value).TimeOfDay.Ticks == 0L)
                                            {
                                                comparable = new DateTime(time4.Year, time4.Month, time4.Day);
                                            }
                                        }
                                    }
                                    int num = comparable.CompareTo(current.Value);
                                    switch (current.jeCIdHZ4xCQ())
                                    {
                                        case FilterOperation.Equal:
                                            flag = num == 0;
                                            break;

                                        case FilterOperation.NotEqual:
                                            flag = num != 0;
                                            break;

                                        case FilterOperation.LessThan:
                                            flag = num < 0;
                                            break;

                                        case FilterOperation.LessThanOrEqual:
                                            flag = num <= 0;
                                            break;

                                        case FilterOperation.GreaterThan:
                                            flag = num > 0;
                                            break;

                                        case FilterOperation.GreaterThanOrEqual:
                                            flag = num >= 0;
                                            break;

                                        default:
                                            break;
                                    }
                                    if (  is string)
                                    {
                                        string str2 = (string)  ;
                                        string str3 = (current.Value == null) ? "" : current.Value.ToString();
                                        switch (current.jeCIdHZ4xCQ())
                                        {
                                            case FilterOperation.Contains:
                                                flag = str2.Contains(str3);
                                                break;

                                            case FilterOperation.NotContains:
                                                flag = !str2.Contains(str3);
                                                break;

                                            case FilterOperation.StartsWith:
                                                flag = str2.StartsWith(str3);
                                                break;

                                            case FilterOperation.NotStartsWith:
                                                flag = !str2.StartsWith(str3);
                                                break;

                                            case FilterOperation.EndsWith:
                                                flag = str2.EndsWith(str3);
                                                break;

                                            case FilterOperation.NotEndsWith:
                                                flag = !str2.EndsWith(str3);
                                                break;

                                            default:
                                                break;
                                        }
                                    }
                                    if (flag)
                                    {
                                        continue;
                                    }
                                    flag3 = false;
                                }
                                else
                                {
                                    flag3 = false;
                                }
                            }
                            else
                            {
                                DateTime time = (DateTime)  ;
                                DateTime time3 = ((DateTime[]) current.Value)[1].AddDays(1.0);
                                if ((time >= ((DateTime[]) current.Value)[0]) && (time < time3))
                                {
                                    continue;
                                }
                                flag3 = false;
                            }
                        }
                        else
                        {
                            str = (  == null) ? "" :  .ToString();
                            FilterOperation operation = current.jeCIdHZ4xCQ();
                            switch (operation)
                            {
                                case FilterOperation.Equal:
                                    goto TR_0005;

                                case FilterOperation.NotEqual:
                                    break;

                                default:
                                    switch (operation)
                                    {
                                        case FilterOperation.Contains:
                                            goto TR_0005;

                                        case FilterOperation.NotContains:
                                            break;

                                        default:
                                            goto TR_0004;
                                    }
                                    break;
                            }
                            flag = !current.X7rIdfWPPgm().ContainsKey(str);
                            goto TR_0004;
                        }
                        return flag3;
                    }
                    else
                    {
                        goto TR_0001;
                    }
                    break;
                }
                goto TR_0005;
            }
        TR_0001:
            return true;
        }

        internal class y8m5ewWNo5dJ08QcMZd
        {
            private object TEyIddqpG8r;
            private FilterOperation p45Id6Sj0nY;
            private SortedList<string, object> SZAIdBekgQH;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public y8m5ewWNo5dJ08QcMZd(object  , FilterOperation  )
            {
                this.TEyIddqpG8r =  ;
                this.p45Id6Sj0nY =  ;
                if (  is string[])
                {
                    this.SZAIdBekgQH = new SortedList<string, object>();
                    foreach (string str in (string[])  )
                    {
                        if (!this.SZAIdBekgQH.ContainsKey(str))
                        {
                            this.SZAIdBekgQH.Add(str, null);
                        }
                    }
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public FilterOperation jeCIdHZ4xCQ() => 
                this.p45Id6Sj0nY;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public SortedList<string, object> X7rIdfWPPgm() => 
                this.SZAIdBekgQH;

            public object Value =>
                this.TEyIddqpG8r;
        }
    }
}

