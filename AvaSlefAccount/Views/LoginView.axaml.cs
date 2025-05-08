using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml;

namespace AvaSlefAccount.Views;

public partial class LoginView : UserControl
{
    public LoginView()
    {
        InitializeComponent();
        txtBoxKey.AttachedToVisualTree += (s, e) => txtBoxKey.Focus();
    }
    private void TextBox_KeyUp(object sender, KeyEventArgs e)
    {
        if (e.Key==Key.Enter)
        {
            btnLogin.Command.Execute(btnLogin.Tag);
        }
    }
}