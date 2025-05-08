using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AvaSlefAccount.Models;
using AvaSlefAccount.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaSlefAccount.ViewModels
{
    public partial class PwdDisplayViewModel : ViewModelBase
    {
        

        private AccountService _service;
        public PwdDisplayViewModel()
        {
            _service = AccountService.Instance;
            Refresh();
        }
        [ObservableProperty]
        private string _searchStr;

        [ObservableProperty]
        private ObservableCollection<Account> _accountList;

        [RelayCommand]
        private void Search()
        {
            SearchAc();
        }
        [RelayCommand]
        private void AddNew(MainViewModel mainVM)
        {
            mainVM.NavigateVM("AddNewAccountViewModel");
        }

        public void SearchAc()
        {
            if (string.IsNullOrWhiteSpace(SearchStr))
            {
                Refresh();
            }
            else
            {
                var accounts = _service.SearchAccounts(SearchStr);
                ResetAccountList(accounts);
            }
        }

        public void Refresh()
        {
            var accounts = _service.GetAllAccounts();
            ResetAccountList(accounts);
        }

        private void ResetAccountList(IEnumerable<Account> list)
        {
            AccountList = new ObservableCollection<Account>();
            foreach (var account in list)
            {
                AccountList.Add(account);
            }
        }
    }
}
