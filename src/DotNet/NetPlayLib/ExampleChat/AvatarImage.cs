using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ExampleChat;

/// <summary>Reads avatars, and makes the small copy that players send each other in a room.</summary>
internal static class AvatarImage
{
    #region Fields

    /// <summary>What the Account Service accepts and returns.</summary>
    public const int MaxUploadBytes = 2 * 1024 * 1024;
    private const int MaxStoredSide = 256;

    /// <summary>What players send each other.</summary>
    public const int MaxSharedBytes = 16 * 1024;
    private const int MaxSharedSide = 96;

    #endregion

    #region Reading

    /// <summary>The player's own avatar from the Account Service, or <c>null</c> when it cannot be shown.</summary>
    public static BitmapSource? ReadStored(byte[]? jpeg) =>
        jpeg is null ? null : Read(jpeg, MaxUploadBytes, MaxStoredSide);

    /// <summary>An avatar another player sent, or <c>null</c> when it breaks the limits.</summary>
    public static BitmapSource? ReadShared(byte[] jpeg) => Read(jpeg, MaxSharedBytes, MaxSharedSide);

    // The size is checked from the header, before any pixel is decoded.
    private static BitmapSource? Read(byte[] jpeg, int maxBytes, int maxSide)
    {
        if (jpeg.Length > maxBytes || !jpeg.AsSpan().StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]))
            return null;
        try
        {
            using var stream = new MemoryStream(jpeg);
            var frame = new JpegBitmapDecoder(stream,
                BitmapCreateOptions.DelayCreation | BitmapCreateOptions.IgnoreColorProfile,
                BitmapCacheOption.None).Frames[0];
            if (frame.PixelWidth > maxSide || frame.PixelHeight > maxSide)
                return null;
            var image = new CachedBitmap(frame, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
            image.Freeze();
            return image;
        }
        catch (Exception)
        {
            // The codec reports damaged files with many exception types.
            return null;
        }
    }

    #endregion

    #region Sharing

    /// <summary>A copy small enough for one relay frame, or <c>null</c> when there is none.</summary>
    public static byte[]? Shrink(byte[]? jpeg)
    {
        if (ReadStored(jpeg) is not { } image)
            return null;

        var scale = Math.Min(1.0, (double)MaxSharedSide / Math.Max(image.PixelWidth, image.PixelHeight));
        var small = new TransformedBitmap(image, new ScaleTransform(scale, scale));
        var encoder = new JpegBitmapEncoder { QualityLevel = 85 };
        encoder.Frames.Add(BitmapFrame.Create(small));
        using var stream = new MemoryStream();
        encoder.Save(stream);
        return stream.Length <= MaxSharedBytes ? stream.ToArray() : null;
    }

    #endregion
}
