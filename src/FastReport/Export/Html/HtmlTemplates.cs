namespace FastReport.Export.Html
{
    using System;
    using System.Runtime.CompilerServices;
    using System.Text;

    public class HtmlTemplates
    {
        private string uRn3xDG6bS;
        private string vsK3fSTx59;
        private string EOV3QXJxVK;
        private string pOj3drBeKe;
        private string rtp36JmfVk;
        private StringBuilder RKR3BfpYSN;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public HtmlTemplates()
        {
            this.onK30x0Lxd();
            this.fpm3PsaV0W("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.01 Transitional//EN\">");
            this.fpm3PsaV0W("<html><head>");
            this.fpm3PsaV0W("<meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\">");
            this.fpm3PsaV0W("<meta name=Generator content=\"FastReport http://www.fast-report.com\">");
            this.fpm3PsaV0W("<title>{0}</title>");
            this.uRn3xDG6bS = this.Jvg3HVwbsx();
            this.onK30x0Lxd();
            this.fpm3PsaV0W("</html>");
            this.vsK3fSTx59 = this.Jvg3HVwbsx();
            this.onK30x0Lxd();
            this.fpm3PsaV0W("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.01 Transitional//EN\">");
            this.fpm3PsaV0W("<html><head>");
            this.fpm3PsaV0W("<meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\">");
            this.fpm3PsaV0W("<meta name=Generator content=\"FastReport http://www.fast-report.com\">");
            this.fpm3PsaV0W("<title></title><style type=\"text/css\"><!--");
            this.fpm3PsaV0W("body,input,select {{ font-family:\"Lucida Grande\",Calibri,Arial,sans-serif; font-size: 8px; font-weight: bold; font-style: normal; text-align: center; vertical-align: middle; }}");
            this.fpm3PsaV0W("input {{text-align: center}}");
            this.fpm3PsaV0W(".nav {{ font-size : 9pt; color : #283e66; font-weight : bold; text-decoration : none;}}");
            this.fpm3PsaV0W("--></style><script language=\"javascript\" type=\"text/javascript\"><!--");
            this.fpm3PsaV0W("  var frPgCnt = {0}; var frRepName = \"{1}\"; var frMultipage = {2}; var frPrefix=\"{3}\";");
            this.fpm3PsaV0W("  function DoPage(PgN) {{");
            this.fpm3PsaV0W("    if ((PgN > 0) && (PgN <= frPgCnt) && (PgN != parent.frCurPage)) {{");
            this.fpm3PsaV0W("      if (frMultipage > 0)  parent.mainFrame.location = frPrefix + PgN + \".html\";");
            this.fpm3PsaV0W("      else parent.mainFrame.location = frPrefix + \".main.html#PageN\" + PgN;");
            this.fpm3PsaV0W("      UpdateNav(PgN); }} else document.PgForm.PgEdit.value = parent.frCurPage; }}");
            this.fpm3PsaV0W("  function UpdateNav(PgN) {{");
            this.fpm3PsaV0W("    parent.frCurPage = PgN; document.PgForm.PgEdit.value = PgN;");
            this.fpm3PsaV0W("    if (PgN == 1) {{ document.PgForm.bFirst.disabled = 1; document.PgForm.bPrev.disabled = 1; }}");
            this.fpm3PsaV0W("    else {{ document.PgForm.bFirst.disabled = 0; document.PgForm.bPrev.disabled = 0; }}");
            this.fpm3PsaV0W("    if (PgN == frPgCnt) {{ document.PgForm.bNext.disabled = 1; document.PgForm.bLast.disabled = 1; }}");
            this.fpm3PsaV0W("    else {{ document.PgForm.bNext.disabled = 0; document.PgForm.bLast.disabled = 0; }} }}");
            this.fpm3PsaV0W("--></script></head>");
            this.fpm3PsaV0W("<body bgcolor=\"#DDDDDD\" text=\"#000000\" leftmargin=\"0\" topmargin=\"4\" onload=\"UpdateNav(parent.frCurPage)\">");
            this.fpm3PsaV0W("<form name=\"PgForm\" onsubmit=\"DoPage(document.forms[0].PgEdit.value); return false;\" action=\"\">");
            this.fpm3PsaV0W("<table cellspacing=\"0\" align=\"left\" cellpadding=\"0\" border=\"0\" width=\"100%\">");
            this.fpm3PsaV0W("<tr valign=\"middle\">");
            this.fpm3PsaV0W("<td width=\"60\" align=\"center\"><button name=\"bFirst\" class=\"nav\" type=\"button\" onclick=\"DoPage(1); return false;\"><b>{4}</b></button></td>");
            this.fpm3PsaV0W("<td width=\"60\" align=\"center\"><button name=\"bPrev\" class=\"nav\" type=\"button\" onclick=\"DoPage(Math.max(parent.frCurPage - 1, 1)); return false;\"><b>{5}</b></button></td>");
            this.fpm3PsaV0W("<td width=\"100\" align=\"center\"><input type=\"text\" class=\"nav\" name=\"PgEdit\" value=\"parent.frCurPage\" size=\"4\"></td>");
            this.fpm3PsaV0W("<td width=\"60\" align=\"center\"><button name=\"bNext\" class=\"nav\" type=\"button\" onclick=\"DoPage(parent.frCurPage + 1); return false;\"><b>{6}</b></button></td>");
            this.fpm3PsaV0W("<td width=\"60\" align=\"center\"><button name=\"bLast\" class=\"nav\" type=\"button\" onclick=\"DoPage(frPgCnt); return false;\"><b>{7}</b></button></td>");
            this.fpm3PsaV0W("<td width=\"20\">&nbsp;</td>\r\n");
            this.fpm3PsaV0W("<td align=\"right\">{8}: <script language=\"javascript\" type=\"text/javascript\"> document.write(frPgCnt);</script></td>");
            this.fpm3PsaV0W("<td width=\"10\">&nbsp;</td>");
            this.fpm3PsaV0W("</tr></table></form></body></html>");
            this.EOV3QXJxVK = this.Jvg3HVwbsx();
            this.pOj3drBeKe = string.Empty;
            this.onK30x0Lxd();
            this.fpm3PsaV0W("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.01 Frameset//EN\" \"http://www.w3.org/TR/html4/frameset.dtd\"");
            this.fpm3PsaV0W("<html><head>");
            this.fpm3PsaV0W("<meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\">");
            this.fpm3PsaV0W("<meta name=Generator content=\"FastReport http://www.fast-report.com\">");
            this.fpm3PsaV0W("<title>{0}</title>");
            this.fpm3PsaV0W("<script language=\"javascript\" type=\"text/javascript\"> var frCurPage = 1;</script></head>");
            this.fpm3PsaV0W("<frameset rows=\"36,*\" cols=\"*\">");
            this.fpm3PsaV0W("<frame name=\"topFrame\" src=\"{1}\" noresize frameborder=\"0\" scrolling=\"no\">");
            this.fpm3PsaV0W("<frame name=\"mainFrame\" src=\"{2}\" frameborder=\"0\">");
            this.fpm3PsaV0W("</frameset>");
            this.fpm3PsaV0W("</html>");
            this.rtp36JmfVk = this.Jvg3HVwbsx();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fpm3PsaV0W(string  )
        {
            this.RKR3BfpYSN.AppendLine( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string Jvg3HVwbsx() => 
            this.RKR3BfpYSN.ToString();

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void onK30x0Lxd()
        {
            this.RKR3BfpYSN = new StringBuilder(0x200);
        }

        public string PageTemplateTitle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.uRn3xDG6bS;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.uRn3xDG6bS = value;
        }

        public string PageTemplateFooter
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.vsK3fSTx59;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.vsK3fSTx59 = value;
        }

        public string NavigatorTemplate
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.EOV3QXJxVK;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.EOV3QXJxVK = value;
        }

        public string OutlineTemplate
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.pOj3drBeKe;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.pOj3drBeKe = value;
        }

        public string IndexTemplate
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.rtp36JmfVk;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.pOj3drBeKe = value;
        }
    }
}

