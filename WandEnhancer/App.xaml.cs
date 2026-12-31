using System;
using System.Globalization;
using System.Windows;

namespace WandEnhancer
{
    public partial class App
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            var language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            var supported = new[] { "bn", "de", "es", "fr", "it", "ja", "pl", "pt", "ru", "tr", "uk", "zh" };
            if (Array.IndexOf(supported, language) < 0) language = "en";
            Resources.MergedDictionaries.Add(new ResourceDictionary
            {
                Source = new Uri($"Impulse/{language}.xaml", UriKind.Relative)
            });
            base.OnStartup(e);
        }
    }
}
