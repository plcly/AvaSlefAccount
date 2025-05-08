using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AvaSlefAccount.Models;
using AvaSlefAccount.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaSlefAccount.ViewModels
{
    public partial class AddNewAccountViewModel : ViewModelBase
    {
        [ObservableProperty]
        private string _accountCategory;
        [ObservableProperty]
        private string _accountName;
        [ObservableProperty]
        private string _accountKey;
        [ObservableProperty]
        private string _accountValue;

        [RelayCommand]
        private void Return(MainViewModel mainVM)
        {
            mainVM.NavigateVM("PwdDisplayViewModel");
        }
        [RelayCommand]
        private async Task Submit(MainViewModel mainVM)
        {
            var ac = new Account();
            ac.AccountCategory = AccountCategory;
            ac.AccountName = AccountName;
            ac.AccountKey = AccountKey;
            ac.AccountValue = AccountValue;

            var result = await AccountService.Instance.AddOrUpdateAccountAsync(ac);
            if (result)
            {
                mainVM.NavigateVM("PwdDisplayViewModel");
            }
        }
        
    }
}
