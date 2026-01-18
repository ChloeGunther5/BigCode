namespace FastReport.Utils
{
    using FastReport.Cloud.StorageClient;
    using FastReport.Data;
    using FastReport.Export;
    using FastReport.Wizards;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public static class RegisteredObjects
    {
        private static Hashtable D69IASV7nW1 = new Hashtable();
        private static ObjectInfo gjWIA7DW80X = new ObjectInfo();

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void a91IAopYBYY(Type  , int  )
        {
            N9IIAV7oZ4H( , "", null,  , "", 0, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void Add(Type obj, string category, int imageIndex)
        {
            N9IIAV7oZ4H(obj, category + ",", null, imageIndex, "", 0, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void Add(Type obj, string category, Bitmap image, string text)
        {
            N9IIAV7oZ4H(obj, category + ",", image, -1, text, 0, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void Add(Type obj, string category, Bitmap image, string text, int flags)
        {
            N9IIAV7oZ4H(obj, category + ",", image, -1, text, flags, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void Add(Type obj, string category, Bitmap image, string text, int flags, bool multiInsert)
        {
            N9IIAV7oZ4H(obj, category + ",", image, -1, text, flags, multiInsert);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void AddCategory(string name, Bitmap image, string text)
        {
            N9IIAV7oZ4H(null, name, image, -1, text, 0, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void AddCloud(Type obj, string text)
        {
            if (!obj.IsSubclassOf(typeof(CloudStorageClient)))
            {
                throw new Exception("The 'obj' parameter must be of CloudStorageClient type.");
            }
            N9IIAV7oZ4H(obj, "", null, -1, text, 0, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void AddConnection(Type obj)
        {
            AddConnection(obj, "");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void AddConnection(Type obj, string text)
        {
            if (!obj.IsSubclassOf(typeof(DataConnectionBase)))
            {
                throw new Exception("The 'obj' parameter must be of DataConnectionBase type.");
            }
            if (!IsTypeRegistered(obj))
            {
                swmIA8FAe2s(obj, "", 0, text);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void AddExport(Type obj, string text)
        {
            if (!obj.IsSubclassOf(typeof(ExportBase)))
            {
                throw new Exception("The 'obj' parameter must be of ExportBase type.");
            }
            N9IIAV7oZ4H(obj, "", null, -1, text, 0, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void AddFunction(MethodInfo function, string category)
        {
            if (function == null)
            {
                throw new ArgumentNullException("function");
            }
            N9IIAV7oZ4H(function, "Functions," + category + ",", null, 0x34, "", 0, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void AddFunctionCategory(string category, string text)
        {
            N9IIAV7oZ4H(null, "Functions," + category, null, 0x42, text, 0, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void AddWizard(Type obj, Bitmap image, string text, bool isReportItemWizard)
        {
            if (!obj.IsSubclassOf(typeof(WizardBase)))
            {
                throw new Exception("The 'obj' parameter must be of WizardBase type.");
            }
            N9IIAV7oZ4H(obj, "", image, -1, text, isReportItemWizard ? 1 : 0, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void CBfIA5JFnEM(Type  , string  , int  , string  , int  )
        {
            N9IIAV7oZ4H( ,   + ",", null,  ,  ,  , false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static ObjectInfo FindObject(Type type)
        {
            ObjectInfo info2;
            if (type == null)
            {
                return null;
            }
            List<ObjectInfo> list = new List<ObjectInfo>();
            gjWIA7DW80X.EnumItems(list);
            using (List<ObjectInfo>.Enumerator enumerator = list.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        ObjectInfo current = enumerator.Current;
                        if (!(current.Object == type))
                        {
                            continue;
                        }
                        info2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return info2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static ObjectInfo H3oIAMctmIp(object  ) => 
            (  != null) ? FindObject( .GetType()) : null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool IsTypeRegistered(Type obj) => 
            D69IASV7nW1.ContainsKey(obj.Name);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void iVFIAgQeB4U(Type  )
        {
            D69IASV7nW1[ .Name] =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static Type kiKIAXOoZfS(string  )
        {
            if ((  != null) && (  != ""))
            {
                Type type = D69IASV7nW1[ ] as Type;
                if (type != null)
                {
                    return type;
                }
            }
            return null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void LfcIAYpDfJK(string  , int  , string  )
        {
            N9IIAV7oZ4H(null,  , null,  ,  , 0, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void N9IIAV7oZ4H(object  , string  , Bitmap  , int  , string  , int  , bool  )
        {
            gjWIA7DW80X.CwxIYQt5nBT( ).aOVIYdZf138( ,  ,  ,  ,  ,  );
            if (  is Type)
            {
                iVFIAgQeB4U(  as Type);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void NDhIAkZmsII(Type  , string  , int  )
        {
            if (! .IsSubclassOf(typeof(CloudStorageClient)))
            {
                throw new Exception("The 'obj' parameter must be of CloudStorageClient type.");
            }
            N9IIAV7oZ4H( , "", null,  ,  , 0, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void qRfIAlYIF39(Type  , string  , int  )
        {
            N9IIAV7oZ4H( , "", null,  ,  , 0, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static ObjectInfo rEcIAiD1b0Y()
        {
            ObjectInfo info2;
            List<ObjectInfo> list = new List<ObjectInfo>();
            gjWIA7DW80X.EnumItems(list);
            using (List<ObjectInfo>.Enumerator enumerator = list.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        ObjectInfo current = enumerator.Current;
                        if (current.Name != "Functions")
                        {
                            continue;
                        }
                        info2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return info2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void swmIA8FAe2s(Type  , string  , int  , string  )
        {
            N9IIAV7oZ4H( ,   + ",", null,  ,  , 0, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void t7fIAnn0viv(Type  , string  , int  , string  , int  , bool  )
        {
            N9IIAV7oZ4H( ,   + ",", null,  ,  ,  ,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void UJ8IAAwPh88(Type  , int  , string  , bool  )
        {
            N9IIAV7oZ4H( , "", null,  ,  ,   ? 1 : 0, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void V38IApiPAqc(Type  , string  , int  )
        {
            N9IIAV7oZ4H( ,  , null,  , "", 0, false);
        }

        public static ObjectInfo Objects =>
            gjWIA7DW80X;
    }
}

