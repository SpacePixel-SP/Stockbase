using System;
using Wpf.Ui.Controls;

namespace Stockbase.Models
{
    public class StorageProject
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public string PresetType { get; set; } = "Standard-Lager"; // Später: Wein, Veranstaltungstechnik, etc.
        public int ItemCount { get; set; } = 0;
        public DateTime LastModified { get; set; } = DateTime.Now;

        // Gibt automatisch ein passendes Icon je nach Preset zurück
        public SymbolRegular Icon => PresetType switch
        {
            "Wein-Lager" => SymbolRegular.DrinkWine24,
            "Veranstaltungstechnik" => SymbolRegular.Speaker224,
            _ => SymbolRegular.Box24
        };
    }
}