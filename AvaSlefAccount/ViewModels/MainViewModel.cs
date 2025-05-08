using System;
using AvaSlefAccount.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaSlefAccount.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private ViewModelBase? _contentView;

    [ObservableProperty]
    private string? _hello = "确定";

    public MainViewModel()
    {
        ContentView = new LoginViewModel();
    }
    [RelayCommand]
    private void NavigateTo(string? viewModelName)
    {
        NavigateVM(viewModelName);
    }

    public void NavigateVM(string? viewModelName)
    {
        ContentView = (ViewModelBase)Activator.CreateInstance(Type.GetType($"AvaSlefAccount.ViewModels.{viewModelName}"));
    }
}
