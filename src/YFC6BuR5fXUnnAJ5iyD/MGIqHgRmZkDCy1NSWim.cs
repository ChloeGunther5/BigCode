namespace YFC6BuR5fXUnnAJ5iyD
{
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Matrix;
    using FastReport.Utils;
    using h4NBuMAoIlRPhQNAZK4;
    using System;
    using System.Runtime.CompilerServices;

    internal class MGIqHgRmZkDCy1NSWim : WuDVwaADHqG5bZTYY9i
    {
        private MatrixObject chHI02Zoslf;
        private ButtonItem fZaI0Ib3W1N;
        private ButtonItem fIYI0gylqIK;
        private ButtonItem L3wI0Vmfekf;
        private ButtonItem sdOI0oLqeNV;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MGIqHgRmZkDCy1NSWim(Designer  ) : base( )
        {
            this.chHI02Zoslf = base.Designer.SelectedObjects[0] as MatrixObject;
            MyRes res = new MyRes("ComponentMenu,MatrixObject");
            this.fZaI0Ib3W1N = base.CreateMenuItem(Res.Get("ComponentMenu,TableRow,AutoSize"), new EventHandler(this.enLImJ4SQjO));
            this.fZaI0Ib3W1N.set_BeginGroup(true);
            this.fZaI0Ib3W1N.set_AutoCheckOnClick(true);
            this.fIYI0gylqIK = base.CreateMenuItem(res.Get("ShowTitle"), new EventHandler(this.qyjImzKosIv));
            this.fIYI0gylqIK.set_AutoCheckOnClick(true);
            this.L3wI0Vmfekf = base.CreateMenuItem(res.Get("CellsSideBySide"), new EventHandler(this.JuKI0ZgGOO2));
            this.L3wI0Vmfekf.set_AutoCheckOnClick(true);
            this.sdOI0oLqeNV = base.CreateMenuItem(Res.GetImage(0x57), res.Get("Style"), null);
            this.sdOI0oLqeNV.set_BeginGroup(true);
            int index = base.Items.IndexOf(base.vEQ23xdcVLp);
            base.Items.Insert(index, this.fZaI0Ib3W1N);
            base.Items.Insert(index + 1, this.fIYI0gylqIK);
            base.Items.Insert(index + 3, this.L3wI0Vmfekf);
            base.Items.Insert(index + 4, this.sdOI0oLqeNV);
            base.vEQ23xdcVLp.set_BeginGroup(false);
            base.miCanBreak.set_Visible(false);
            base.miGrowToBottom.set_Visible(false);
            this.fZaI0Ib3W1N.set_Checked(this.chHI02Zoslf.AutoSize);
            this.fIYI0gylqIK.set_Checked(this.chHI02Zoslf.ShowTitle);
            this.L3wI0Vmfekf.set_Checked(this.chHI02Zoslf.CellsSideBySide);
            this.xwqImr6fc1R();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void d14ImuNd03O()
        {
            this.chHI02Zoslf.BuildTemplate();
            base.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void enLImJ4SQjO(object  , EventArgs  )
        {
            this.chHI02Zoslf.AutoSize = this.fZaI0Ib3W1N.get_Checked();
            this.d14ImuNd03O();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JuKI0ZgGOO2(object  , EventArgs  )
        {
            this.chHI02Zoslf.CellsSideBySide = this.L3wI0Vmfekf.get_Checked();
            this.d14ImuNd03O();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qJIImcf6BMi(object  , EventArgs  )
        {
            this.chHI02Zoslf.Style = (string) (  as ButtonItem).get_Tag();
            this.d14ImuNd03O();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qyjImzKosIv(object  , EventArgs  )
        {
            this.chHI02Zoslf.ShowTitle = this.fIYI0gylqIK.get_Checked();
            this.d14ImuNd03O();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xwqImr6fc1R()
        {
            ButtonItem item = base.CreateMenuItem(Res.GetImage(0x4c), Res.Get("Designer,Toolbar,Style,NoStyle"), new EventHandler(this.qJIImcf6BMi));
            item.set_Tag("");
            item.set_Checked(this.chHI02Zoslf.Style == "");
            item.set_AutoCheckOnClick(true);
            this.sdOI0oLqeNV.get_SubItems().Add(item);
            for (int i = 0; i < this.chHI02Zoslf.StyleSheet.Count; i++)
            {
                string name = this.chHI02Zoslf.StyleSheet[i].Name;
                item = base.CreateMenuItem(this.chHI02Zoslf.StyleSheet.LpNgnRRo6Rf(i), Res.Get("ComponentsMisc,Matrix," + name), new EventHandler(this.qJIImcf6BMi));
                item.set_Tag(name);
                item.set_Checked(this.chHI02Zoslf.Style == name);
                item.set_AutoCheckOnClick(true);
                this.sdOI0oLqeNV.get_SubItems().Add(item);
            }
        }
    }
}

