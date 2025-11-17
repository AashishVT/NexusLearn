# 📱 SkillForge Android Deployment Guide

## 🎯 Overview

The **SkillForge Mobile** app is built with **.NET MAUI** (Multi-platform App UI) and can run on Android, iOS, Windows, and macOS from a single codebase.

This guide focuses on building and deploying to **Android**.

---

## 📦 Prerequisites

### Development Machine
- **Windows 10/11** (x64)
- **.NET 8 SDK** installed
- **Android SDK** (installed via `dotnet workload restore`)
- **Visual Studio 2022** or **VS Code**
- **Android Device** or **Android Emulator**

### Mobile App Project
```
E:\NexusLearn AI\SkillForge\SkillForge.Mobile\
├── Platforms/Android/          # Android-specific code
├── MauiProgram.cs              # MAUI app configuration
├── AppShell.xaml               # Navigation shell
├── MainPage.xaml               # Home page
└── SkillForge.Mobile.csproj    # Project file
```

---

## 🚀 Step 1: Clone & Setup

```bash
# Clone the repository
git clone https://github.com/AashishVT/NexusLearn.git
cd NexusLearn/SkillForge

# Restore MAUI workloads for Android
dotnet workload restore

# Build the entire solution
dotnet build
```

---

## 📱 Step 2: Build Android APK

### Debug Build (Fast Development)
```bash
cd SkillForge.Mobile

# Build for Android (Debug)
dotnet build -f net8.0-android -c Debug

# Or publish as APK
dotnet publish -f net8.0-android -c Debug -p:AndroidKeyStore=false
```

### Release Build (Production)
```bash
cd SkillForge.Mobile

# Build for Android (Release)
dotnet build -f net8.0-android -c Release

# Publish as signed APK
dotnet publish -f net8.0-android -c Release \
  -p:AndroidKeyStore=true \
  -p:AndroidSigningKeyStore=true \
  -p:AndroidSigningKeyAlias=skillforge \
  -p:AndroidSigningKeyPass=your_key_password \
  -p:AndroidSigningStorePass=your_store_password
```

**Output location:**
```
SkillForge.Mobile\bin\Release\net8.0-android\publish\
├── SkillForge.Mobile.apk        # Unsigned APK
└── SkillForge.Mobile-Signed.apk # Signed APK (for Play Store)
```

---

## 🔑 Step 3: Create Signing Keystore (Production)

### Generate Keystore
```bash
keytool -genkey -v -keystore skillforge.keystore \
  -keyalg RSA -keysize 2048 \
  -validity 10000 \
  -alias skillforge \
  -storepass your_store_password \
  -keypass your_key_password
```

### Store Keystore Securely
```bash
# Copy keystore to secure location
cp skillforge.keystore /path/to/secure/location/

# Add to .gitignore (never commit keys!)
echo "skillforge.keystore" >> .gitignore
git add .gitignore
git commit -m "Add keystore to .gitignore"
```

---

## 📲 Step 4: Deploy to Android Device

### Connect Physical Device
```bash
# Enable Developer Mode on Android device:
# Settings → About Phone → Tap Build Number 7 times
# Settings → Developer Options → Enable USB Debugging

# Connect via USB and verify connection
adb devices
# Output: <device-id>    device
```

### Deploy APK
```bash
# Deploy debug APK to connected device
adb install bin/Debug/net8.0-android/SkillForge.Mobile-debug.apk

# Or use dotnet to deploy directly
dotnet maui run -f net8.0-android
```

---

## 🖥️ Step 5: Android Emulator Setup

### Create Android Virtual Device (AVD)
```bash
# List available emulators
emulator -list-avds

# Create new emulator (if needed)
# Use Android Studio or command-line:
avdmanager create avd -n skillforge_emulator -k "system-images;android-34;default;x86_64"

# Launch emulator
emulator -avd skillforge_emulator
```

### Deploy to Emulator
```bash
# Run app on emulator
dotnet maui run -f net8.0-android
```

---

## 🌐 Step 6: Connect to Backend API

### Update API Configuration
Edit `SkillForge.Mobile/MauiProgram.cs`:

```csharp
// Add HttpClient with API base address
builder.Services
    .AddScoped(sp => 
        new HttpClient { 
            BaseAddress = new Uri("http://10.0.2.2:5000")  // 10.0.2.2 is emulator localhost
        });

// Or for physical device:
// BaseAddress = new Uri("http://your-server-ip:5000")
```

### Create API Service Client
Create `SkillForge.Mobile/Services/SkillForgeApiClient.cs`:

```csharp
using Refit;

namespace SkillForge.Mobile.Services;

[Headers("Accept: application/json")]
public interface ISkillForgeApiClient
{
    [Post("/api/auth/register")]
    Task<ApiResponse<AuthResponse>> RegisterAsync(RegisterRequest request);

    [Post("/api/auth/token")]
    Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request);

    [Post("/api/auth/refresh")]
    Task<ApiResponse<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request);

    [Get("/health")]
    Task<ApiResponse<HealthResponse>> HealthCheckAsync();
}

public class AuthResponse
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
    public long ExpiresIn { get; set; }
}

public class RegisterRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
}

public class LoginRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
}

public class RefreshTokenRequest
{
    public string RefreshToken { get; set; }
}

public class HealthResponse
{
    public string Status { get; set; }
}
```

### Register in Dependency Injection
Update `MauiProgram.cs`:

```csharp
using Refit;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder()
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Register HTTP Client
        builder.Services
            .AddScoped(sp => 
                new HttpClient { 
                    BaseAddress = new Uri("http://10.0.2.2:5000")
                });

        // Register Refit API client
        builder.Services
            .AddRefitClient<ISkillForgeApiClient>()
            .ConfigureHttpClient(c => c.BaseAddress = new Uri("http://10.0.2.2:5000"));

        return builder.Build();
    }
}
```

---

## 📲 Step 7: Update Mobile UI

### Create Login Page
Create `SkillForge.Mobile/Pages/LoginPage.xaml`:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             Title="SkillForge Login">
    <VerticalStackLayout Spacing="20" Padding="20">
        
        <Label Text="SkillForge AI" FontSize="32" FontAttributes="Bold" HorizontalTextAlignment="Center"/>
        
        <Entry x:Name="EmailEntry" Placeholder="Email" Keyboard="Email"/>
        <Entry x:Name="PasswordEntry" Placeholder="Password" IsPassword="True"/>
        
        <Button Text="Login" Clicked="OnLoginClicked" BackgroundColor="#4A90E2"/>
        <Button Text="Register" Clicked="OnRegisterClicked" BackgroundColor="#27AE60"/>
        
        <Label x:Name="ErrorLabel" Text="" TextColor="Red" FontSize="12"/>
        
    </VerticalStackLayout>
</ContentPage>
```

Create `SkillForge.Mobile/Pages/LoginPage.xaml.cs`:

```csharp
using SkillForge.Mobile.Services;

namespace SkillForge.Mobile.Pages;

public partial class LoginPage : ContentPage
{
    private readonly ISkillForgeApiClient _apiClient;

    public LoginPage(ISkillForgeApiClient apiClient)
    {
        InitializeComponent();
        _apiClient = apiClient;
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        try
        {
            var response = await _apiClient.LoginAsync(new LoginRequest
            {
                Email = EmailEntry.Text,
                Password = PasswordEntry.Text
            });

            if (response.IsSuccessStatusCode)
            {
                // Store tokens
                await SecureStorage.SetAsync("access_token", response.Content.AccessToken);
                await SecureStorage.SetAsync("refresh_token", response.Content.RefreshToken);

                // Navigate to home
                await Shell.Current.GoToAsync("home");
            }
            else
            {
                ErrorLabel.Text = "Login failed";
            }
        }
        catch (Exception ex)
        {
            ErrorLabel.Text = $"Error: {ex.Message}";
        }
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("register");
    }
}
```

---

## 🛠️ Step 8: Configure for Backend Connection

### Update API URLs by Environment

Create `SkillForge.Mobile/Config/AppConfig.cs`:

```csharp
#if DEBUG
    public static class AppConfig
    {
        // For emulator
        public const string ApiBaseUrl = "http://10.0.2.2:5000";
        
        // For physical device on same network
        // public const string ApiBaseUrl = "http://192.168.1.100:5000";
    }
#else
    public static class AppConfig
    {
        // Production API URL
        public const string ApiBaseUrl = "https://api.nexuslearn.ai";
    }
#endif
```

---

## 🔐 Step 9: Security Configuration

### Add AndroidManifest Permissions
Edit `SkillForge.Mobile/Platforms/Android/AndroidManifest.xml`:

```xml
<?xml version="1.0" encoding="utf-8"?>
<manifest xmlns:android="http://schemas.android.com/apk/res/android">
    <uses-permission android:name="android.permission.INTERNET" />
    <uses-permission android:name="android.permission.ACCESS_NETWORK_STATE" />
    <uses-permission android:name="android.permission.CAMERA" />
    <uses-permission android:name="android.permission.READ_EXTERNAL_STORAGE" />
</manifest>
```

### Update Build Configuration
Edit `SkillForge.Mobile/SkillForge.Mobile.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
    <PropertyGroup>
        <!-- ... other properties ... -->
        
        <!-- Android Security -->
        <AndroidMinimumVersion>24</AndroidMinimumVersion>
        <AndroidTargetSdkVersion>34</AndroidTargetSdkVersion>
        <AndroidUseAapt2>true</AndroidUseAapt2>
        
        <!-- Enable debugging -->
        <AndroidDebugSymbols>true</AndroidDebugSymbols>
    </PropertyGroup>
</Project>
```

---

## 📤 Step 10: Publish to Google Play Store

### Prerequisites
1. **Google Play Developer Account** ($25 one-time fee)
2. **Keystore file** (already created in Step 3)
3. **Signed APK/AAB** (Android App Bundle)

### Create Signed Bundle
```bash
cd SkillForge.Mobile

dotnet publish -f net8.0-android -c Release \
  -p:AndroidPackageFormat=aab \
  -p:AndroidKeyStore=true \
  -p:AndroidSigningKeyStore=true \
  -p:AndroidSigningKeyAlias=skillforge \
  -p:AndroidSigningKeyPass=your_key_password \
  -p:AndroidSigningStorePass=your_store_password
```

### Upload to Play Store
1. Go to [Google Play Console](https://play.google.com/console)
2. Create new app
3. Upload AAB (Android App Bundle)
4. Fill store listing details
5. Set pricing and content rating
6. Submit for review

---

## 🔍 Troubleshooting

### Issue: "ANDROID_SDK_ROOT not set"
```bash
# Set Android SDK path
$env:ANDROID_SDK_ROOT = "C:\Program Files (x86)\Android\android-sdk"
```

### Issue: "Emulator not starting"
```bash
# List available AVDs
emulator -list-avds

# Delete and recreate
avdmanager delete avd -n skillforge_emulator
avdmanager create avd -n skillforge_emulator -k "system-images;android-34;default;x86_64"
```

### Issue: "Cannot connect to backend"
```bash
# For emulator: use 10.0.2.2 instead of localhost
# For physical device: use actual IP address (not localhost)
# Check firewall: open port 5000
```

### Issue: "APK not installing"
```bash
# Clear app cache
adb shell pm clear com.companyname.skillforge.mobile

# Uninstall and reinstall
adb uninstall com.companyname.skillforge.mobile
adb install bin/Debug/net8.0-android/SkillForge.Mobile-debug.apk
```

---

## 📱 Testing Checklist

- [ ] App builds successfully
- [ ] Launches on Android device/emulator
- [ ] Can register new user
- [ ] Can login with existing credentials
- [ ] Can refresh authentication token
- [ ] API calls return expected data
- [ ] Error handling works properly
- [ ] Offline mode works (if implemented)
- [ ] Performance is acceptable
- [ ] Battery/data usage is reasonable

---

## 🚀 Deployment Commands

```bash
# Build debug APK
dotnet publish -f net8.0-android -c Debug -p:AndroidKeyStore=false

# Deploy to device
adb install -r bin/Debug/net8.0-android/SkillForge.Mobile-debug.apk

# Build release APK
dotnet publish -f net8.0-android -c Release \
  -p:AndroidKeyStore=true \
  -p:AndroidSigningKeyStore=true \
  -p:AndroidSigningKeyAlias=skillforge

# Build AAB for Play Store
dotnet publish -f net8.0-android -c Release -p:AndroidPackageFormat=aab

# Monitor logs
adb logcat -s "SkillForge"

# Run tests
dotnet test
```

---

## 📚 Resources

- [.NET MAUI Documentation](https://learn.microsoft.com/en-us/dotnet/maui)
- [Android Developer Guide](https://developer.android.com)
- [Google Play Console](https://play.google.com/console)
- [Refit HTTP Client](https://github.com/reactiveui/refit)
- [MAUI Security Best Practices](https://learn.microsoft.com/en-us/dotnet/maui/security)

---

## 📞 Support

For issues or questions:
1. Check [GitHub Issues](https://github.com/AashishVT/NexusLearn/issues)
2. Review [IMPLEMENTATION.md](IMPLEMENTATION.md)
3. Check [COMMANDS.md](COMMANDS.md)
4. Visit [Community Discord](https://discord.gg/nexuslearn)

---

**Last Updated:** November 17, 2025  
**Version:** 1.0.0  
**Status:** ✅ Ready for Android Deployment

