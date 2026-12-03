using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Stockbase.Models;

namespace Stockbase.ViewModels
{
    public partial class WarehouseDetailViewModel : ObservableObject
    {
        private readonly Action? _onSave;

        [ObservableProperty]
        private StorageProject _currentProject;

        [ObservableProperty]
        private bool _isLoading = true;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsInventoryTabVisible))]
        [NotifyPropertyChangedFor(nameof(IsModulesTabVisible))]
        [NotifyPropertyChangedFor(nameof(IsSettingsTabVisible))]
        private string _currentTab = "Inventory";

        public bool IsInventoryTabVisible => CurrentTab == "Inventory";
        public bool IsModulesTabVisible => CurrentTab == "Modules";
        public bool IsSettingsTabVisible => CurrentTab == "Settings";
        
        // Dynamische Sichtbarkeit der Tabs basierend auf den Modulen des aktiven Lagers
        public bool ShowBarcodesTab => CurrentProject?.Features.EnableBarcodes ?? false;
        public bool ShowPalletsTab => CurrentProject?.Features.EnablePallets ?? false;
        public bool ShowInvoicesTab => CurrentProject?.Features.EnableInvoicesAndContracts ?? false;
        public bool ShowWebShopTab => CurrentProject?.Features.EnableWebShop ?? false;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(FilteredItems))]
        private string _searchQuery = string.Empty;

        [ObservableProperty]
        private string _newItemName = string.Empty;

        [ObservableProperty]
        private int _newItemQuantity = 1;

        [ObservableProperty]
        private string _newItemLocation = string.Empty;

        public IEnumerable<StorageItem> FilteredItems
        {
            get
            {
                if (CurrentProject?.Items == null) return Enumerable.Empty<StorageItem>();
                if (string.IsNullOrWhiteSpace(SearchQuery)) return CurrentProject.Items;

                return CurrentProject.Items.Where(i =>
                    i.Name.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) ||
                    i.LocationCode.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase));
            }
        }

        public WarehouseDetailViewModel(StorageProject project, Action? onSave = null)
        {
            CurrentProject = project;
            _onSave = onSave;
            _ = InitializeWarehouseAsync();
        }

        private async Task InitializeWarehouseAsync()
        {
            IsLoading = true;
            await Task.Delay(600);
            IsLoading = false;
        }

        [RelayCommand]
        private void SwitchTab(string tab)
        {
            CurrentTab = tab;
        }

        [RelayCommand]
        private void AddItem()
        {
            if (CurrentProject == null || string.IsNullOrWhiteSpace(NewItemName)) return;

            var newItem = new StorageItem
            {
                Name = NewItemName.Trim(),
                Quantity = NewItemQuantity,
                LocationCode = string.IsNullOrWhiteSpace(NewItemLocation) ? "Standard" : NewItemLocation.Trim()
            };

            CurrentProject.Items.Add(newItem);
            NewItemName = string.Empty;
            NewItemQuantity = 1;
            NewItemLocation = string.Empty;

            OnPropertyChanged(nameof(FilteredItems));
            _onSave?.Invoke();
        }

        [RelayCommand]
        private void IncreaseQuantity(StorageItem? item)
        {
            if (item == null) return;
            item.Quantity++;
            OnPropertyChanged(nameof(FilteredItems));
            _onSave?.Invoke();
        }

        [RelayCommand]
        private void DecreaseQuantity(StorageItem? item)
        {
            if (item == null || item.Quantity <= 0) return;
            item.Quantity--;
            OnPropertyChanged(nameof(FilteredItems));
            _onSave?.Invoke();
        }

        [RelayCommand]
        private void DeleteItem(StorageItem? item)
        {
            if (CurrentProject != null && item != null)
            {
                CurrentProject.Items.Remove(item);
                OnPropertyChanged(nameof(FilteredItems));
                _onSave?.Invoke();
            }
        }
    }
}