using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Stockbase.Services
{
    public partial class LocalizationService : ObservableObject
    {
        public static LocalizationService Instance { get; } = new();

        [ObservableProperty]
        private string _currentLanguage = "DE";

        private readonly Dictionary<string, Dictionary<string, string>> _translations = new()
        {
            ["DE"] = new()
            {
                ["NavDashboard"] = "Dashboard",
                ["NavSettings"] = "Einstellungen",
                ["TooltipMinimize"] = "Minimieren",
                ["TooltipMaximize"] = "Vollbild / Maximieren",
                ["TooltipClose"] = "Schließen",
                ["OverviewTitle"] = "Lager-Übersicht",
                ["OverviewSubtitle"] = "Wähle ein Projekt aus oder erstelle ein neues modulares Lager.",
                ["WarehouseNamePlaceholder"] = "Name des neuen Lagers (z.B. Weinkeller, Event-Tech)...",
                ["CreateButton"] = "Erstellen",
                ["ItemsInStock"] = "Artikel im Bestand",
                ["OpenButton"] = "Öffnen",
                ["DeleteTooltip"] = "Löschen",
                ["BackToOverview"] = "Zurück zur Übersicht",
                ["ActiveModules"] = "Aktive Module",
                ["ModuleBarcodes"] = "Barcodes & Etiketten",
                ["ModulePallets"] = "Paletten-Verwaltung",
                ["ModuleInvoices"] = "E-Rechnungen & Verträge",
                ["ModuleWebShop"] = "Lokaler Web-Shop",
                ["InventoryTitle"] = "Artikelbestand",
                ["EmptyInventoryHint"] = "Noch keine Artikel in diesem Lager vorhanden.",
                ["LoadingTitle"] = "Stockbase wird gestartet...",
                ["LoadingSubtitle"] = "Lade lokale Datenbank und Module",
                ["NavWarehouses"] = "Lager & Projekte",
                ["NavActivity"] = "Aktivitäten & Log",
                ["SearchPlaceholder"] = "Artikel suchen...",
                ["SettingsTitle"] = "Einstellungen",
                ["SettingsSubtitle"] = "Passe Stockbase an deine Bedürfnisse an.",
                ["SettingsLanguageDesc"] = "Wähle die Anzeigesprache der Benutzeroberfläche.",
                ["SettingsStoragePath"] = "Speicherort der Datenbank (JSON)",
                ["ActivityTitle"] = "Aktivitäten & Verlauf",
                ["ActivitySubtitle"] = "Hier siehst du bald alle Ein- und Auslagerungen."
            },
            ["EN"] = new()
            {
                ["NavDashboard"] = "Dashboard",
                ["NavSettings"] = "Settings",
                ["TooltipMinimize"] = "Minimize",
                ["TooltipMaximize"] = "Maximize / Restore",
                ["TooltipClose"] = "Close",
                ["OverviewTitle"] = "Warehouse Overview",
                ["OverviewSubtitle"] = "Select a project or create a new modular warehouse.",
                ["WarehouseNamePlaceholder"] = "New warehouse name (e.g. Wine Cellar, Event-Tech)...",
                ["CreateButton"] = "Create",
                ["ItemsInStock"] = "items in stock",
                ["OpenButton"] = "Open",
                ["DeleteTooltip"] = "Delete",
                ["BackToOverview"] = "Back to Overview",
                ["ActiveModules"] = "Active Modules",
                ["ModuleBarcodes"] = "Barcodes & Labels",
                ["ModulePallets"] = "Pallet Management",
                ["ModuleInvoices"] = "E-Invoices & Contracts",
                ["ModuleWebShop"] = "Local Web-Shop",
                ["InventoryTitle"] = "Inventory",
                ["EmptyInventoryHint"] = "No items in this warehouse yet.",
                ["LoadingTitle"] = "Starting Stockbase...",
                ["LoadingSubtitle"] = "Loading local database and modules",
                ["NavWarehouses"] = "Warehouses",
                ["NavActivity"] = "Activity & Logs",
                ["SearchPlaceholder"] = "Search items...",
                ["SettingsTitle"] = "Settings",
                ["SettingsSubtitle"] = "Customize Stockbase to fit your workflow.",
                ["SettingsLanguageDesc"] = "Choose the display language for the user interface.",
                ["SettingsStoragePath"] = "Database Storage Location (JSON)",
                ["ActivityTitle"] = "Activity & History",
                ["ActivitySubtitle"] = "All stock movements and changes will appear here soon."
            }
        };

        public string this[string key]
        {
            get
            {
                if (_translations.TryGetValue(CurrentLanguage, out var dict) && dict.TryGetValue(key, out var val))
                    return val;
                return $"[{key}]";
            }
        }

        public void SetLanguage(string langCode)
        {
            if (CurrentLanguage == langCode || !_translations.ContainsKey(langCode))
                return;

            CurrentLanguage = langCode;
            OnPropertyChanged("Item[]");
        }
    }
}