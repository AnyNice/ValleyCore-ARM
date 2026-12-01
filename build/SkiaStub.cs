using System;
using System.IO;

[assembly: System.Reflection.AssemblyVersion("2.80.0.0")]

namespace SkiaSharp
{
    public enum SKColorType { Unknown = 0, Alpha8 = 1, Rgb565 = 2, Argb4444 = 3, Rgba8888 = 4, Rgb888x = 5, Bgra8888 = 6, Rgba1010102 = 7, Rgb101010x = 8, Gray8 = 9, RgbaF16 = 10, RgbaF16Clamped = 11, RgbaF32 = 12 }
    public enum SKAlphaType { Unknown = 0, Opaque = 1, Premul = 2, Unpremul = 3 }
    public enum SKEncodedImageFormat { Bmp = 0, Gif = 1, Ico = 2, Jpeg = 3, Png = 4, Wbmp = 5, Webp = 6, Pkm = 7, Ktx = 8, Astc = 9, Dng = 10, Heif = 11, Avif = 12 }

    public class SKNativeObject : IDisposable
    {
        public virtual void Dispose() { }
    }

    public struct SKRect
    {
        public float Left, Top, Right, Bottom;
        public float Width => Right - Left;
        public float Height => Bottom - Top;
        public static SKRect Create(float x, float y, float width, float height) =>
            new SKRect { Left = x, Top = y, Right = x + width, Bottom = y + height };
    }

    public class SKPaint : SKNativeObject { }

    public class SKBitmap : SKNativeObject
    {
        public int Width { get; }
        public int Height { get; }
        public SKBitmap(int width, int height) { Width = width; Height = height; }
        public SKBitmap(int width, int height, SKColorType colorType, SKAlphaType alphaType)
        { Width = width; Height = height; }
        public IntPtr GetPixels() => IntPtr.Zero;
    }

    public class SKCanvas : SKNativeObject
    {
        public void DrawBitmap(SKBitmap bitmap, SKRect dest, SKPaint paint) { }
        public void Clear() { }
    }

    public class SKData : SKNativeObject
    {
        public void SaveTo(Stream target) { }
        public long Size => 0;
    }

    public class SKImage : SKNativeObject
    {
        public SKData Encode(SKEncodedImageFormat format, int quality) => new SKData();
        public SKData Encode() => new SKData();
    }

    public class SKSurface : SKNativeObject
    {
        private readonly SKCanvas _canvas = new SKCanvas();
        public SKCanvas Canvas => _canvas;
        public static SKSurface Create(int width, int height, SKColorType colorType, SKAlphaType alphaType) =>
            new SKSurface();
        public SKImage Snapshot() => new SKImage();
    }
}
