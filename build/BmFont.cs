using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;

[assembly: System.Reflection.AssemblyVersion("1.0.0.0")]

namespace BmFont
{
    public class FontInfo
    {
        public string Face { get; set; }
        public int Size { get; set; }
        public int Bold { get; set; }
        public int Italic { get; set; }
        public string CharSet { get; set; }
        public int Unicode { get; set; }
        public int StretchH { get; set; }
        public int Smooth { get; set; }
        public int AA { get; set; }
        public string Padding { get; set; }
        public string Spacing { get; set; }
        public int Outline { get; set; }
    }

    public class FontCommon
    {
        public int LineHeight { get; set; }
        public int Base { get; set; }
        public int ScaleW { get; set; }
        public int ScaleH { get; set; }
        public int Pages { get; set; }
        public int Packed { get; set; }
        public int AlphaChnl { get; set; }
        public int RedChnl { get; set; }
        public int GreenChnl { get; set; }
        public int BlueChnl { get; set; }
    }

    public class FontPage
    {
        public int ID { get; set; }
        public string File { get; set; }
    }

    public class FontChar
    {
        public int ID { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public int XOffset { get; set; }
        public int YOffset { get; set; }
        public int XAdvance { get; set; }
        public int Page { get; set; }
        public int Chnl { get; set; }
    }

    public class FontKerning
    {
        public int First { get; set; }
        public int Second { get; set; }
        public int Amount { get; set; }
    }

    public class FontFile
    {
        public FontInfo Info { get; set; }
        public FontCommon Common { get; set; }
        public List<FontPage> Pages { get; set; } = new List<FontPage>();
        public List<FontChar> Chars { get; set; } = new List<FontChar>();
        public List<FontKerning> Kernings { get; set; } = new List<FontKerning>();
    }

    public class XmlSource
    {
        public string Source { get; set; }
        public XmlSource() { }
        public XmlSource(string source) { Source = source; }
    }

    public static class FontLoader
    {
        public static FontFile Parse(string source)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            string xml = source;
            if (!source.TrimStart().StartsWith("<"))
            {
                // treat as file path
                xml = File.ReadAllText(source);
            }
            return ParseXml(xml);
        }

        public static FontFile Parse(XmlSource source)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            return Parse(source.Source);
        }

        private static int IntAttr(XElement el, string name, int def = 0)
        {
            var a = el.Attribute(name);
            if (a == null) return def;
            return int.TryParse(a.Value, out var v) ? v : def;
        }

        private static string StrAttr(XElement el, string name, string def = "")
        {
            var a = el.Attribute(name);
            return a == null ? def : a.Value;
        }

        private static FontFile ParseXml(string xml)
        {
            var doc = XDocument.Parse(xml);
            var root = doc.Root;
            if (root == null || root.Name.LocalName != "font")
                throw new InvalidDataException("Not a BMFont XML document.");
            var ff = new FontFile();
            var info = root.Element("info");
            if (info != null)
            {
                ff.Info = new FontInfo
                {
                    Face = StrAttr(info, "face"),
                    Size = IntAttr(info, "size"),
                    Bold = IntAttr(info, "bold"),
                    Italic = IntAttr(info, "italic"),
                    CharSet = StrAttr(info, "charset"),
                    Unicode = IntAttr(info, "unicode"),
                    StretchH = IntAttr(info, "stretchH", 100),
                    Smooth = IntAttr(info, "smooth", 1),
                    AA = IntAttr(info, "aa", 1),
                    Padding = StrAttr(info, "padding"),
                    Spacing = StrAttr(info, "spacing"),
                    Outline = IntAttr(info, "outline"),
                };
            }
            var common = root.Element("common");
            if (common != null)
            {
                ff.Common = new FontCommon
                {
                    LineHeight = IntAttr(common, "lineHeight"),
                    Base = IntAttr(common, "base"),
                    ScaleW = IntAttr(common, "scaleW"),
                    ScaleH = IntAttr(common, "scaleH"),
                    Pages = IntAttr(common, "pages", 1),
                    Packed = IntAttr(common, "packed"),
                    AlphaChnl = IntAttr(common, "alphaChnl"),
                    RedChnl = IntAttr(common, "redChnl"),
                    GreenChnl = IntAttr(common, "greenChnl"),
                    BlueChnl = IntAttr(common, "blueChnl"),
                };
            }
            var pages = root.Element("pages");
            if (pages != null)
            {
                foreach (var p in pages.Elements("page"))
                {
                    ff.Pages.Add(new FontPage { ID = IntAttr(p, "id"), File = StrAttr(p, "file") });
                }
            }
            var chars = root.Element("chars");
            if (chars != null)
            {
                foreach (var c in chars.Elements("char"))
                {
                    ff.Chars.Add(new FontChar
                    {
                        ID = IntAttr(c, "id"),
                        X = IntAttr(c, "x"),
                        Y = IntAttr(c, "y"),
                        Width = IntAttr(c, "width"),
                        Height = IntAttr(c, "height"),
                        XOffset = IntAttr(c, "xoffset"),
                        YOffset = IntAttr(c, "yoffset"),
                        XAdvance = IntAttr(c, "xadvance"),
                        Page = IntAttr(c, "page"),
                        Chnl = IntAttr(c, "chnl", 15),
                    });
                }
            }
            var kernings = root.Element("kernings");
            if (kernings != null)
            {
                foreach (var k in kernings.Elements("kerning"))
                {
                    ff.Kernings.Add(new FontKerning
                    {
                        First = IntAttr(k, "first"),
                        Second = IntAttr(k, "second"),
                        Amount = IntAttr(k, "amount"),
                    });
                }
            }
            return ff;
        }
    }
}
