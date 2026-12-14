using Helix.Maui;

namespace Poches.Localization;

/// <summary>
/// Texts of the Helix controls (Cancel, OK, date pickers…) in the app's language. Helix ships English and French;
/// Dutch covers the texts Poches can show, the rest stays in English.
/// </summary>
public static class HelixLanguage
{
    private static readonly HelixTexts Dutch = HelixTexts.English with
    {
        Cancel = "Annuleren", Ok = "OK", Confirm = "Bevestigen", Save = "Opslaan", Close = "Sluiten", Clear = "Wissen",
        Reset = "Herstellen", Done = "Klaar", Search = "Zoeken", Choose = "Kiezen…", None = "Geen", NoMatch = "Geen resultaten",
        Nothing = "Niets hier", Today = "Vandaag", PickDate = "Kies een datum", PickTime = "Kies een tijd",
        PickPeriod = "Kies een periode", PickDateTime = "Kies een datum en tijd", SelectAll = "Alles selecteren",
        Copy = "Kopiëren", Copied = "Gekopieerd.", More = "Meer", Expand = "Uitklappen", Collapse = "Inklappen",
        Apply = "Toepassen", NoData = "Geen gegevens", Edit = "Bewerken", Delete = "Verwijderen", DeleteAction = "Verwijderen",
        Back = "Terug", Menu = "Menu", CloseSearch = "Zoeken sluiten", Loading = "Laden", Error = "Fout",
        Hide = "Verbergen", Hidden = "VERBORGEN", MoveUp = "Omhoog", MoveDown = "Omlaag", MoveTo = "Verplaatsen naar",
        PreviousMonth = "Vorige maand", NextMonth = "Volgende maand", PreviousPeriod = "Vorige", NextPeriod = "Volgende",
        ChooseMonth = "Kies een maand", ChooseYear = "Kies een jaar", OpenCalendar = "Kalender openen",
        DateDay = "Dag", DateMonth = "Maand", DateYear = "Jaar", DateInputDay = "dd", DateInputMonth = "mm", DateInputYear = "jjjj",
        WeekShort = "Wk", WeekNumber = "Week {0}", Now = "Nu", Hour = "UUR", Hours = "Uren", Minutes = "MINUTEN", Seconds = "Seconden",
        InvalidDate = "Deze datum bestaat niet of valt buiten de grenzen", InvalidValue = "Deze waarde is niet geldig",
        FormErrors = "Verbeter deze velden:", FormHasErrors = "Het formulier bevat fouten.",
        JustNow = "Zojuist", Yesterday = "Gisteren", TodayCaps = "VANDAAG", YesterdayCaps = "GISTEREN",
        Target = "Doel", ToGo = "te gaan", Reached = "bereikt", Under = "onder", Over = "boven",
        Increase = "Verhogen", Decrease = "Verlagen", Add = "Toevoegen…", Total = "Totaal", Min = "Min", Average = "Gemiddeld", Max = "Max",
        Last7Days = "Laatste 7 dagen", Last30Days = "Laatste 30 dagen", ThisMonth = "Deze maand",
        Category = "Categorie", Value = "Waarde", WizardPrevious = "Vorige", WizardNext = "Volgende", WizardFinish = "Voltooien",
        WizardStepOf = "Stap {0} van {1}",
    };

    /// <summary>Uses the texts of the current language, and switches them when the user picks another one.</summary>
    public static void Follow(Localizer localizer)
    {
        Apply(localizer.Language);
        localizer.PropertyChanged += (_, _) => Apply(localizer.Language);
    }

    private static void Apply(AppLanguage language) => HelixTexts.Current = language.Code switch
    {
        "fr" => HelixTexts.French,
        "nl" => Dutch,
        _ => HelixTexts.English,
    };
}
