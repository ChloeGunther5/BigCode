namespace FastReport.Cloud.OAuth
{
    using FastReport.Cloud;
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Security.Cryptography;
    using System.Text;
    using Vq5ceLfP8YnqSCuwcwy;

    public class Auth
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public string BuildSignedUrl(string baseTokenUrl, string method, ConsumerContext consumer, Token token)
        {
            string str = "";
            string str2 = "";
            string str4 = this.gg42DTKixjc();
            string str5 = sSm26Cf6xvYvivLBfN6.I1MIsUTOwBy(this.Qu92DEwx1BP(new Uri(baseTokenUrl), consumer, token, method, str4, this.nhx2DsRHhmQ(), out str, out str2));
            StringBuilder builder = new StringBuilder(str);
            builder.AppendFormat("?", new object[0]);
            builder.AppendFormat(str2, new object[0]);
            builder.AppendFormat("&oauth_signature={0}", str5);
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string C192DRiqLpJ(string  )
        {
            string str = "";
            if (!string.IsNullOrEmpty( ))
            {
                StringBuilder builder = new StringBuilder( .Length);
                int num = 0;
                while (true)
                {
                    if (num >=  .Length)
                    {
                        str = builder.ToString();
                        break;
                    }
                    if ("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789.~_-".IndexOf( [num]) >= 0)
                    {
                        builder.Append( [num]);
                    }
                    else
                    {
                        byte[] bytes = Encoding.UTF8.GetBytes( [num].ToString());
                        for (int i = 0; i < bytes.Length; i++)
                        {
                            object[] args = new object[] { bytes[i] };
                            builder.AppendFormat(CultureInfo.InvariantCulture, "%{0:X2}", args);
                        }
                    }
                    num++;
                }
            }
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string gg42DTKixjc()
        {
            DateTime time = new DateTime(0x7b2, 1, 1, 0, 0, 0, 0);
            return Convert.ToInt64((DateTime.UtcNow - time).TotalSeconds).ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string i6F2DUTu5eo(List<RequestParameter> d1uP8AAzqVF0Z5eWJ39)
        {
            StringBuilder builder = new StringBuilder();
            foreach (RequestParameter parameter in d1uP8AAzqVF0Z5eWJ39)
            {
                builder.AppendFormat("{0}={1}", parameter.Name, parameter.Value);
                builder.Append("&");
            }
            builder.Remove(builder.Length - 1, 1);
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string nhx2DsRHhmQ() => 
            new Random().Next().ToString();

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string Qu92DEwx1BP(Uri  , ConsumerContext  , Token  , string  , string  , string  , out string  , out string  )
        {
              = "";
              = "";
            string str = "";
            StringBuilder builder = new StringBuilder();
            string signatureMethod =  .SignatureMethod;
            if (signatureMethod != null)
            {
                if (signatureMethod == "PLAINTEXT")
                {
                    builder.AppendFormat("{0}&{1}",  .ConsumerSecret,  .TokenSecret);
                    str = builder.ToString();
                }
                else if (signatureMethod == "HMAC-SHA1")
                {
                    string str2 = this.Sv32DCv7cdg( ,  ,  ,  ,  ,  , out  , out  );
                    using (HMACSHA1 hmacsha = new HMACSHA1())
                    {
                        hmacsha.Key = Encoding.UTF8.GetBytes($"{this.C192DRiqLpJ( .ConsumerSecret)}&{this.C192DRiqLpJ( .TokenSecret)}");
                        str = this.VOu2DjeHRFJ(str2, hmacsha);
                    }
                }
                else
                {
                    goto TR_0000;
                }
                return str;
            }
        TR_0000:
            throw new ArgumentException("Unknown signature method", "signatureMethod");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private List<RequestParameter> SQJ2DtpPeuN(string  )
        {
            List<RequestParameter> list = new List<RequestParameter>();
            if ( .StartsWith("?"))
            {
                  =  .Remove(0, 1);
            }
            if (!string.IsNullOrEmpty( ))
            {
                foreach (string str in  .Split(new char[] { '&' }))
                {
                    if (!string.IsNullOrEmpty(str) && !str.StartsWith("oauth_"))
                    {
                        if (str.IndexOf('=') < 0)
                        {
                            list.Add(new RequestParameter(str, ""));
                        }
                        else
                        {
                            string[] strArray2 = str.Split(new char[] { '=' });
                            list.Add(new RequestParameter(strArray2[0], strArray2[1]));
                        }
                    }
                }
            }
            return list;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string Sv32DCv7cdg(Uri  , ConsumerContext  , Token  , string  , string  , string  , out string  , out string  )
        {
              = "";
              = "";
            List<RequestParameter> list = this.SQJ2DtpPeuN( .Query);
            list.Add(new RequestParameter("oauth_version", "1.0"));
            list.Add(new RequestParameter("oauth_nonce",  ));
            list.Add(new RequestParameter("oauth_timestamp",  ));
            list.Add(new RequestParameter("oauth_signature_method",  .SignatureMethod));
            list.Add(new RequestParameter("oauth_consumer_key",  .ConsumerKey));
            if (!string.IsNullOrEmpty( .TokenKey))
            {
                list.Add(new RequestParameter("oauth_token",  .TokenKey));
            }
            list.Sort(new RequestParameterComparer());
              = this.i6F2DUTu5eo(list);
              = $"{ .Scheme}://{ .Host}";
            if ((( .Scheme != "http") || ( .Port != 80)) && (( .Scheme != "https") || ( .Port != 0x1bb)))
            {
                  =   + ":" +  .Port;
            }
              =   +  .AbsolutePath;
            StringBuilder builder = new StringBuilder();
            builder.AppendFormat("{0}&",  );
            builder.AppendFormat("{0}&", this.C192DRiqLpJ( ));
            builder.AppendFormat("{0}", this.C192DRiqLpJ( ));
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string VOu2DjeHRFJ(string  , HashAlgorithm  )
        {
            string str = "";
            if (!string.IsNullOrEmpty( ))
            {
                byte[] bytes = Encoding.UTF8.GetBytes( );
                str = Convert.ToBase64String( .ComputeHash(bytes));
            }
            return str;
        }
    }
}

