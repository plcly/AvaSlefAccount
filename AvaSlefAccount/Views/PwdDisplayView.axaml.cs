using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using AvaSlefAccount.Models;
using AvaSlefAccount.Services;
using AvaSlefAccount.ViewModels;
using Ursa.Controls;

namespace AvaSlefAccount.Views;

public partial class PwdDisplayView : UserControl
{
    private PwdDisplayViewModel _viewModel;

    public PwdDisplayView()
    {
        InitializeComponent();
        txtSearch.AttachedToVisualTree += (s, e) => txtSearch.Focus();
    }

    public override void Render(DrawingContext context)
    {
        if (_viewModel == null)
        {
            _viewModel = (PwdDisplayViewModel)DataContext;
        }

        base.Render(context);
    }

    private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selectedItem = acDataGrid.SelectedItem as Account;
        _viewModel?.SelectionChanged(selectedItem);
    }

    private void Button_AddNew(object sender, RoutedEventArgs args)
    {
        _viewModel?.OpenEditPanel(null);
    }

    private void Button_Edit(object sender, RoutedEventArgs args)
    {
        var selectedAc = acDataGrid.SelectedItem as Account;
        if (selectedAc != null)
        {
            _viewModel?.OpenEditPanel(selectedAc);
        }
    }

    private async void Button_Delete(object sender, RoutedEventArgs args)
    {
        var selectedAc = acDataGrid.SelectedItem as Account;
        if (selectedAc != null)
        {
            var result = await MessageBox.ShowOverlayAsync("确定要删除吗?", "警告！", hostId: "msgbox", icon: MessageBoxIcon.Warning, button: MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                await AccountService.Instance.DeleteAccountAsync(selectedAc.Id);
                _viewModel?.SearchAc();
                _viewModel?.CloseEditPanel();
            }
        }
    }

    private async void Button_DeleteInForm(object sender, RoutedEventArgs args)
    {
        if (_viewModel?.CurrentAccount?.Id > 0)
        {
            var result = await MessageBox.ShowOverlayAsync("确定要删除吗?", "警告！", hostId: "msgbox", icon: MessageBoxIcon.Warning, button: MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                await AccountService.Instance.DeleteAccountAsync(_viewModel.CurrentAccount.Id);
                _viewModel.SearchAc();
                _viewModel.CloseEditPanel();
            }
        }
    }

    private void Button_Cancel(object sender, RoutedEventArgs args)
    {
        _viewModel?.CloseEditPanel();
    }

    private void TextBox_KeyUp(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            _viewModel?.SearchAc();
        }
    }

    private async void DataGrid_CellEditEnded(object? sender, Avalonia.Controls.DataGridCellEditEndedEventArgs e)
    {
        if (e.EditAction == DataGridEditAction.Commit)
        {
            if (e.Row.DataContext is Account ac)
            {
                var resultCount = await AccountService.Instance.AddOrUpdateAccountAsync(ac);
                if (resultCount)
                {
                    _viewModel?.SearchAc();
                }
            }
        }
    }
}