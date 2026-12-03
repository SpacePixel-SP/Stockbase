using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Stockbase.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Stockbase.Models;
using Stockbase.Services;

namespace Stockbase.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        public ObservableCollection<StorageProject> Projects { get; } = new();

        public ObservableCollection<string> AvailablePresets { get; } = new()
        {
            "Standard-Lager",
            "Minecraft-Lager",
            "Wein-Lager",
            "Veranstaltungstechnik"
        };

        // --- Loading Screen Status ---
        [ObservableProperty]
        private bool _isLoading = true;

        // --- Navigation ---
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsOverviewVisible))]
        [NotifyPropertyChangedFor(nameof(IsDetailVisible))]
        [NotifyPropertyChangedFor(nameof(IsActivityVisible))]
        [NotifyPropertyChangedFor(nameof(IsSettingsVisible))]
        private string _currentPage = "Dashboard";

        public bool IsOverviewVisible => CurrentPage == "Dashboard";
        public bool IsDetailVisible => CurrentPage == "Detail" && ActiveProject != null;
        public bool IsActivityVisible => CurrentPage == "Activity";
        public bool IsSettingsVisible => CurrentPage == "Settings";

        // --- Projekt- & Detailverwaltung ---
        [ObservableProperty]
        private string _newProjectName = string.Empty;

        [ObservableProperty]
        private string _selectedPreset = "Standard-Lager";

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsDetailVisible))]
        [NotifyPropertyChangedFor(nameof(FilteredItems))]
        private StorageProject? _activeProject;

        // --- Artikelsuche & Eingabe ---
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
                if (ActiveProject == null) return Enumerable.Empty<StorageItem>();
                if (string.IsNullOrWhiteSpace(SearchQuery)) return ActiveProject.Items;

                return ActiveProject.Items.Where(i =>
                    i.Name.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) ||
                    i.LocationCode.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase));
            }
        }

        public LocalizationService Loc => LocalizationService.Instance;

        public MainViewModel()
        {
            _ = InitializeAppAsync();
        }

        private async Task InitializeAppAsync()
        {
            IsLoading = true;
            // Kurze visuelle Ladezeit für den Loading-Screen & asynchrones Laden
            await Task.Delay(900);
            var loadedProjects = await Task.Run(() => StorageService.LoadProjects());

            Projects.Clear();
            foreach (var project in loadedProjects)
            {
                Projects.Add(project);
            }

            IsLoading = false;
        }

        [RelayCommand]
        private void Navigate(string page)
        {
            if (page != "Detail")
            {
                ActiveProject = null;
            }
            CurrentPage = page;
        }

        [RelayCommand]
        private void CreateProject()
        {
            if (string.IsNullOrWhiteSpace(NewProjectName)) return;

            var newProject = new StorageProject
            {
                Name = NewProjectName.Trim(),
                PresetType = SelectedPreset
            };

            newProject.ApplyPresetDefaults();
            Projects.Add(newProject);
            NewProjectName = string.Empty;
            SaveCurrentProjects();
        }

        [RelayCommand]
        private void DeleteProject(StorageProject? project)
        {
            if (project != null && Projects.Contains(project))
            {
                if (ActiveProject == project)
                {
                    ActiveProject = null;
                    CurrentPage = "Dashboard";
                }
                Projects.Remove(project);
                SaveCurrentProjects();
            }
        }
        

        [RelayCommand]
        private void AddItemToActiveProject()
        {
            if (ActiveProject == null || string.IsNullOrWhiteSpace(NewItemName)) return;

            var newItem = new StorageItem
            {
                Name = NewItemName.Trim(),
                Quantity = NewItemQuantity,
                LocationCode = string.IsNullOrWhiteSpace(NewItemLocation) ? "Standard" : NewItemLocation.Trim()
            };

            ActiveProject.Items.Add(newItem);
            NewItemName = string.Empty;
            NewItemQuantity = 1;
            NewItemLocation = string.Empty;

            OnPropertyChanged(nameof(FilteredItems));
            SaveCurrentProjects();
        }

        [RelayCommand]
        private void IncreaseQuantity(StorageItem? item)
        {
            if (item == null) return;
            item.Quantity++;
            OnPropertyChanged(nameof(FilteredItems));
            SaveCurrentProjects();
        }

        [RelayCommand]
        private void DecreaseQuantity(StorageItem? item)
        {
            if (item == null || item.Quantity <= 0) return;
            item.Quantity--;
            OnPropertyChanged(nameof(FilteredItems));
            SaveCurrentProjects();
        }

        [RelayCommand]
        private void DeleteItemFromActiveProject(StorageItem? item)
        {
            if (ActiveProject != null && item != null)
            {
                ActiveProject.Items.Remove(item);
                OnPropertyChanged(nameof(FilteredItems));
                SaveCurrentProjects();
            }
        }

        [RelayCommand]
        private void SwitchLanguage(string langCode)
        {
            Loc.SetLanguage(langCode);
        }

        private void SaveCurrentProjects()
        {
            StorageService.SaveProjects(Projects);
        }
        
        /*
        [RelayCommand]
        private void OpenProject(StorageProject? project)
        {
            if (project == null) return;

            var detailWindow = new WarehouseDetailWindow();
            detailWindow.DataContext = new WarehouseDetailViewModel(project);
            detailWindow.ShowDialog(); // Öffnet es als separates, modales Fenster!
        }
        */
        
        [ObservableProperty]
        private bool _isOpeningWarehouse;

        [ObservableProperty]
        private string _openingWarehouseMessage = string.Empty;

        [RelayCommand]
        private async Task OpenProject(StorageProject? project)
        {
            if (project == null) return;

            // 1. Text setzen & Loading-Overlay aktivieren
            OpeningWarehouseMessage = $"Öffne Lager '{project.Name}'...";
            IsOpeningWarehouse = true;

            // 2. Kurze Gedenksekunde / Animation (500 ms)
            await Task.Delay(500);

            // 3. Overlay wieder ausblenden
            IsOpeningWarehouse = false;

            // 4. Fenster öffnen
            var detailWindow = new WarehouseDetailWindow
            {
                DataContext = new WarehouseDetailViewModel(project, SaveCurrentProjects)
            };
            detailWindow.ShowDialog();
        }
    }
}