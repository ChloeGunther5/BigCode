namespace i24MwKApYoJ96sZvrcT
{
    using FastReport.Data.ConnectionEditors;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    internal class AkfwnRA97KmDM0OBQqv : ConnectionEditorBase
    {
        private IContainer kxj2egXtv6e;
        private GroupBox Gaj2eVAu9eS;
        private TextBox NHG2eoUsn1U;
        private Button AKp2epAs4aU;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public AkfwnRA97KmDM0OBQqv()
        {
            this.uIw2eIdhnuF();
            this.S9k2eZjslnh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.kxj2egXtv6e != null))
            {
                this.kxj2egXtv6e.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetConnectionString() => 
            this.NHG2eoUsn1U.Text;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string qDL2Wzmf4rx(string  )
        {
            o9JY0dArM7DTSiXycUa ua = new o9JY0dArM7DTSiXycUa();
            NZaLTWAM1YDENKU3tuT ut = null;
            if (string.IsNullOrEmpty( ))
            {
                ut = ua.PromptNew() as NZaLTWAM1YDENKU3tuT;
                return ((ut != null) ? ut[] : "");
            }
            ut = new VtgNmxAUhRy659MONC5 {
                [] =  
            };
            object ppADOConnection = ut;
            return (!ua.PromptEdit(ref ppADOConnection) ?   : ut[]);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void S9k2eZjslnh()
        {
            MyRes res = new MyRes("ConnectionEditors,OleDb");
            this.Gaj2eVAu9eS.Text = res.Get("ConnectionString");
            this.AKp2epAs4aU.Text = res.Get("Build");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void SetConnectionString(string  )
        {
            this.NHG2eoUsn1U.Text =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void uIw2eIdhnuF()
        {
            this.Gaj2eVAu9eS = new GroupBox();
            this.NHG2eoUsn1U = new TextBox();
            this.AKp2epAs4aU = new Button();
            this.Gaj2eVAu9eS.SuspendLayout();
            base.SuspendLayout();
            this.Gaj2eVAu9eS.Controls.Add(this.NHG2eoUsn1U);
            this.Gaj2eVAu9eS.Controls.Add(this.AKp2epAs4aU);
            this.Gaj2eVAu9eS.Location = new Point(8, 4);
            this.Gaj2eVAu9eS.Name = "gbConnection";
            this.Gaj2eVAu9eS.Size = new Size(320, 0x88);
            this.Gaj2eVAu9eS.TabIndex = 1;
            this.Gaj2eVAu9eS.TabStop = false;
            this.Gaj2eVAu9eS.Text = "Connection string:";
            this.NHG2eoUsn1U.AcceptsReturn = true;
            this.NHG2eoUsn1U.Location = new Point(12, 0x34);
            this.NHG2eoUsn1U.Multiline = true;
            this.NHG2eoUsn1U.Name = "tbConnection";
            this.NHG2eoUsn1U.Size = new Size(0x128, 0x48);
            this.NHG2eoUsn1U.TabIndex = 1;
            this.AKp2epAs4aU.Location = new Point(0xe8, 20);
            this.AKp2epAs4aU.Name = "btnBuild";
            this.AKp2epAs4aU.Size = new Size(0x4b, 0x17);
            this.AKp2epAs4aU.TabIndex = 2;
            this.AKp2epAs4aU.Text = "Build...";
            this.AKp2epAs4aU.UseVisualStyleBackColor = true;
            this.AKp2epAs4aU.Click += new EventHandler(this.VWb2e2D7DTI);
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.Controls.Add(this.Gaj2eVAu9eS);
            base.Name = "OleDbConnectionEditor";
            base.Size = new Size(0x150, 0x94);
            this.Gaj2eVAu9eS.ResumeLayout(false);
            this.Gaj2eVAu9eS.PerformLayout();
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void UpdateLayout()
        {
            this.NHG2eoUsn1U.Height = (this.Gaj2eVAu9eS.Height - this.NHG2eoUsn1U.Top) - this.NHG2eoUsn1U.Left;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VWb2e2D7DTI(object  , EventArgs  )
        {
            this.NHG2eoUsn1U.Text = this.qDL2Wzmf4rx(this.NHG2eoUsn1U.Text);
        }

        [ComImport, Guid("00000550-0000-0010-8000-00AA006D2EA4"), InterfaceType(ComInterfaceType.InterfaceIsIDispatch), DefaultMember("ConnectionString"), TypeLibType((short) 0x1040)]
        internal interface NZaLTWAM1YDENKU3tuT
        {
            [DispId(5)]
            void Close();
            object Execute([MarshalAs(UnmanagedType.BStr)] string  , out object  , int  );
            [DispId(7)]
            int BeginTrans();
            [DispId(8)]
            void CommitTrans();
            [DispId(9)]
            void RollbackTrans();
            [DispId(10)]
            void Open([MarshalAs(UnmanagedType.BStr)] string  , [MarshalAs(UnmanagedType.BStr)] string  , [MarshalAs(UnmanagedType.BStr)] string  , int  );
            [DispId(0x13)]
            object OpenSchema(object  , object  , object  );
            [DispId(0x15)]
            void Cancel();
            int Attributes { [DispId(14)] get; [DispId(14)] set; }
            int CommandTimeout { [DispId(2)] get; [DispId(2)] set; }
            string this[] { [return: MarshalAs(UnmanagedType.BStr)] [DispId(0)] get; [DispId(0)] set; }
            int ConnectionTimeout { [DispId(3)] get; [DispId(3)] set; }
            object CursorLocation { [DispId(15)] get; [DispId(15)] set; }
            string DefaultDatabase { [return: MarshalAs(UnmanagedType.BStr)] [DispId(12)] get; [DispId(12)] set; }
            object Errors { [DispId(11)] get; }
            object IsolationLevel { [DispId(13)] get; [DispId(13)] set; }
            object Mode { [DispId(0x10)] get; [DispId(0x10)] set; }
            object Properties { [DispId(500)] get; }
            string Provider { [return: MarshalAs(UnmanagedType.BStr)] [DispId(0x11)] get; [DispId(0x11)] set; }
            int State { [DispId(0x12)] get; }
            string Version { [return: MarshalAs(UnmanagedType.BStr)] [DispId(4)] get; }
        }

        [ComImport, TypeLibType((short) 2), ComConversionLoss, Guid("2206CDB2-19C1-11D1-89E0-00C04FD7A829"), ClassInterface((short) 0)]
        private class o9JY0dArM7DTSiXycUa : AkfwnRA97KmDM0OBQqv.UFedeoAijkBm80WWcni
        {
            [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(0x60020003)]
            public virtual extern bool PromptEdit([In, Out, MarshalAs(UnmanagedType.IDispatch)] ref object ppADOConnection);
            [return: MarshalAs(UnmanagedType.IDispatch)]
            [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(0x60020002)]
            public virtual extern object PromptNew();

            [DispId(0x60020000)]
            public virtual int hWnd { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(0x60020000)] get; [param: In] [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(0x60020000)] set; }
        }

        [ComImport, Guid("2206CCB2-19C1-11D1-89E0-00C04FD7A829"), TypeLibType((short) 0x1040)]
        private interface UFedeoAijkBm80WWcni
        {
            [DispId(0x60020000)]
            int hWnd { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(0x60020000)] get; [param: In] [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(0x60020000)] set; }
            [return: MarshalAs(UnmanagedType.IDispatch)]
            [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(0x60020002)]
            extern object PromptNew();
            [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(0x60020003)]
            extern bool PromptEdit([In, Out, MarshalAs(UnmanagedType.IDispatch)] ref object ppADOConnection);
        }

        [ComImport, TypeLibType((short) 6), ClassInterface(ClassInterfaceType.None), Guid("00000514-0000-0010-8000-00AA006D2EA4"), ComSourceInterfaces("ConnectionEvents")]
        internal class VtgNmxAUhRy659MONC5 : AkfwnRA97KmDM0OBQqv.NZaLTWAM1YDENKU3tuT
        {
            [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(7)]
            public virtual extern int BeginTrans();
            [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(0x15)]
            public virtual extern void Cancel();
            [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(5)]
            public virtual extern void Close();
            [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(8)]
            public virtual extern void CommitTrans();
            [return: MarshalAs(UnmanagedType.Interface)]
            [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(6)]
            public virtual extern object Execute([In, MarshalAs(UnmanagedType.BStr)] string CommandText, [MarshalAs(UnmanagedType.Struct)] out object RecordsAffected, [In] int Options = -1);
            [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(10)]
            public virtual extern void Open([In, MarshalAs(UnmanagedType.BStr)] string ConnectionString = "", [In, MarshalAs(UnmanagedType.BStr)] string UserID = "", [In, MarshalAs(UnmanagedType.BStr)] string Password = "", [In] int Options = -1);
            [return: MarshalAs(UnmanagedType.Interface)]
            [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(0x13)]
            public virtual extern object OpenSchema([In] object Schema, [In, MarshalAs(UnmanagedType.Struct)] object Restrictions, [In, MarshalAs(UnmanagedType.Struct)] object SchemaID);
            [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(9)]
            public virtual extern void RollbackTrans();

            [DispId(14)]
            public virtual int Attributes { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(14)] get; [param: In] [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(14)] set; }

            [DispId(2)]
            public virtual int CommandTimeout { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(2)] get; [param: In] [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(2)] set; }

            [DispId(0)]
            public virtual string ConnectionString { [return: MarshalAs(UnmanagedType.BStr)] [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(0)] get; [param: In, MarshalAs(UnmanagedType.BStr)] [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(0)] set; }

            [DispId(3)]
            public virtual int ConnectionTimeout { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(3)] get; [param: In] [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(3)] set; }

            [DispId(15)]
            public virtual object CursorLocation { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(15)] get; [param: In] [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(15)] set; }

            [DispId(12)]
            public virtual string DefaultDatabase { [return: MarshalAs(UnmanagedType.BStr)] [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(12)] get; [param: In, MarshalAs(UnmanagedType.BStr)] [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(12)] set; }

            [DispId(11)]
            public virtual object Errors { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(11)] get; }

            [DispId(13)]
            public virtual object IsolationLevel { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(13)] get; [param: In] [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(13)] set; }

            [DispId(0x10)]
            public virtual object Mode { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(0x10)] get; [param: In] [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(0x10)] set; }

            [DispId(500)]
            public virtual object Properties { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(500)] get; }

            [DispId(0x11)]
            public virtual string Provider { [return: MarshalAs(UnmanagedType.BStr)] [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(0x11)] get; [param: In, MarshalAs(UnmanagedType.BStr)] [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(0x11)] set; }

            [DispId(0x12)]
            public virtual int State { [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(0x12)] get; }

            [DispId(4)]
            public virtual string Version { [return: MarshalAs(UnmanagedType.BStr)] [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType=MethodCodeType.Runtime), DispId(4)] get; }
        }
    }
}

