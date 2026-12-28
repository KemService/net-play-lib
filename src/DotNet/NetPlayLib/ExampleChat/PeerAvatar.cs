using System.ComponentModel;
using System.Globalization;
using System.Windows.Media;

namespace ExampleChat;

/// <summary>
/// The round picture of a player, or the first letter of the name on a color. Everything that shows the
/// player shares one instance, so a name or picture that arrives late also reaches older messages.
/// </summary>
public sealed class PeerAvatar : INotifyPropertyChanged
{
    #region Fields

    // Dark enough for a white letter.
    private static readonly Brush[] Palette =
    [
        Brush(0xB9, 0x1C, 0x1C), Brush(0xB4, 0x53, 0x09), Brush(0x3F, 0x7D, 0x20), Brush(0x0F, 0x76, 0x6E),
        Brush(0x03, 0x69, 0xA1), Brush(0x43, 0x38, 0xCA), Brush(0x7E, 0x22, 0xCE), Brush(0xBE, 0x18, 0x5D)
    ];

    public string Name { get; private set; } = "";
    public string Initial { get; private set; } = "";
    public Brush Color { get; private set; } = Palette[0];

    /// <summary>Drawn over the letter; <c>null</c> leaves the letter visible.</summary>
    public Brush? Picture { get; private set; }

    public event PropertyChangedEventHandler? PropertyChanged;

    #endregion

    #region Constructors

    public PeerAvatar(string name) => Rename(name);

    #endregion

    #region Changes

    public void Rename(string name)
    {
        if (name == Name)
            return;
        Name = name;
        Initial = StringInfo.GetNextTextElement(name).ToUpper(CultureInfo.CurrentCulture);
        // string.GetHashCode changes on every run; the color should not.
        Color = Palette[name.Aggregate(0u, (hash, letter) => hash * 31 + letter) % Palette.Length];
        Notify();
    }

    public void SetPicture(ImageSource? image)
    {
        Picture = image is null ? null : new ImageBrush(image) { Stretch = Stretch.UniformToFill };
        Picture?.Freeze();
        Notify();
    }

    // An empty property name means that all of them changed.
    private void Notify() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(""));

    private static SolidColorBrush Brush(byte red, byte green, byte blue)
    {
        var brush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(red, green, blue));
        brush.Freeze();
        return brush;
    }

    #endregion
}
