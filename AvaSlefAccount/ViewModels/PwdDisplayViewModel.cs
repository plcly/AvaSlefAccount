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
            CurrentAccount = new Account();
            Refresh();
        }

        [ObservableProperty]
        private string _searchStr;

        [ObservableProperty]
        private ObservableCollection<Account> _accountList;

        [ObservableProperty]
        private Account _currentAccount;

        [ObservableProperty]
        private bool _isEditPanelVisible;

        [ObservableProperty]
        private bool _isItemSelected;

        [RelayCommand]
        private void Search()
        {
            SearchAc();
        }

        [RelayCommand]
        private async Task Save()
        {
            if (CurrentAccount == null)
                return;

            var result = await AccountService.Instance.AddOrUpdateAccountAsync(CurrentAccount);
            if (result)
            {
                SearchAc();
                IsEditPanelVisible = false;
                CurrentAccount = new Account();
            }
        }

        public void OpenEditPanel(Account account)
        {
            if (account == null)
            {
                CurrentAccount = new Account();
            }
            else
            {
                // Create a copy to avoid modifying the original
                CurrentAccount = new Account
                {
                    Id = account.Id,
                    AccountCategory = account.AccountCategory,
                    AccountName = account.AccountName,
                    AccountKey = account.AccountKey,
                    AccountValue = account.AccountValue
                };
            }
            IsEditPanelVisible = true;
        }

        public void CloseEditPanel()
        {
            IsEditPanelVisible = false;
            CurrentAccount = new Account();
        }

        public void SelectionChanged(Account account)
        {
            IsItemSelected = account != null;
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
