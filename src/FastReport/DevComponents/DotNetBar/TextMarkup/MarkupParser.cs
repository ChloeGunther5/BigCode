namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using System;
    using System.Collections;
    using System.IO;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Xml;

    internal class MarkupParser
    {
        private static string TextElementName = "text";
        private static string BodyTag = "body";

        public static MarkupElement CreateMarkupElement(string elementName) => 
            ((elementName == "b") || (elementName == "strong")) ? ((MarkupElement) new Strong()) : (((elementName == "i") || (elementName == "em")) ? ((MarkupElement) new Italic()) : ((elementName != "u") ? ((elementName != "br") ? ((elementName != "expand") ? ((elementName != "a") ? ((elementName != "p") ? ((elementName != "div") ? ((elementName != "span") ? ((elementName != "img") ? ((elementName != "h1") ? ((elementName != "h2") ? ((elementName != "h3") ? ((elementName != "h4") ? ((elementName != "h5") ? ((elementName != "h6") ? ((elementName != "font") ? (((elementName == "s") || (elementName == "strike")) ? ((MarkupElement) new Strike()) : ((elementName != TextElementName) ? ((elementName != "symbol") ? null : ((MarkupElement) new SymbolElement())) : ((MarkupElement) new TextElement()))) : ((MarkupElement) new FontElement())) : ((MarkupElement) new Heading(6))) : ((MarkupElement) new Heading(5))) : ((MarkupElement) new Heading(4))) : ((MarkupElement) new Heading(3))) : ((MarkupElement) new Heading(2))) : ((MarkupElement) new Heading())) : ((MarkupElement) new ImageElement())) : ((MarkupElement) new Span())) : ((MarkupElement) new Div())) : ((MarkupElement) new Paragraph())) : ((MarkupElement) new HyperLink())) : ((MarkupElement) new ExpandElement())) : ((MarkupElement) new NewLine())) : ((MarkupElement) new Underline())));

        public static bool IsMarkup(ref string text) => 
            (text != null) && ((text.IndexOf("</") >= 0) || (text.IndexOf("/>") >= 0));

        public static BodyElement Parse(string text)
        {
            BodyElement element9;
            StringBuilder builder = new StringBuilder(text.Length);
            BodyElement element = new BodyElement {
                HasExpandElement = false
            };
            MarkupElement objB = element;
            Stack stack = new Stack();
            stack.Push(element);
            text = text.Replace("&nbsp;", "{ent_nbsp}");
            text = text.Replace("&zwsp;", "{ent_zwsp}");
            text = text.Replace("&lt;", "{ent_lt}");
            text = text.Replace("&gt;", "{ent_gt}");
            text = text.Replace("&amp;", "{ent_amp}");
            text = text.Replace("|", "{ent_l}");
            text = text.Replace("&", "|");
            text = text.Replace("{ent_nbsp}", "&nbsp;");
            text = text.Replace("{ent_zwsp}", "&zwsp;");
            text = text.Replace("{ent_lt}", "&lt;");
            text = text.Replace("{ent_gt}", "&gt;");
            string[] strArray2 = new string[] { "<", BodyTag, ">", text, "</", BodyTag, ">" };
            StringReader input = new StringReader(string.Concat(strArray2));
            try
            {
                string[] strArray;
                bool flag;
                int num;
                XmlTextReader reader = new XmlTextReader(input);
                goto TR_003E;
            TR_0017:
                num++;
            TR_0021:
                while (true)
                {
                    if (num >= strArray.Length)
                    {
                        break;
                    }
                    if (strArray[num].Length != 0)
                    {
                        flag = false;
                    }
                    else if (flag)
                    {
                        goto TR_0017;
                    }
                    else
                    {
                        flag = true;
                    }
                    TextElement markupElement = CreateMarkupElement(TextElementName) as TextElement;
                    markupElement.Text = strArray[num].Replace("|", "&");
                    markupElement.Text = markupElement.Text.Replace("{ent_l}", "|");
                    markupElement.Text = markupElement.Text.Replace("{ent_amp}", "&&");
                    builder.Append(markupElement.Text + " ");
                    if (num < (strArray.Length - 1))
                    {
                        markupElement.TrailingSpace = true;
                        flag = true;
                    }
                    objB.Elements.Add(markupElement);
                    goto TR_0017;
                }
            TR_003E:
                while (true)
                {
                    if (reader.Read())
                    {
                        if (reader.NodeType == XmlNodeType.Element)
                        {
                            if (reader.Name == BodyTag)
                            {
                                continue;
                            }
                            MarkupElement markupElement = CreateMarkupElement(reader.Name);
                            if (markupElement == null)
                            {
                                reader.Skip();
                                continue;
                            }
                            if (markupElement is ExpandElement)
                            {
                                element.HasExpandElement = true;
                            }
                            if (markupElement is IActiveMarkupElement)
                            {
                                element.ActiveElements.Add(markupElement);
                            }
                            if (reader.AttributeCount > 0)
                            {
                                markupElement.ReadAttributes(reader);
                                reader.MoveToElement();
                            }
                            objB.Elements.Add(markupElement);
                            if (markupElement is ContainerElement)
                            {
                                objB = markupElement;
                            }
                            if (!reader.IsEmptyElement)
                            {
                                stack.Push(markupElement);
                            }
                            continue;
                        }
                        if (reader.NodeType != XmlNodeType.Text)
                        {
                            if (reader.NodeType == XmlNodeType.Whitespace)
                            {
                                if (reader.Value.IndexOf(' ') < 0)
                                {
                                    continue;
                                }
                                TextElement element6 = CreateMarkupElement(TextElementName) as TextElement;
                                element6.TrailingSpace = true;
                                objB.Elements.Add(element6);
                                continue;
                            }
                            if (reader.NodeType != XmlNodeType.EntityReference)
                            {
                                if (reader.NodeType != XmlNodeType.EndElement)
                                {
                                    continue;
                                }
                                MarkupElement objA = stack.Pop() as MarkupElement;
                                if (!ReferenceEquals(objA, objB))
                                {
                                    objB.Elements.Add(new EndMarkupElement(objA));
                                    continue;
                                }
                                if (ReferenceEquals(objB, element))
                                {
                                    continue;
                                }
                                objB = objB.Parent;
                                continue;
                            }
                            TextElement markupElement = CreateMarkupElement(TextElementName) as TextElement;
                            if (reader.Name == "nbsp")
                            {
                                markupElement.TrailingSpace = true;
                            }
                            else if (reader.Name == "zwsp")
                            {
                                markupElement.TrailingSpace = false;
                            }
                            else
                            {
                                markupElement.Text = reader.Name;
                            }
                            markupElement.EnablePrefixHandling = false;
                            objB.Elements.Add(markupElement);
                            continue;
                        }
                        if (reader.Value.Length == 1)
                        {
                            TextElement markupElement = CreateMarkupElement(TextElementName) as TextElement;
                            if (reader.Value == " ")
                            {
                                markupElement.TrailingSpace = true;
                                builder.Append(' ');
                            }
                            else
                            {
                                markupElement.Text = reader.Value;
                                markupElement.Text = markupElement.Text.Replace("|", "&");
                                markupElement.Text = markupElement.Text.Replace("{ent_l}", "|");
                                markupElement.Text = markupElement.Text.Replace("{ent_amp}", "&&");
                                builder.Append(markupElement.Text + " ");
                            }
                            objB.Elements.Add(markupElement);
                            continue;
                        }
                        string str = reader.Value;
                        if (str.StartsWith("\r\n"))
                        {
                            str = str.TrimStart(new char[] { '\r', '\n' });
                        }
                        strArray = str.Replace("\r\n", " ").Split(new char[] { ' ' });
                        flag = false;
                        if ((objB.Elements.Count > 0) && (objB.Elements[objB.Elements.Count - 1] is NewLine))
                        {
                            flag = true;
                        }
                        num = 0;
                    }
                    else
                    {
                        element.PlainText = builder.ToString();
                        return element;
                    }
                    break;
                }
                goto TR_0021;
            }
            catch
            {
                element9 = null;
            }
            return element9;
        }

        internal static string RemoveExpand(string text) => 
            Regex.Replace(text, "<expand.*?>", "", RegexOptions.IgnoreCase);
    }
}

