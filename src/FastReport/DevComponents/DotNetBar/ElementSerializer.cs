namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Imaging;
    using System.IO;
    using System.Reflection;
    using System.Text;
    using System.Xml;

    public class ElementSerializer
    {
        private static string XmlImageName = "image";
        private static string XmlIconName = "icon";
        private static string XmlAttributeName = "name";

        private static Color ColorFromString(string sclr) => 
            (sclr != "") ? ((sclr[0] != '.') ? Color.FromArgb(XmlConvert.ToInt32(sclr)) : Color.FromName(sclr.Substring(1))) : Color.Empty;

        private static string ColorToString(Color clr) => 
            (clr.IsSystemColor || (clr.IsNamedColor || clr.IsKnownColor)) ? ("." + clr.Name) : clr.ToArgb().ToString();

        public static void Deserialize(object element, XmlElement xmlElem)
        {
            Type type = element.GetType();
            foreach (XmlAttribute attribute in xmlElem.Attributes)
            {
                string name = XmlConvert.DecodeName(attribute.Name);
                PropertyInfo property = type.GetProperty(name);
                if (property != null)
                {
                    Type propertyType = property.PropertyType;
                    if (!propertyType.IsPrimitive)
                    {
                        if (propertyType == typeof(string))
                        {
                            property.SetValue(element, attribute.Value, null);
                            continue;
                        }
                        if (propertyType.IsEnum)
                        {
                            property.SetValue(element, Enum.Parse(propertyType, attribute.Value), null);
                            continue;
                        }
                        if (propertyType == typeof(Color))
                        {
                            property.SetValue(element, ColorFromString(attribute.Value), null);
                            continue;
                        }
                        if (!(propertyType == typeof(Font)))
                        {
                            continue;
                        }
                        property.SetValue(element, FontFromString(attribute.Value), null);
                        continue;
                    }
                    if (propertyType == typeof(bool))
                    {
                        property.SetValue(element, XmlConvert.ToBoolean(attribute.Value), null);
                        continue;
                    }
                    if (propertyType == typeof(int))
                    {
                        property.SetValue(element, XmlConvert.ToInt32(attribute.Value), null);
                        continue;
                    }
                    if (propertyType == typeof(double))
                    {
                        property.SetValue(element, XmlConvert.ToDouble(attribute.Value), null);
                        continue;
                    }
                    if (propertyType == typeof(float))
                    {
                        property.SetValue(element, XmlConvert.ToSingle(attribute.Value), null);
                        continue;
                    }
                    if (propertyType == typeof(short))
                    {
                        property.SetValue(element, XmlConvert.ToInt16(attribute.Value), null);
                        continue;
                    }
                    if (propertyType == typeof(long))
                    {
                        property.SetValue(element, XmlConvert.ToInt64(attribute.Value), null);
                        continue;
                    }
                    if (propertyType == typeof(byte))
                    {
                        property.SetValue(element, XmlConvert.ToByte(attribute.Value), null);
                        continue;
                    }
                    if (propertyType == typeof(char))
                    {
                        property.SetValue(element, XmlConvert.ToChar(attribute.Value), null);
                        continue;
                    }
                    if (propertyType == typeof(decimal))
                    {
                        property.SetValue(element, XmlConvert.ToDecimal(attribute.Value), null);
                        continue;
                    }
                    if (propertyType == typeof(Guid))
                    {
                        property.SetValue(element, XmlConvert.ToGuid(attribute.Value), null);
                        continue;
                    }
                    if (propertyType == typeof(sbyte))
                    {
                        property.SetValue(element, XmlConvert.ToSByte(attribute.Value), null);
                        continue;
                    }
                    if (propertyType == typeof(TimeSpan))
                    {
                        property.SetValue(element, XmlConvert.ToTimeSpan(attribute.Value), null);
                        continue;
                    }
                    if (propertyType == typeof(ushort))
                    {
                        property.SetValue(element, XmlConvert.ToUInt16(attribute.Value), null);
                        continue;
                    }
                    if (propertyType == typeof(uint))
                    {
                        property.SetValue(element, XmlConvert.ToUInt32(attribute.Value), null);
                        continue;
                    }
                    if (propertyType == typeof(ulong))
                    {
                        property.SetValue(element, XmlConvert.ToUInt64(attribute.Value), null);
                    }
                }
            }
            foreach (XmlElement element2 in xmlElem.ChildNodes)
            {
                if (element2.Name == XmlImageName)
                {
                    PropertyInfo property = type.GetProperty(XmlConvert.DecodeName(element2.GetAttribute(XmlAttributeName)));
                    if (property == null)
                    {
                        continue;
                    }
                    property.SetValue(element, DeserializeImage(element2), null);
                    continue;
                }
                if (element2.Name == XmlIconName)
                {
                    PropertyInfo property = type.GetProperty(XmlConvert.DecodeName(element2.GetAttribute(XmlAttributeName)));
                    if (property != null)
                    {
                        property.SetValue(element, DeserializeIcon(element2), null);
                    }
                }
            }
        }

        public static Icon DeserializeIcon(XmlElement xml)
        {
            if ((xml == null) || (xml.InnerText == ""))
            {
                return null;
            }
            bool flag = false;
            if (xml.HasAttribute("encoding") && (xml.GetAttribute("encoding") == "binhex"))
            {
                flag = true;
            }
            XmlTextReader reader2 = new XmlTextReader(new StringReader(xml.OuterXml));
            MemoryStream stream = new MemoryStream(0x400);
            reader2.Read();
            byte[] array = new byte[0x400];
            int count = 0;
            if (flag)
            {
                do
                {
                    count = reader2.ReadBinHex(array, 0, 0x400);
                    if (count > 0)
                    {
                        stream.Write(array, 0, count);
                    }
                }
                while (count != 0);
            }
            else
            {
                do
                {
                    count = reader2.ReadBase64(array, 0, 0x400);
                    if (count > 0)
                    {
                        stream.Write(array, 0, count);
                    }
                }
                while (count != 0);
            }
            stream.Position = 0L;
            return new Icon(stream);
        }

        public static Image DeserializeImage(XmlElement xml)
        {
            if ((xml == null) || (xml.InnerText == ""))
            {
                return null;
            }
            XmlTextReader reader2 = new XmlTextReader(new StringReader(xml.OuterXml));
            MemoryStream stream = new MemoryStream(0x400);
            reader2.Read();
            byte[] array = new byte[0x400];
            int count = 0;
            while (true)
            {
                count = reader2.ReadBase64(array, 0, 0x400);
                if (count > 0)
                {
                    stream.Write(array, 0, count);
                }
                if (count == 0)
                {
                    return Image.FromStream(stream);
                }
            }
        }

        private static Font FontFromString(string fontString)
        {
            if (fontString == "")
            {
                return null;
            }
            string[] strArray = fontString.Split(new char[] { ',' });
            FontStyle regular = FontStyle.Regular;
            if (XmlConvert.ToBoolean(strArray[2]))
            {
                regular |= FontStyle.Bold;
            }
            if (XmlConvert.ToBoolean(strArray[3]))
            {
                regular |= FontStyle.Italic;
            }
            if (XmlConvert.ToBoolean(strArray[4]))
            {
                regular |= FontStyle.Underline;
            }
            if (XmlConvert.ToBoolean(strArray[5]))
            {
                regular |= FontStyle.Strikeout;
            }
            return new Font(strArray[0], XmlConvert.ToSingle(strArray[1]), regular);
        }

        private static string FontToString(Font font)
        {
            if (font == null)
            {
                return "";
            }
            string[] strArray = new string[] { font.Name, ",", XmlConvert.ToString(font.Size), ",", XmlConvert.ToString(font.Bold), ",", XmlConvert.ToString(font.Italic), ",", XmlConvert.ToString(font.Underline) };
            strArray[9] = ",";
            strArray[10] = XmlConvert.ToString(font.Strikeout);
            return string.Concat(strArray);
        }

        public static void Serialize(object element, XmlElement xmlElem)
        {
            PropertyInfo[] properties = element.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            int index = 0;
            while (true)
            {
                while (true)
                {
                    if (index >= properties.Length)
                    {
                        return;
                    }
                    PropertyInfo info = properties[index];
                    if (info.GetCustomAttributes(typeof(DevCoSerialize), true).Length > 0)
                    {
                        object[] customAttributes = info.GetCustomAttributes(typeof(DefaultValueAttribute), true);
                        if (customAttributes.Length > 0)
                        {
                            DefaultValueAttribute attribute = customAttributes[0] as DefaultValueAttribute;
                            object obj2 = info.GetValue(element, null);
                            if ((obj2 == attribute.Value) || ((obj2 != null) && ((attribute.Value != null) && obj2.Equals(attribute.Value))))
                            {
                                break;
                            }
                        }
                        else if (element.GetType().GetMethod("ShouldSerialize" + info.Name, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance) != null)
                        {
                            object obj3 = element.GetType().GetMethod("ShouldSerialize" + info.Name, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance).Invoke(element, null);
                            if ((obj3 as bool) && !((bool) obj3))
                            {
                                break;
                            }
                        }
                        string name = XmlConvert.EncodeName(info.Name);
                        Type propertyType = info.PropertyType;
                        if (!propertyType.IsPrimitive && ((propertyType != typeof(string)) && !propertyType.IsEnum))
                        {
                            if (propertyType == typeof(Color))
                            {
                                xmlElem.SetAttribute(name, ColorToString((Color) info.GetValue(element, null)));
                            }
                            else if (propertyType == typeof(Image))
                            {
                                XmlElement newChild = xmlElem.OwnerDocument.CreateElement(XmlImageName);
                                newChild.SetAttribute(XmlAttributeName, name);
                                xmlElem.AppendChild(newChild);
                                SerializeImage((Image) info.GetValue(element, null), newChild);
                            }
                            else if (propertyType == typeof(Icon))
                            {
                                XmlElement newChild = xmlElem.OwnerDocument.CreateElement(XmlIconName);
                                newChild.SetAttribute(XmlAttributeName, name);
                                xmlElem.AppendChild(newChild);
                                SerializeIcon((Icon) info.GetValue(element, null), newChild);
                            }
                            else
                            {
                                if (!(propertyType == typeof(Font)))
                                {
                                    string[] strArray2 = new string[] { "Unsupported serialization type '", propertyType.ToString(), "'' on property '", name, "'" };
                                    throw new ApplicationException(string.Concat(strArray2));
                                }
                                xmlElem.SetAttribute(name, FontToString((Font) info.GetValue(element, null)));
                            }
                        }
                        else if (propertyType == typeof(string))
                        {
                            xmlElem.SetAttribute(name, info.GetValue(element, null).ToString());
                        }
                        else if (propertyType.IsEnum)
                        {
                            xmlElem.SetAttribute(name, Enum.Format(propertyType, info.GetValue(element, null), "g"));
                        }
                        else if (propertyType == typeof(bool))
                        {
                            xmlElem.SetAttribute(name, XmlConvert.ToString((bool) info.GetValue(element, null)));
                        }
                        else if (propertyType == typeof(int))
                        {
                            xmlElem.SetAttribute(name, XmlConvert.ToString((int) info.GetValue(element, null)));
                        }
                        else if (propertyType == typeof(double))
                        {
                            xmlElem.SetAttribute(name, XmlConvert.ToString((double) info.GetValue(element, null)));
                        }
                        else if (propertyType == typeof(float))
                        {
                            xmlElem.SetAttribute(name, XmlConvert.ToString((float) info.GetValue(element, null)));
                        }
                        else if (propertyType == typeof(short))
                        {
                            xmlElem.SetAttribute(name, XmlConvert.ToString((short) info.GetValue(element, null)));
                        }
                        else if (propertyType == typeof(long))
                        {
                            xmlElem.SetAttribute(name, XmlConvert.ToString((long) info.GetValue(element, null)));
                        }
                        else if (propertyType == typeof(byte))
                        {
                            xmlElem.SetAttribute(name, XmlConvert.ToString((byte) info.GetValue(element, null)));
                        }
                        else if (propertyType == typeof(char))
                        {
                            xmlElem.SetAttribute(name, XmlConvert.ToString((char) info.GetValue(element, null)));
                        }
                        else if (propertyType == typeof(decimal))
                        {
                            xmlElem.SetAttribute(name, XmlConvert.ToString((decimal) info.GetValue(element, null)));
                        }
                        else if (propertyType == typeof(Guid))
                        {
                            xmlElem.SetAttribute(name, XmlConvert.ToString((Guid) info.GetValue(element, null)));
                        }
                        else if (propertyType == typeof(sbyte))
                        {
                            xmlElem.SetAttribute(name, XmlConvert.ToString((sbyte) info.GetValue(element, null)));
                        }
                        else if (propertyType == typeof(TimeSpan))
                        {
                            xmlElem.SetAttribute(name, XmlConvert.ToString((TimeSpan) info.GetValue(element, null)));
                        }
                        else if (propertyType == typeof(ushort))
                        {
                            xmlElem.SetAttribute(name, XmlConvert.ToString((ushort) info.GetValue(element, null)));
                        }
                        else if (propertyType == typeof(uint))
                        {
                            xmlElem.SetAttribute(name, XmlConvert.ToString((uint) info.GetValue(element, null)));
                        }
                        else
                        {
                            if (!(propertyType == typeof(ulong)))
                            {
                                string[] strArray = new string[] { "Unsupported serialization type '", propertyType.ToString(), "' on property '", name, "'" };
                                throw new ApplicationException(string.Concat(strArray));
                            }
                            xmlElem.SetAttribute(name, XmlConvert.ToString((ulong) info.GetValue(element, null)));
                        }
                    }
                    break;
                }
                index++;
            }
        }

        public static void SerializeIcon(Icon icon, XmlElement xml)
        {
            if (icon != null)
            {
                MemoryStream outputStream = new MemoryStream(0x400);
                icon.Save(outputStream);
                StringBuilder sb = new StringBuilder();
                XmlTextWriter writer2 = new XmlTextWriter(new StringWriter(sb));
                xml.SetAttribute("encoding", "binhex");
                writer2.WriteBinHex(outputStream.GetBuffer(), 0, (int) outputStream.Length);
                xml.InnerText = sb.ToString();
            }
        }

        public static void SerializeImage(Image image, XmlElement xml)
        {
            if (image != null)
            {
                MemoryStream stream = new MemoryStream(0x400);
                image.Save(stream, ImageFormat.Png);
                StringBuilder sb = new StringBuilder();
                new XmlTextWriter(new StringWriter(sb)).WriteBase64(stream.GetBuffer(), 0, (int) stream.Length);
                xml.InnerText = sb.ToString();
            }
        }
    }
}

