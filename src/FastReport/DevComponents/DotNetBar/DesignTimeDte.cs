namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Runtime.InteropServices;
    using System.Runtime.InteropServices.ComTypes;

    public class DesignTimeDte
    {
        public static bool AddFileToProject(string filename, IServiceProvider service);
        public static bool CheckOutFile(string filename, IServiceProvider service);
        private static bool CheckProjectItem(object pi, string filename);
        [DllImport("ole32.dll")]
        public static extern int CreateBindCtx(int reserved, out IBindCtx ppbc);
        public static bool ExistInProject(string filename, IServiceProvider service);
        public static bool ExistInProject2(string filename, IServiceProvider service);
        public static string GetActiveDocumentPath(IServiceProvider service);
        public static string GetDefinitionPath(string definitionName, IServiceProvider service);
        public static object GetDTE(IServiceProvider service);
        [STAThread]
        public static object GetMSDEVFromGIT(string strProgID, string processId);
        public static string GetProjectPath(IServiceProvider service);
        [DllImport("ole32.dll")]
        public static extern int GetRunningObjectTable(int reserved, out IRunningObjectTable prot);
    }
}

