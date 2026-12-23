using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;

namespace NavigationSimple.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public MainViewModel(IServiceProvider services)
    {
        MenuItems = new List<NavigationItem>
        {
            new NavigationItem("Home", () => services.GetRequiredService<HomeViewModel>()),
            new NavigationItem("Settings", () => services.GetRequiredService<SettingsViewModel>())
        };

        SelectedMenuItem = MenuItems[0];
    }

    [ObservableProperty]
    public partial ViewModelBase? CurrentPage { get; set; }

    [ObservableProperty]
    public partial NavigationItem? SelectedMenuItem { get; set; }

    partial void OnSelectedMenuItemChanged(NavigationItem? value)
    {
        if (value is not null)
        {
            CurrentPage = value.CreateViewModel();
        }
    }

    public IReadOnlyList<NavigationItem> MenuItems { get; }
}
