namespace FastReport.Export.Email
{
    using FastReport;
    using FastReport.Export;
    using FastReport.Utils;
    using KxGwXgaOGOZk33rCU18;
    using System;
    using System.IO;
    using System.Net;
    using System.Net.Mail;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Windows.Forms;

    public class EmailExport
    {
        private string GQH3yIjOhH;
        private string[] hRu3u1I6YN;
        private string YoP3rLZw8I;
        private string WHG3cetLkw;
        private ExportBase jxC3JXvFsU;
        private EmailSettings wmu3zWdKjM;
        private FastReport.Report PiuWZG9SVJ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public EmailExport()
        {
            this.GQH3yIjOhH = "";
            this.YoP3rLZw8I = "";
            this.WHG3cetLkw = "";
            this.wmu3zWdKjM = new EmailSettings();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public EmailExport(FastReport.Report report)
        {
            this.PiuWZG9SVJ = report;
            this.GQH3yIjOhH = "";
            this.YoP3rLZw8I = "";
            this.WHG3cetLkw = "";
            this.wmu3zWdKjM = new EmailSettings();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SendEmail(FastReport.Report report)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                if (this.Export == null)
                {
                    report.PreparedPages.Save(stream);
                }
                else
                {
                    this.Export.OpenAfterExport = false;
                    if (this.Export.HasMultipleFiles)
                    {
                        this.Export.RQ2nkH6MUF(report, stream);
                    }
                    else
                    {
                        this.Export.Export(report, stream);
                    }
                }
                string fileName = report.FileName;
                fileName = !string.IsNullOrEmpty(fileName) ? Path.GetFileNameWithoutExtension(fileName) : "Report";
                string fileFilter = ".fpx";
                if (this.Export != null)
                {
                    fileFilter = this.Export.FileFilter;
                    fileFilter = fileFilter.Substring(fileFilter.LastIndexOf('.'));
                    if (this.Export.HasMultipleFiles)
                    {
                        fileFilter = ".zip";
                    }
                }
                fileName = fileName + fileFilter;
                stream.Position = 0L;
                SmtpClient client = new SmtpClient();
                using (MailMessage message = new MailMessage(new MailAddress(this.Account.Address, this.Account.Name), new MailAddress(this.Address)))
                {
                    if (this.CC != null)
                    {
                        foreach (string str3 in this.CC)
                        {
                            message.CC.Add(new MailAddress(str3));
                        }
                    }
                    message.Subject = this.Subject;
                    message.SubjectEncoding = Encoding.UTF8;
                    message.Body = this.MessageBody;
                    message.BodyEncoding = Encoding.UTF8;
                    message.Attachments.Add(new Attachment(stream, fileName));
                    client.Host = this.Account.Host;
                    client.Port = this.Account.Port;
                    if (!string.IsNullOrEmpty(this.Account.UserName) && !string.IsNullOrEmpty(this.Account.Password))
                    {
                        client.Credentials = new NetworkCredential(this.Account.UserName, this.Account.Password);
                    }
                    if (this.Account.EnableSSL)
                    {
                        client.EnableSsl = true;
                    }
                    Config.ReportSettings.Di123fOTEjW(report);
                    int num = ((int) stream.Length) / 0x400;
                    if (num < 1)
                    {
                        num = 1;
                    }
                    Config.ReportSettings.s4q23deTZ5J(report, string.Format(Res.Get("Export,Email,SendingEmail"), num));
                    try
                    {
                        client.Send(message);
                    }
                    finally
                    {
                        Config.ReportSettings.lwx23QJClUv(report);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DialogResult ShowDialog()
        {
            using (RfFhYgatmTRjXienEHQ nehq = new RfFhYgatmTRjXienEHQ(this))
            {
                return nehq.ShowDialog();
            }
        }

        public string Address
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.GQH3yIjOhH;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.GQH3yIjOhH = value;
        }

        public string[] CC
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.hRu3u1I6YN;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.hRu3u1I6YN = value;
        }

        public string Subject
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.YoP3rLZw8I;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.YoP3rLZw8I = value;
        }

        public string MessageBody
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.WHG3cetLkw;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.WHG3cetLkw = value;
        }

        public ExportBase Export
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.jxC3JXvFsU;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.jxC3JXvFsU = value;
        }

        public EmailSettings Account
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.wmu3zWdKjM;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Account");
                }
                this.wmu3zWdKjM = value;
            }
        }

        public FastReport.Report Report =>
            this.PiuWZG9SVJ;
    }
}

