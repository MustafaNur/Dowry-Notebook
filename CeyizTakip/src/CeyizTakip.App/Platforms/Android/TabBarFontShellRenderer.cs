using Android.Graphics;
using Android.Views;
using Android.Widget;
using Google.Android.Material.BottomNavigation;
using Microsoft.Maui.Controls.Handlers.Compatibility;
using Microsoft.Maui.Controls.Platform.Compatibility;

namespace CeyizTakip.App;

/// <summary>
/// Alt menü yazılarını uygulamanın gövde yazı tipine (Lato, "Sans") çevirir.
/// MAUI Shell sekme yazı tipini XAML'den ayarlatmadığı için Android tarafında yapılır.
/// </summary>
public sealed class TabBarFontShellRenderer : ShellRenderer
{
    protected override IShellBottomNavViewAppearanceTracker CreateBottomNavViewAppearanceTracker(ShellItem shellItem)
        => new FontTracker(this, shellItem);

    private sealed class FontTracker(IShellContext shellContext, ShellItem shellItem)
        : ShellBottomNavViewAppearanceTracker(shellContext, shellItem)
    {
        private readonly IShellContext _context = shellContext;

        public override void SetAppearance(BottomNavigationView bottomView, IShellAppearanceElement appearance)
        {
            base.SetAppearance(bottomView, appearance);
            ApplyFont(bottomView);
        }

        public override void ResetAppearance(BottomNavigationView bottomView)
        {
            base.ResetAppearance(bottomView);
            ApplyFont(bottomView);
        }

        private void ApplyFont(BottomNavigationView bottomView)
        {
            var services = _context.Shell.Handler?.MauiContext?.Services;
            if (services?.GetService<IFontManager>() is not { } fonts)
                return;

            var typeface = fonts.GetTypeface(Microsoft.Maui.Font.OfSize("Sans", 12));
            if (typeface is not null)
                SetTypeface(bottomView, typeface);
        }

        private static void SetTypeface(Android.Views.View view, Typeface typeface)
        {
            if (view is TextView text)
                text.Typeface = typeface;
            else if (view is ViewGroup group)
                for (int i = 0; i < group.ChildCount; i++)
                    if (group.GetChildAt(i) is { } child)
                        SetTypeface(child, typeface);
        }
    }
}
