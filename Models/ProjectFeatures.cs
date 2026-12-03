namespace Stockbase.Models
{
    public class ProjectFeatures
    {
        public bool EnableBarcodes { get; set; } = true;
        public bool EnablePallets { get; set; } = false;
        public bool EnableInvoicesAndContracts { get; set; } = false;
        public bool EnableWebShop { get; set; } = false;
    }
}