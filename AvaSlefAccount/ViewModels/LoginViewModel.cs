using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AvaSlefAccount.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaSlefAccount.ViewModels
{
    public partial class LoginViewModel : ViewModelBase
    {
        [ObservableProperty]
        private string _errorMessage;
        [ObservableProperty]
        private string _key;

        [ObservableProperty]
        private string _iV = "0123456789abcdef";

        [RelayCommand]
        private void Login(MainViewModel mainVM)
        {
            var acService = AccountService.Instance;
            var result = acService.Init(Key, IV);
            if(!result)
            {
                ErrorMessage = "Key, IV 错误，请重试!";
            }
            else
            {
                mainVM.NavigateVM("PwdDisplayViewModel");
            }
        }
    }
}
