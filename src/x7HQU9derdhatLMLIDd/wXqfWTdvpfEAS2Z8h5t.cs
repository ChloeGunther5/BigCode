namespace x7HQU9derdhatLMLIDd
{
    using FastReport;
    using FastReport.Data;
    using FastReport.Dialog;
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal static class wXqfWTdvpfEAS2Z8h5t
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int acVeKn6fQI(Type  )
        {
            int num = 0xe0;
            if ((  == typeof(string)) || (  == typeof(char)))
            {
                num = 0xdf;
            }
            else if ((  == typeof(float)) || (  == typeof(double)))
            {
                num = 0xe1;
            }
            else if (  == typeof(decimal))
            {
                num = 0xe2;
            }
            else if ((  == typeof(DateTime)) || (  == typeof(TimeSpan)))
            {
                num = 0xe3;
            }
            else if (  == typeof(bool))
            {
                num = 0xe4;
            }
            else if ((  == typeof(byte[])) || ((  == typeof(Image)) || (  == typeof(Bitmap))))
            {
                num = 0xe5;
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ATTe9xQk6s(Parameter  , TreeNodeCollection  )
        {
            TreeNode node =  .Add( .Name);
            node.Tag =  ;
            node.ImageIndex = ( .Parameters.Count == 0) ? acVeKn6fQI( .DataType) : 0xea;
            node.SelectedImageIndex = node.ImageIndex;
            foreach (Parameter parameter in  .Parameters)
            {
                ATTe9xQk6s(parameter, node.Nodes);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void coBeDL8SoN(Report  , TreeNodeCollection  )
        {
            TreeNode node = null;
            foreach (Base base2 in  .AllObjects)
            {
                if (base2 is DialogControl)
                {
                    PropertyInfo bindableProperty = (base2 as DialogControl).BindableProperty;
                    if (bindableProperty != null)
                    {
                        if (node == null)
                        {
                            node =  .Add(Res.Get("Designer,ToolWindow,Dictionary,DialogControls"));
                            node.ImageIndex = 0x88;
                            node.SelectedImageIndex = node.ImageIndex;
                        }
                        TreeNode node2 = node.Nodes.Add(base2.Name + "." + bindableProperty.Name);
                        node2.ImageIndex = acVeKn6fQI(bindableProperty.PropertyType);
                        node2.SelectedImageIndex = node2.ImageIndex;
                        node2.Tag = base2;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void cume3NjVUw(Report  , ObjectInfo  , TreeNodeCollection  )
        {
            foreach (ObjectInfo info in  .Items)
            {
                string text = "";
                int num = 0x42;
                MethodInfo function = info.Function;
                if (function == null)
                {
                    text = Res.TryGet(info.Text);
                }
                else
                {
                    text = function.Name;
                    if ( .Name == text)
                    {
                        text =  .RdWgMqf6b8O().dB4jFjORm9F(function, false);
                    }
                    num = acVeKn6fQI(function.ReturnType);
                }
                TreeNode node =  .Add(text);
                node.Tag = function;
                node.ImageIndex = num;
                node.SelectedImageIndex = num;
                if (info.Items.Count > 0)
                {
                    cume3NjVUw( , info, node.Nodes);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static int EQyeqbmX5d(Dictionary  , DataSourceBase  , DataSourceBase  )
        {
            int num = 0;
            foreach (Relation relation in  .Relations)
            {
                if (ReferenceEquals(relation.ParentDataSource,  ) && ReferenceEquals(relation.ChildDataSource,  ))
                {
                    num++;
                }
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void g0ieFCgaqy(Report  , TreeNodeCollection  )
        {
            cume3NjVUw( , RegisteredObjects.rEcIAiD1b0Y(),  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void iFFeWVq0j7(Dictionary  , TreeNodeCollection  , bool  , bool  , bool  , bool  )
        {
            if (! )
            {
                if ( )
                {
                    foreach (Relation relation in  .Relations)
                    {
                        if ((relation.ParentDataSource != null) && (relation.ChildDataSource != null))
                        {
                            TreeNode node2 =  .Add(relation.Alias + " (" + relation.ParentDataSource.Alias + "->" + relation.ChildDataSource.Alias + ")");
                            node2.Tag = relation;
                            node2.Checked = true;
                            node2.ImageIndex = 0x3a;
                            node2.SelectedImageIndex = node2.ImageIndex;
                        }
                    }
                }
            }
            else
            {
                foreach (DataConnectionBase base2 in  .Connections)
                {
                    TreeNode node =  .Add(base2.Name);
                    node.Tag = base2;
                    node.Checked = true;
                    node.ImageIndex = 0x35;
                    node.SelectedImageIndex = node.ImageIndex;
                    foreach (TableDataSource source in base2.Tables)
                    {
                        if (!  || source.Enabled)
                        {
                            r9ieEEUAGq( , source, node.Nodes,  ,  ,  );
                        }
                    }
                }
                foreach (DataSourceBase base3 in  .DataSources)
                {
                    if (!  || base3.Enabled)
                    {
                        r9ieEEUAGq( , base3,  ,  ,  ,  );
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void JIjeeRujLl(Dictionary  , DataConnectionBase  , TreeNodeCollection  )
        {
            SortedList<string, TableDataSource> list = new SortedList<string, TableDataSource>();
            foreach (TableDataSource source in  .Tables)
            {
                string alias = source.Alias;
                if (string.IsNullOrEmpty(source.SelectCommand))
                {
                    alias = source.TableName.Replace("\"", "");
                }
                list.Add(alias, source);
            }
            foreach (KeyValuePair<string, TableDataSource> pair in list)
            {
                TableDataSource source2 = pair.Value;
                r9ieEEUAGq( , source2,  , false, false, true);
                TreeNode node =  [ .Count - 1];
                node.Text = pair.Key;
                if (source2.Columns.Count == 0)
                {
                    node.Nodes.Add("dummy");
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void KORewJuDx7(ParameterCollection  , TreeNodeCollection  )
        {
            foreach (Parameter parameter in  )
            {
                VjxeGYUWrF(parameter,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void LJpeUB1fGb(Dictionary  , DataSourceBase  , TreeNodeCollection  , Relation  , ArrayList  , bool  , bool  , bool  , bool  )
        {
            if (  != null)
            {
                TreeNode node =  .Add(((  == null) || ! ) ?  .Alias :  .Alias);
                node.Tag = (  != null) ? ((object)  ) : ((object)  );
                node.Checked =  .Enabled;
                node.ImageIndex = (  != null) ? 0x3a : 0xde;
                node.SelectedImageIndex = node.ImageIndex;
                bool flag =  .Contains( );
                 .Add( );
                if (  && !flag)
                {
                    foreach (Relation relation in  .Relations)
                    {
                        if ((!  || relation.Enabled) && ReferenceEquals(relation.ChildDataSource,  ))
                        {
                              = EQyeqbmX5d( , relation.ParentDataSource, relation.ChildDataSource) > 1;
                            LJpeUB1fGb( , relation.ParentDataSource, node.Nodes, relation,  ,  , true,  ,  );
                        }
                    }
                }
                SYYejHODnf(node.Nodes,  .Columns,  ,  );
                 .Remove( );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void LP9ehYT707(TotalCollection  , TreeNodeCollection  )
        {
            foreach (Total total in  )
            {
                TreeNode node =  .Add(total.Name);
                node.Tag = total;
                node.ImageIndex = 0x84;
                node.SelectedImageIndex = node.ImageIndex;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void r9ieEEUAGq(Dictionary  , DataSourceBase  , TreeNodeCollection  , bool  , bool  , bool  )
        {
            LJpeUB1fGb( ,  ,  , null, new ArrayList(),  ,  ,  , false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void SYYejHODnf(TreeNodeCollection  , ColumnCollection  , bool  , bool  )
        {
            foreach (Column column in  )
            {
                if (!  || column.Enabled)
                {
                    TreeNode node = new TreeNode(column.Alias) {
                        Tag = column,
                        Checked = column.Enabled
                    };
                    int num = column.dNEhobwCZa();
                    node.ImageIndex = num;
                    node.SelectedImageIndex = num;
                    SYYejHODnf(node.Nodes, column.Columns,  ,  );
                    bool flag = column is DataSourceBase;
                    if ((  || flag) || (node.Nodes.Count > 0))
                    {
                         .Add(node);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void VjxeGYUWrF(Parameter  , TreeNodeCollection  )
        {
            TreeNode node =  .Add( .Name);
            node.Tag =  ;
            node.ImageIndex = acVeKn6fQI( .DataType);
            node.SelectedImageIndex = node.ImageIndex;
            foreach (Parameter parameter in  .Parameters)
            {
                ATTe9xQk6s(parameter, node.Nodes);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void ybeebfOEQr(ParameterCollection  , TreeNodeCollection  )
        {
            foreach (Parameter parameter in  )
            {
                ATTe9xQk6s(parameter,  );
            }
        }
    }
}

