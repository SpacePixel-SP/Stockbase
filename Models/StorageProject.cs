using System.Collections.ObjectModel;

namespace Stockbase.Models
{
    public class StorageProject
    {
        public string Name { get; set; } = string.Empty;
        public string PresetType { get; set; } = "Standard-Lager";
        public int ItemCount { get; set; }
        
        public ProjectFeatures Features { get; set; } = new();
        
        public ObservableCollection<StorageItem> Items { get; set; } = new();

        public void ApplyPresetDefaults()
        {
            Features = PresetType switch
            {
                "Minecraft-Lager" => new ProjectFeatures 
                { 
                    EnableBarcodes = false, 
                    EnablePallets = true, 
                    EnableInvoicesAndContracts = false, 
                    EnableWebShop = true 
                },
                "Wein-Lager" => new ProjectFeatures 
                { 
                    EnableBarcodes = false, 
                    EnablePallets = false, 
                    EnableInvoicesAndContracts = false, 
                    EnableWebShop = true 
                },
                "Veranstaltungstechnik" => new ProjectFeatures 
                { 
                    EnableBarcodes = true, 
                    EnablePallets = true, 
                    EnableInvoicesAndContracts = true, 
                    EnableWebShop = false 
                },
                _ => new ProjectFeatures // Standard-Lager
                { 
                    EnableBarcodes = true, 
                    EnablePallets = false, 
                    EnableInvoicesAndContracts = true, 
                    EnableWebShop = false 
                }
            };
        }
    }
}