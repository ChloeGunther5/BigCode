namespace MemXXHJeim9sI0EXOeg
{
    using FastReport.Data;
    using FastReport.Design;
    using FastReport.Design.ToolWindows;
    using FastReport.Editor;
    using FastReport.Editor.Common;
    using FastReport.Editor.Syntax;
    using FastReport.Forms;
    using FastReport.Utils;
    using FMCENJfHrGa00UfobBL;
    using gHaJ1q0Jws7qR8EFu0U;
    using n4RD3KHmo5SVOGUsul6;
    using PpJeKgFoGsbUN71M46h;
    using System;
    using System.Drawing;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class e2aK0oJvrewt68IdeCL : GP1vqyHlpY8WBAOSwum
    {
        private SyntaxEdit t84I44FtwUo;
        private TextSource sDlI41ob5C5;
        private bool vNRI4Od5p10;
        private string zL5I4vnAbuU;
        private int kAZI4NXOR6c;
        private int mMdI4L9vuY8;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public e2aK0oJvrewt68IdeCL(Designer  ) : base( )
        {
            base.Name = "Code";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void APOI7JETESp()
        {
            this.kAZI4NXOR6c = SyntaxConsts.DefaultHintDelay;
            this.mMdI4L9vuY8 = SyntaxConsts.DefaultCompletionDelay;
            this.vNRI4Od5p10 = true;
            this.sDlI41ob5C5 = new TextSource();
            this.t84I44FtwUo = new SyntaxEdit();
            this.t84I44FtwUo.Dock = DockStyle.Fill;
            this.t84I44FtwUo.set_BorderStyle(0);
            this.t84I44FtwUo.set_Source(this.sDlI41ob5C5);
            this.t84I44FtwUo.AllowDrop = true;
            this.t84I44FtwUo.DragOver += new DragEventHandler(this.wwXI4giGTbO);
            this.t84I44FtwUo.DragDrop += new DragEventHandler(this.q9UI4VDKWFc);
            base.Controls.Add(this.t84I44FtwUo);
            this.t84I44FtwUo.set_IndentOptions(3);
            this.t84I44FtwUo.set_NavigateOptions(1);
            this.t84I44FtwUo.get_Braces().set_BracesOptions(3);
            this.t84I44FtwUo.get_Braces().set_BackColor(Color.LightGray);
            this.t84I44FtwUo.get_Braces().set_Style(FontStyle.Regular);
            this.t84I44FtwUo.get_Scroll().set_ScrollBars(RichTextBoxScrollBars.Both);
            this.t84I44FtwUo.get_Scroll().set_Options(0x61);
            this.t84I44FtwUo.get_Outlining().set_AllowOutlining(true);
            this.t84I44FtwUo.get_DisplayLines().set_UseSpaces(true);
            this.t84I44FtwUo.add_SplitHorz(new EventHandler(this.pu7I42TylsO));
            this.t84I44FtwUo.add_SplitVert(new EventHandler(this.XFtI4Id6nsj));
            this.t84I44FtwUo.TextChanged += new EventHandler(this.yeGI4onsKh7);
            this.t84I44FtwUo.ImeMode = ImeMode.On;
            this.c4UI4l6XgQ7();
            this.ATII4ZqSlEL();
            this.dtvI4YIQOlQ();
            this.oR9I7z9FyRY();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ATII4ZqSlEL()
        {
            this.t84I44FtwUo.get_Gutter().set_BrushColor(UIStyleUtils.GetControlColor(base.Designer.UIStyle));
            this.t84I44FtwUo.get_Gutter().set_PenColor(this.t84I44FtwUo.get_Gutter().get_BrushColor());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool BJjI4XGt069() => 
            this.Source.CanRedo();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void c4UI4l6XgQ7()
        {
            SyntaxConsts.DefaultHintDelay = WAJ7OPfdNOvYXNxlxbv.EnableCodeCompletion ? this.kAZI4NXOR6c : 0x7fffffff;
            SyntaxConsts.DefaultCompletionDelay = WAJ7OPfdNOvYXNxlxbv.EnableCodeCompletion ? this.mMdI4L9vuY8 : 0x7fffffff;
            this.Edit.set_NavigateOptions(WAJ7OPfdNOvYXNxlxbv.EnableVirtualSpace ? ((NavigateOptions) 1) : ((NavigateOptions) 0));
            this.Edit.get_DisplayLines().set_UseSpaces(WAJ7OPfdNOvYXNxlxbv.UseSpaces);
            this.Edit.get_Outlining().set_AllowOutlining(WAJ7OPfdNOvYXNxlxbv.AllowOutlining);
            int[] numArray = new int[] { WAJ7OPfdNOvYXNxlxbv.TabSize };
            this.Edit.get_DisplayLines().set_TabStops(numArray);
            this.t84I44FtwUo.get_Gutter().set_Options(WAJ7OPfdNOvYXNxlxbv.LineNumbers ? ((GutterOptions) 1) : ((GutterOptions) 0));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dtvI4YIQOlQ()
        {
            MyRes res = new MyRes("Designer,Menu,Edit");
            StringConsts.MenuUndoCaption = res.Get("Undo");
            StringConsts.MenuRedoCaption = res.Get("Redo");
            StringConsts.MenuCutCaption = res.Get("Cut");
            StringConsts.MenuCopyCaption = res.Get("Copy");
            StringConsts.MenuPasteCaption = res.Get("Paste");
            StringConsts.MenuDeleteCaption = res.Get("Delete");
            StringConsts.MenuSelectAllCaption = res.Get("SelectAll");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void EVhI48lqKTa()
        {
            this.Edit.get_Selection().Cut();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void FillObjects(bool  )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool fKQI4n0bh4o() => 
            this.Source.CanUndo();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override DesignerOptionsPage GetOptionsPage() => 
            new xbExXkFDmSdlyhbY9xh(this);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void hI4I4k0qn1d()
        {
            this.Edit.get_Selection().Copy();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            if (this.vNRI4Od5p10)
            {
                this.dtvI4YIQOlQ();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void oR9I7z9FyRY()
        {
            this.Edit.get_Source().set_Text(this.zL5I4vnAbuU);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void PageActivated()
        {
            base.PageActivated();
            this.c4UI4l6XgQ7();
            this.wYkI4AB3erR();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void PageDeactivated()
        {
            base.PageDeactivated();
            if (this.vNRI4Od5p10)
            {
                this.zVwI4pG5IhX();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pu7I42TylsO(object  , EventArgs  )
        {
            this.Edit.get_HorzSplitEdit().set_BorderStyle(this.Edit.get_BorderStyle());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void q9UI4VDKWFc(object  , DragEventArgs  )
        {
            DictionaryWindow.DraggedItem data = (DictionaryWindow.DraggedItem)  .Data.GetData(typeof(DictionaryWindow.DraggedItem));
            if (data != null)
            {
                KWd2xR0FLiOOWGhwgVY gvy = base.Designer.ActiveReport.Report.RdWgMqf6b8O();
                string str = "";
                str = !(data.Obj is Column) ? (!(data.Obj is SystemVariable) ? (!(data.Obj is Parameter) ? (!(data.Obj is Total) ? (!(data.Obj is MethodInfo) ? ("Report.Calc(\"" + data.Text + "\")") : data.Text) : gvy.un8jF3fr5nL(data.Text)) : gvy.k7vjmV2cPAL(data.Obj as Parameter)) : gvy.Tr3jmzM51TF(data.Obj as Parameter)) : gvy.m5LjmZqRmva(data.Text, (data.Obj as Column).DataType);
                this.Edit.get_Selection().InsertString(str);
                this.Edit.Focus();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void RestoreState()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SaveState()
        {
            WAJ7OPfdNOvYXNxlxbv.mGKIsnSrlE5();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void UpdateUIStyle()
        {
            base.UpdateUIStyle();
            if (this.vNRI4Od5p10)
            {
                this.ATII4ZqSlEL();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wwXI4giGTbO(object  , DragEventArgs  )
        {
            if (((DictionaryWindow.DraggedItem)  .Data.GetData(typeof(DictionaryWindow.DraggedItem))) != null)
            {
                Point point = this.Edit.PointToClient(new Point( .X,  .Y));
                HitTestInfo info = new HitTestInfo();
                this.Edit.GetHitTest(point, ref info);
                if ((info.Pos != -1) && (info.Line != -1))
                {
                    this.Edit.set_Position(new Point(info.Pos, info.Line));
                }
                 .Effect =  .AllowedEffect;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void wYkI4AB3erR()
        {
            SyntaxParser parser = base.Designer.ActiveReport.Report.RdWgMqf6b8O().Ai52QY6TsEi();
            this.Edit.set_Lexer(parser);
            this.Source.set_Lexer(parser);
            this.Source.FormatText();
            base.Designer.ActiveReport.Report.RdWgMqf6b8O().pSX2QpdKl8D();
            this.Edit.Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void XFtI4Id6nsj(object  , EventArgs  )
        {
            this.Edit.get_VertSplitEdit().set_BorderStyle(this.Edit.get_BorderStyle());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void xYOI450AUBc()
        {
            this.Edit.get_Selection().Paste();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yeGI4onsKh7(object  , EventArgs  )
        {
            base.Designer.SetModified(this, "Script-no-undo");
            IDesignerPlugin plugin = base.Designer.Plugins.Find("StandardToolbar");
            if (plugin != null)
            {
                plugin.UpdateContent();
            }
            IDesignerPlugin plugin2 = base.Designer.Plugins.Find("MainMenu");
            if (plugin2 != null)
            {
                plugin2.UpdateContent();
            }
            if (!this.Edit.Focused)
            {
                this.Edit.Focus();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void zVwI4pG5IhX()
        {
            if (this.Edit.get_Modified())
            {
                this.Edit.set_Modified(false);
                base.Designer.SetModified(this, "Script");
            }
        }

        public SyntaxEdit Edit
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                if (!this.vNRI4Od5p10)
                {
                    this.APOI7JETESp();
                }
                return this.t84I44FtwUo;
            }
        }

        public TextSource Source
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                if (!this.vNRI4Od5p10)
                {
                    this.APOI7JETESp();
                }
                return this.sDlI41ob5C5;
            }
        }

        public string Script
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.vNRI4Od5p10 ? this.Edit.get_Source().get_Text() : this.zL5I4vnAbuU;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.zL5I4vnAbuU = value;
                if (this.vNRI4Od5p10)
                {
                    this.oR9I7z9FyRY();
                }
            }
        }
    }
}

