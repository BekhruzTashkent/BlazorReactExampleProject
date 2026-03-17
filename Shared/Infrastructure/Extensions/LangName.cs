public static class LanguageExtensions
{
    public static string GetLanguageName(string culture)
        => culture switch
        {
            "en" or "en-US" => "English",
            "en-GB" => "English (UK)",
            "ru" or "ru-RU" => "Русский",
            "uz" or "uz-UZ" => "O‘zbekcha",
            "fr" or "fr-FR" => "Français",
            "es" or "es-ES" => "Español",
            "de" or "de-DE" => "Deutsch",
            "it" or "it-IT" => "Italiano",
            "pt" or "pt-PT" => "Português",
            "pt-BR" => "Português (Brasil)",
            "tr" or "tr-TR" => "Türkçe",
            "zh" or "zh-CN" => "中文 (简体)",
            "zh-TW" => "中文 (繁體)",
            "ja" or "ja-JP" => "日本語",
            "ko" or "ko-KR" => "한국어",
            "uk" or "uk-UA" => "Українська",
            "pl" or "pl-PL" => "Polski",
            "ro" or "ro-RO" => "Română",
            "cs" or "cs-CZ" => "Čeština",
            "ar" or "ar-SA" => "العربية",
            "fa" or "fa-IR" => "فارسی",
            "hi" or "hi-IN" => "हिन्दी",
            "bn" or "bn-BD" => "বাংলা",
            "vi" or "vi-VN" => "Tiếng Việt",
            "th" or "th-TH" => "ไทย",
            "id" or "id-ID" => "Bahasa Indonesia",
            _ => culture
        };
}