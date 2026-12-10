using System;
using System.Globalization;
using Microsoft.Win32;

namespace LogiBattery
{
    internal enum Language { Auto, English, Russian }

    // Interface language: Russian when Windows uses Russian, English otherwise.
    // The tray menu can override it; the choice is stored in HKCU\Software\LogiBattery.
    internal static class Lang
    {
        private const string SettingsKey = @"Software\LogiBattery";
        private const string SettingName = "Language";
        private static Language choice = Load();

        public static Language Choice { get { return choice; } }

        public static bool Russian
        {
            get
            {
                return choice == Language.Russian || (choice == Language.Auto &&
                    CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ru");
            }
        }

        public static string T(string russian, string english)
        {
            return Russian ? russian : english;
        }

        // Changes the language for this run only (used by --preview).
        public static void Use(Language language)
        {
            choice = language;
        }

        public static void Set(Language language)
        {
            choice = language;
            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(SettingsKey))
                {
                    if (language == Language.Auto)
                        key.DeleteValue(SettingName, false);
                    else
                        key.SetValue(SettingName, language == Language.Russian ? "ru" : "en");
                }
            }
            catch (Exception error)
            {
                if (!(error is System.Security.SecurityException ||
                    error is UnauthorizedAccessException || error is System.IO.IOException))
                    throw;
            }
        }

        private static Language Load()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(SettingsKey))
                {
                    string value = key == null ? null : key.GetValue(SettingName) as string;
                    return value == "ru" ? Language.Russian : value == "en" ? Language.English : Language.Auto;
                }
            }
            catch (Exception error)
            {
                if (!(error is System.Security.SecurityException ||
                    error is UnauthorizedAccessException || error is System.IO.IOException))
                    throw;
                return Language.Auto;
            }
        }
    }
}
