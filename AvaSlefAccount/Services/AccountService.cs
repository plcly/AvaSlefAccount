using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using AvaSlefAccount.Models;
using Microsoft.EntityFrameworkCore;

namespace AvaSlefAccount.Services
{
    public class AccountService
    {
        #region SingleInstance
        private static readonly Lazy<AccountService> _lazyInstance =
        new Lazy<AccountService>(() => new AccountService());
        private AccountService() { }

        public static AccountService Instance => _lazyInstance.Value;
        #endregion

        private AccountDbContext _context;
        private static readonly CipherMode cipherMode = CipherMode.CBC;
        private static readonly PaddingMode paddingMode = PaddingMode.PKCS7;
        private string _key;
        private string _iv;
        private bool _initialized;
        public bool Init(string key, string iv)
        {
            if (!_initialized)
            {
                _context = new AccountDbContext();
                _context.Database.EnsureCreated(); // 自动创建数据库
                if (iv.Length != 16)
                {
                    throw new ArgumentException("Only 16-bit iv are accepted");
                }
                _key = key;
                _iv = iv;
                if (CheckKeyIV())
                {
                    _initialized = true;
                }                
            }
            return _initialized;
        }

        private bool CheckKeyIV()
        {
            var ac = _context.Accounts.FirstOrDefault();
            if (ac == null)
            {
                return false;
            }
            try
            {
                var name = EncryptUtils.DecryptStringAES(ac.AccountName, _key, cipherMode, _iv, paddingMode);
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        private Account DecryptAccount(Account account)
        {
            var decrypted = new Account();
            decrypted.Id = account.Id;
            decrypted.AccountCategory = account.AccountCategory;
            decrypted.AccountName = EncryptUtils.DecryptStringAES(account.AccountName, _key, cipherMode, _iv, paddingMode);
            decrypted.AccountKey = EncryptUtils.DecryptStringAES(account.AccountKey, _key, cipherMode, _iv, paddingMode);
            decrypted.AccountValue = EncryptUtils.DecryptStringAES(account.AccountValue, _key, cipherMode, _iv, paddingMode);
            return decrypted;
        }

        private Account EncryptAccount(Account account)
        {
            var encrypted = new Account();
            encrypted.Id = account.Id;
            encrypted.AccountCategory = account.AccountCategory;
            encrypted.AccountName = EncryptUtils.EncryptStringAES(account.AccountName, _key, cipherMode, _iv, paddingMode);
            encrypted.AccountKey = EncryptUtils.EncryptStringAES(account.AccountKey, _key, cipherMode, _iv, paddingMode);
            encrypted.AccountValue = EncryptUtils.EncryptStringAES(account.AccountValue, _key, cipherMode, _iv, paddingMode);
            return encrypted;
        }


        // 异步方法
        public async Task<int> AddAccountAsync(Account account)
        {
            var newAc = EncryptAccount(account);
            _context.Accounts.Add(newAc);
            return await _context.SaveChangesAsync();
        }

        //public async Task<Account> GetAccountByIdAsync(int id)
        //{
        //    return await _context.Accounts.FindAsync(id);
        //}

        public async Task<bool> AddOrUpdateAccountAsync(Account account)
        {
            var encryptedAc = EncryptAccount(account);
            var dbAc = _context.Accounts.FirstOrDefault(p => p.Id == encryptedAc.Id);
            if (dbAc == null)
            {
                _context.Accounts.Add(encryptedAc);
            }
            else
            {
                dbAc.AccountCategory = encryptedAc.AccountCategory;
                dbAc.AccountName = encryptedAc.AccountName;
                dbAc.AccountKey = encryptedAc.AccountKey;
                dbAc.AccountValue = encryptedAc.AccountValue;
                _context.Accounts.Update(dbAc);
            }
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAccountAsync(int id)
        {
            var account = await _context.Accounts.FindAsync(id);
            if (account == null) return false;

            _context.Accounts.Remove(account);
            return await _context.SaveChangesAsync() > 0;
        }

        public IEnumerable<Account> GetAllAccounts()
        {
            var all = _context.Accounts.ToList();
            foreach (var item in all)
            {
                var newAc = DecryptAccount(item);
                yield return newAc;
            }
        }
        public IEnumerable<Account> SearchAccounts(string searchText)
        {
            var all = GetAllAccounts();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                return all;
            }
            var ac = all.Where(p => p.AccountName.Contains(searchText, StringComparison.OrdinalIgnoreCase)
                                                || p.AccountKey.Contains(searchText, StringComparison.OrdinalIgnoreCase)
                                                || p.AccountValue.Contains(searchText, StringComparison.OrdinalIgnoreCase)
                                            );
            return ac;
        }

        //// 同步方法
        //public int AddAccount(Account account)
        //{
        //    _context.Accounts.Add(account);
        //    return _context.SaveChanges();
        //}

        //public Account GetAccountById(int id)
        //{
        //    return _context.Accounts.Find(id);
        //}

        //// 更多扩展查询示例
        //public List<Account> GetAccountsByCategory(string category)
        //{
        //    return _context.Accounts
        //        .Where(a => a.AccountCategory == category)
        //        .ToList();
        //}

        public void Dispose()
        {
            _context?.Dispose();
        }

    }
}
