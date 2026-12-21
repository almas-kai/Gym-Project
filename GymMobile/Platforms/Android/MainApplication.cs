using Android.App;
using Android.Runtime;

namespace GymMobile;

[Application]
internal class MainApplication : MauiApplication
{
    internal MainApplication(IntPtr handle, JniHandleOwnership ownership)
        : base(handle, ownership)
    {
    }

    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
