using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Stockbase.Models
{
    public partial class StorageItem : ObservableObject
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        
        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private int _quantity;

        [ObservableProperty]
        private string _locationCode = string.Empty;

        public Dictionary<string, string> ExtraAttributes { get; set; } = new();
    }
}