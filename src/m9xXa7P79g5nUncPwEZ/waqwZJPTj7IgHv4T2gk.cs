namespace m9xXa7P79g5nUncPwEZ
{
    using FastReport.Data;
    using System;
    using System.Collections;
    using System.Runtime.CompilerServices;

    internal static class waqwZJPTj7IgHv4T2gk
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Column aru2N6IO7Ri(Dictionary  , DataSourceBase  , string[]  , bool  )
        {
            if ((  == null) || ( .Length < 2))
            {
                return null;
            }
            int index = 1;
            while (index <  .Length)
            {
                bool flag = false;
                foreach (Relation relation in  .Relations)
                {
                    if (ReferenceEquals(relation.ChildDataSource,  ) && (((relation.ParentDataSource != null) && (relation.ParentDataSource.Alias ==  [index])) || (relation.Alias ==  [index])))
                    {
                          = relation.ParentDataSource;
                        if ( )
                        {
                             .NgUhU3vf90(relation);
                        }
                        flag = true;
                        break;
                    }
                }
                if (!flag)
                {
                    break;
                }
                index++;
            }
            ColumnCollection columns =  .Columns;
            string alias = "";
            for (int i = index; i <  .Length; i++)
            {
                alias = alias + ((alias == "") ? "" : ".") +  [i];
            }
            Column column = columns.FindByAlias(alias);
            if (column == null)
            {
                for (int j = index; j <  .Length; j++)
                {
                    column = columns.FindByAlias( [j]);
                    if (column == null)
                    {
                        return null;
                    }
                    columns = column.Columns;
                }
            }
            return column;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static DataSourceBase ctv2NQQHT7t(Dictionary  , string  )
        {
            if (string.IsNullOrEmpty( ))
            {
                return null;
            }
            string[] strArray =  .Split(new char[] { '.' });
            DataSourceBase base2 =  .FindByAlias(strArray[0]) as DataSourceBase;
            if (base2 == null)
            {
                return null;
            }
            Column column = base2;
            int index = 1;
            while (true)
            {
                if (index < strArray.Length)
                {
                    Column column2 = column.Columns.FindByAlias(strArray[index]);
                    if (column2 != null)
                    {
                        if (column2 is DataSourceBase)
                        {
                            base2 = column2 as DataSourceBase;
                        }
                        column = column2;
                        index++;
                        continue;
                    }
                }
                return base2;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool CZe2Nr87otl(Dictionary  , string  ) => 
            !ReferenceEquals( .Totals.FindByName( ), null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool dfw2NybsJ8k(Dictionary  , string  )
        {
            Column column = sVP2NdAJ9rL( ,  );
            return ((column != null) && ((column.Parent is DataSourceBase) && (((column.Parent as DataSourceBase).xtKhMU1j9b() + "." + column.Alias) ==  )));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Parameter GE82NcPexBv(Dictionary  , string  )
        {
            string[] strArray =  .Split(new char[] { '.' });
            Parameter parameter =  .Parameters.FindByName(strArray[0]);
            if (parameter == null)
            {
                return  .SystemVariables.FindByName(strArray[0]);
            }
            for (int i = 1; i < strArray.Length; i++)
            {
                parameter = parameter.Parameters.FindByName(strArray[i]);
                if (parameter == null)
                {
                    return null;
                }
            }
            return parameter;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool gYr2Nuk0doA(Dictionary  , string  )
        {
            string[] strArray =  .Split(new char[] { '.' });
            Parameter objA =  .Parameters.FindByName(strArray[0]);
            if (objA == null)
            {
                if (strArray.Length == 1)
                {
                    objA =  .SystemVariables.FindByName(strArray[0]);
                }
                return !ReferenceEquals(objA, null);
            }
            for (int i = 1; i < strArray.Length; i++)
            {
                objA = objA.Parameters.FindByName(strArray[i]);
                if (objA == null)
                {
                    return false;
                }
            }
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Parameter M0F2NJcMENs(Dictionary  , string  )
        {
            string[] strArray =  .Split(new char[] { '.' });
            ParameterCollection parameters =  .Parameters;
            Parameter parameter = null;
            for (int i = 0; i < strArray.Length; i++)
            {
                parameter = parameters.FindByName(strArray[i]);
                if (parameter == null)
                {
                    parameter = new Parameter(strArray[i]);
                    parameters.Add(parameter);
                }
                parameters = parameter.Parameters;
            }
            return parameter;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static object MXf2Nz3EDCm(Dictionary  , string  )
        {
            Total total =  .Totals.FindByName( );
            return total?.Value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Relation pux2L2PGtBn(Dictionary  , DataSourceBase  , DataSourceBase  )
        {
            Relation relation2;
            using (IEnumerator enumerator =  .Relations.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Relation current = (Relation) enumerator.Current;
                        if (!ReferenceEquals(current.ParentDataSource,  ) || !ReferenceEquals(current.ChildDataSource,  ))
                        {
                            continue;
                        }
                        relation2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return relation2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Column sVP2NdAJ9rL(Dictionary  , string  )
        {
            if (string.IsNullOrEmpty( ))
            {
                return null;
            }
            string[] strArray =  .Split(new char[] { '.' });
            DataSourceBase base2 =  .FindByAlias(strArray[0]) as DataSourceBase;
            return aru2N6IO7Ri( , base2, strArray, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Type VU62LZwhasR(Dictionary  , string  ) => 
            sVP2NdAJ9rL( ,  ).DataType;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool vVh2NBp4LMZ(Dictionary  , string  ) => 
            !ReferenceEquals(sVP2NdAJ9rL( ,  ), null);
    }
}

