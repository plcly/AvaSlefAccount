using Android;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Health.Connect.DataTypes;
using Android.Net;
using Android.OS;
using Android.Provider;
using AndroidX.Core.App;
using AndroidX.Core.Content;
using Avalonia;
using Avalonia.Android;

namespace AvaSlefAccount.Android;

[Activity(
    Label = "AvaSlefAccount.Android",
    Theme = "@style/MyTheme.NoActionBar",
    Icon = "@drawable/icon",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
public class MainActivity : AvaloniaMainActivity<App>
{
    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
    {
        // 检查权限是否已授予
        if (ContextCompat.CheckSelfPermission(this, Manifest.Permission.WriteExternalStorage) != Permission.Granted)
        {
            // 请求权限
            ActivityCompat.RequestPermissions(this,
                new[] { Manifest.Permission.WriteExternalStorage }, 100
                );
        }
        if (ContextCompat.CheckSelfPermission(this, Manifest.Permission.ManageExternalStorage) != Permission.Granted)
        {
            // 请求权限
            ActivityCompat.RequestPermissions(this,
                new[] { Manifest.Permission.ManageExternalStorage }, 1
                );
        }

        if (Build.VERSION.SdkInt >= BuildVersionCodes.R && !Environment.IsExternalStorageManager)
        {
            AvaSlefAccount.Services.Settings.Instance.HasPathAuthority = false;
            //Intent intent = new Intent("miui.intent.action.APP_PERM_EDITOR");
            //intent.SetClassName("com.miui.securitycenter", "com.miui.permcenter.permissions.PermissionsEditorActivity");
            //intent.PutExtra("extra_pkgname", PackageName);
            //StartActivity(intent);
            //if (Environment.IsExternalStorageManager)
            //{
            //    AvaSlefAccount.Services.Settings.Instance.HasPathAuthority = true;
            //}
            //var miuiIntent = new Intent(Settings.ActionManageAllFilesAccessPermission);
            //miuiIntent.SetClassName(
            //    "com.miui.securitycenter",
            //    "com.miui.permcenter.permissions.SettingsActivity"
            //);
            //miuiIntent.PutExtra("extra_pkgname", PackageName);
            //StartActivity(miuiIntent);
        }


        return base.CustomizeAppBuilder(builder)
            .WithInterFont();
    }


}
