# UROVO OCR SDK for .NET MAUI

.NET MAUI wrapper for UROVO OCR SDK, providing Optical Character Recognition (OCR) functionality support.

## Platform Support

- Android

## Features

- **Service Binding**: Bind OCR service for initialization
- **Authentication**: InitAuth authorization verification
- **Image Recognition**: Recognize image files from specified paths
- **Callback Listeners**: Monitor service binding status and recognition results
- **Status Management**: Check service initialization status

## Requirements

- **.NET**: 8.0+
- **MAUI**: .NET MAUI workload
- **Android SDK**: API 21+
- **Dependencies**: Com.Uocr.UOCRManager

## Quick Start

### 1. Initialize OCR Service

Bind the service in the page constructor:

```csharp
using Com.Uocr;
using Com.Uocr.Aidl;
using Com.Uocr.Listener;

#if ANDROID
using Android.Content;
using Android.App;
#endif

public partial class MainPage : ContentPage
{
#if ANDROID
    MStatuListener mStatuListener = null;
    MOCRListener mOCRListener = null;
#endif

    public MainPage()
    {
        InitializeComponent();
#if ANDROID
        // Create listeners
        mOCRListener = new MOCRListener(this);
        mStatuListener = new MStatuListener(this);

        // Bind OCR service
        UOCRManager.Instance.BindService(GetAndroidContext(), mStatuListener);
#endif
    }

#if ANDROID
    // Get Android Context
    private Context GetAndroidContext()
    {
        return Application.Context;
    }
#endif
}
```

### 2. Implement Status Listener

```csharp
#if ANDROID
class MStatuListener : StatusListener
{
    MainPage mainPage = null;

    public MStatuListener(MainPage mainPage)
    {
        this.mainPage = mainPage;
    }

    public override void BindStatus(bool bind)
    {
        mainPage?.OnBindStatus(bind);
    }
}
#endif

public void OnBindStatus(bool isBind)
{
    ShowInfo($"OnBindStatus:{isBind}");
    
    if (isBind)
    {
#if ANDROID
        // Register OCR callback
        UOCRManager.Instance.RegisterCallback(mOCRListener);
        
        // Initialize authentication
        UOCRManager.Instance.InitAuth();
#endif
    }
}
```

### 3. Implement OCR Listener

```csharp
#if ANDROID
class MOCRListener : OCRListener
{
    MainPage mainPage = null;

    public MOCRListener(MainPage mainPage)
    {
        this.mainPage = mainPage;
    }

    public override void AuthRes(int code, string msg)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            mainPage?.ShowInfo($"AuthRes code:{code}, msg:{msg}");
        });
    }

    public override void OnRecognize(ResultRoot resultRoot)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            mainPage?.ShowInfo($"OnRecognize：{resultRoot?.Text}");
        });
    }
}
#endif
```

### 4. Perform Recognition

```csharp
private void OnCounterClicked(object sender, EventArgs e)
{
    // Get image path
    string path = InputEntry.Text;
    
#if ANDROID
    // Check if service is initialized
    if (!UOCRManager.Instance.InitStatus)
    {
        ShowInfo("failed, not init yet, retry again");
        UOCRManager.Instance.BindService(GetAndroidContext(), mStatuListener);
        return;
    }
    
    // Perform recognition
    UOCRManager.Instance.RecognizePath(path);
#endif
}
```

## API Documentation

### UOCRManager (Singleton)

#### Instance
Get the UOCRManager singleton instance

```csharp
UOCRManager.Instance
```

**Type:** `UOCRManager`

#### BindService(Context context, StatusListener listener)
Bind OCR service

```csharp
UOCRManager.Instance.BindService(GetAndroidContext(), mStatuListener);
```

**Parameters:**
- `context`: Android Context (usually use `Application.Context`)
- `listener`: Status listener to monitor service binding status

**Note:** This method must be called before using OCR functionality

#### UnbindService()
Unbind OCR service

```csharp
UOCRManager.Instance.UnbindService();
```

**Note:** Call when page is destroyed or OCR functionality is no longer needed

#### RegisterCallback(OCRListener listener)
Register OCR callback listener

```csharp
UOCRManager.Instance.RegisterCallback(mOCRListener);
```

**Parameters:**
- `listener`: OCR listener to monitor authentication and recognition results

**Note:** Must be called after service binding succeeds

#### InitAuth()
Initialize authentication

```csharp
UOCRManager.Instance.InitAuth();
```

**Note:** 
- Call after service binding succeeds
- Authentication result is returned via `OCRListener.AuthRes()` callback

#### RecognizePath(string path)
Recognize image at specified path

```csharp
UOCRManager.Instance.RecognizePath("/storage/emulated/0/DCIM/test.jpg");
```

**Parameters:**
- `path`: Full path to the image file

**Note:** 
- Recognition result is returned via `OCRListener.OnRecognize()` callback
- Must be called after service initialization completes

#### InitStatus
Get service initialization status

```csharp
bool isInit = UOCRManager.Instance.InitStatus;
```

**Returns:** 
- `true`: Service is initialized
- `false`: Service is not initialized

**Note:** Check this status before performing recognition

### StatusListener (Abstract Class)

Service status listener

#### BindStatus(bool bind)
Service binding status callback

```csharp
public override void BindStatus(bool bind)
{
    if (bind)
    {
        // Service binding succeeded
        UOCRManager.Instance.RegisterCallback(mOCRListener);
        UOCRManager.Instance.InitAuth();
    }
    else
    {
        // Service binding failed
    }
}
```

**Parameters:**
- `bind`: 
  - `true`: Binding succeeded
  - `false`: Binding failed

### OCRListener (Abstract Class)

OCR result listener

#### AuthRes(int code, string msg)
Authentication result callback

```csharp
public override void AuthRes(int code, string msg)
{
    MainThread.BeginInvokeOnMainThread(() =>
    {
        if (code == 0)
        {
            // Authentication succeeded
            Console.WriteLine($"Auth success: {msg}");
        }
        else
        {
            // Authentication failed
            Console.WriteLine($"Auth failed code:{code}, msg:{msg}");
        }
    });
}
```

**Parameters:**
- `code`: Authentication result code
  - `0`: Authentication succeeded
  - `Non-0`: Authentication failed
- `msg`: Result description

#### OnRecognize(ResultRoot resultRoot)
Recognition result callback

```csharp
public override void OnRecognize(ResultRoot resultRoot)
{
    MainThread.BeginInvokeOnMainThread(() =>
    {
        if (resultRoot != null)
        {
            string text = resultRoot.Text;  // Recognized text
            Console.WriteLine($"Recognition result: {text}");
        }
    });
}
```

**Parameters:**
- `resultRoot`: Recognition result object
  - `resultRoot.Text`: Recognized text content

### ResultRoot

Recognition result data class

#### Text
Recognized text content

```csharp
string text = resultRoot.Text;
```

**Type:** `string`

## Complete Example

```csharp
namespace OCR_NET8
{
    using Com.Uocr;
    using Com.Uocr.Aidl;
    using Com.Uocr.Listener;
    
#if ANDROID
    using Android.Content;
    using Android.App;
#endif

    public partial class MainPage : ContentPage
    {
#if ANDROID
        MStatuListener mStatuListener = null;
        MOCRListener mOCRListener = null;
#endif
        
        public MainPage()
        {
            InitializeComponent();
            
#if ANDROID
            // Create listeners
            mOCRListener = new MOCRListener(this);
            mStatuListener = new MStatuListener(this);

            // Bind service
            UOCRManager.Instance.BindService(GetAndroidContext(), mStatuListener);
#endif
        }

        // Recognition button click event
        private void OnRecognizeClicked(object sender, EventArgs e)
        {
            // Get image path
            string path = InputEntry.Text;
            
#if ANDROID
            // Check service status
            if (!UOCRManager.Instance.InitStatus)
            {
                ShowInfo("Service not initialized, please retry");
                UOCRManager.Instance.BindService(GetAndroidContext(), mStatuListener);
                return;
            }
            
            // Perform recognition
            UOCRManager.Instance.RecognizePath(path);
            ShowInfo("Recognizing...");
#endif
        }

        // Service binding status callback
        public void OnBindStatus(bool isBind)
        {
            ShowInfo($"Service binding status: {isBind}");
            
            if (isBind)
            {
#if ANDROID
                // Register OCR callback
                UOCRManager.Instance.RegisterCallback(mOCRListener);
                
                // Initialize authentication
                UOCRManager.Instance.InitAuth();
#endif
            }
        }

        // Display info to UI
        private void ShowInfo(string info)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                InfoTv.Text = info;
            });
        }

#if ANDROID
        // Status listener
        class MStatuListener : StatusListener
        {
            MainPage mainPage = null;

            public MStatuListener(MainPage mainPage)
            {
                this.mainPage = mainPage;
            }

            public override void BindStatus(bool bind)
            {
                mainPage?.OnBindStatus(bind);
            }
        }

        // OCR listener
        class MOCRListener : OCRListener
        {
            MainPage mainPage = null;

            public MOCRListener(MainPage mainPage)
            {
                this.mainPage = mainPage;
            }

            // Authentication result
            public override void AuthRes(int code, string msg)
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    if (code == 0)
                    {
                        mainPage?.ShowInfo($"Auth success: {msg}");
                    }
                    else
                    {
                        mainPage?.ShowInfo($"Auth failed code:{code}, msg:{msg}");
                    }
                });
            }

            // Recognition result
            public override void OnRecognize(ResultRoot resultRoot)
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    if (resultRoot != null && !string.IsNullOrEmpty(resultRoot.Text))
                    {
                        mainPage?.ShowInfo($"Recognition result: {resultRoot.Text}");
                    }
                    else
                    {
                        mainPage?.ShowInfo("No text recognized");
                    }
                });
            }
        }

        // Get Android Context
        private Context GetAndroidContext()
        {
            return Application.Context;
        }
#endif

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            
#if ANDROID
            // Unbind service
            UOCRManager.Instance.UnbindService();
#endif
        }
    }
}
```

## XAML UI Example

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="OCR_NET8.MainPage">

    <ScrollView>
        <VerticalStackLayout Padding="30,0" Spacing="25">
            
            <Label 
                Text="UROVO OCR Demo"
                FontSize="32"
                HorizontalOptions="Center" />

            <Entry 
                x:Name="InputEntry"
                Placeholder="Enter image path, e.g.: /storage/emulated/0/DCIM/test.jpg"
                FontSize="14" />

            <Button 
                Text="Start Recognition"
                Clicked="OnRecognizeClicked"
                HorizontalOptions="Center" />

            <Label 
                x:Name="InfoTv"
                Text="Waiting for recognition..."
                FontSize="18"
                HorizontalOptions="Center"
                VerticalOptions="Center" />

        </VerticalStackLayout>
    </ScrollView>

</ContentPage>
```

## Workflow

```
1. Bind service
   UOCRManager.Instance.BindService()
           ↓
   StatusListener.BindStatus(true)
           ↓
2. Register callback
   UOCRManager.Instance.RegisterCallback()
           ↓
3. Initialize authentication
   UOCRManager.Instance.InitAuth()
           ↓
   OCRListener.AuthRes(code, msg)
           ↓
4. Perform recognition
   UOCRManager.Instance.RecognizePath(path)
           ↓
   OCRListener.OnRecognize(resultRoot)
           ↓
5. Get result
   resultRoot.Text
```

## Important Notes

1. **Service Binding**:
   - Must call `BindService()` before using OCR functionality
   - Binding is asynchronous, result is notified via `BindStatus()` callback
   - Need to rebind if binding fails

2. **Initialization Order**:
   ```csharp
   // Correct order:
   BindService()           // 1. Bind service
     -> BindStatus(true)   // 2. Wait for binding success
     -> RegisterCallback() // 3. Register callback
     -> InitAuth()         // 4. Initialize authentication
     -> RecognizePath()    // 5. Perform recognition
   ```

3. **Status Check**:
   - Must check `InitStatus` before performing recognition
   - Need to rebind service if `InitStatus` is `false`

4. **Thread Safety**:
   - All listener callbacks may be executed on background threads
   - Must use `MainThread.BeginInvokeOnMainThread()` when updating UI

5. **Resource Release**:
   - Call `UnbindService()` when page is destroyed to release resources
   - Unbind service in `OnDisappearing()`

6. **Image Path**:
   - Must provide full file system path
   - Ensure the app has permission to read the path
   - Supported formats: JPG, PNG and other common image formats

7. **Authentication Verification**:
   - `InitAuth()` must be called after service binding succeeds
   - Cannot use recognition functionality if authentication fails
   - Authentication result is returned via `AuthRes()` callback

8. **Error Handling**:
   - Check `InitStatus` to prevent calling when not initialized
   - Handle error codes in `AuthRes()`
   - Validate `resultRoot` and `resultRoot.Text` for null

## Permission Configuration

Add necessary permissions in `AndroidManifest.xml`:

```xml
<uses-permission android:name="android.permission.READ_EXTERNAL_STORAGE" />
<uses-permission android:name="android.permission.WRITE_EXTERNAL_STORAGE" />
```

For Android 13+, also need to request runtime permissions:

```csharp
#if ANDROID
private async Task<bool> CheckStoragePermission()
{
    var status = await Permissions.CheckStatusAsync<Permissions.StorageRead>();
    
    if (status != PermissionStatus.Granted)
    {
        status = await Permissions.RequestAsync<Permissions.StorageRead>();
    }
    
    return status == PermissionStatus.Granted;
}
#endif
```

## Optimization Suggestions

### 1. Asynchronous Processing

```csharp
private async void OnRecognizeClicked(object sender, EventArgs e)
{
    // Check permissions
    if (!await CheckStoragePermission())
    {
        ShowInfo("Storage permission required");
        return;
    }
    
    // Perform recognition
    await Task.Run(() =>
    {
#if ANDROID
        UOCRManager.Instance.RecognizePath(InputEntry.Text);
#endif
    });
}
```

### 2. Enhanced Error Handling

```csharp
public override void OnRecognize(ResultRoot resultRoot)
{
    MainThread.BeginInvokeOnMainThread(() =>
    {
        try
        {
            if (resultRoot == null)
            {
                mainPage?.ShowInfo("Recognition failed: result is null");
                return;
            }
            
            if (string.IsNullOrEmpty(resultRoot.Text))
            {
                mainPage?.ShowInfo("No text content recognized");
                return;
            }
            
            mainPage?.ShowInfo($"Recognition success:\n{resultRoot.Text}");
        }
        catch (Exception ex)
        {
            mainPage?.ShowInfo($"Error processing result: {ex.Message}");
        }
    });
}
```

### 3. Path Validation

```csharp
private bool ValidateImagePath(string path)
{
    if (string.IsNullOrWhiteSpace(path))
    {
        ShowInfo("Please enter image path");
        return false;
    }
    
    if (!File.Exists(path))
    {
        ShowInfo("Image file does not exist");
        return false;
    }
    
    string ext = Path.GetExtension(path).ToLower();
    if (ext != ".jpg" && ext != ".png" && ext != ".jpeg")
    {
        ShowInfo("Unsupported image format");
        return false;
    }
    
    return true;
}
```

## Troubleshooting

### Service Binding Failed
- Confirm if device supports OCR functionality
- Check if UOCR service is installed
- Check logcat logs for detailed errors

### Authentication Failed
- Check device authorization status
- Contact UROVO for authorization
- Confirm authorization has not expired

### Recognition Failed
- Verify image path is correct
- Confirm app has read permissions
- Check if image format is supported
- Ensure image quality is clear

### InitStatus is false
- Check if service binding succeeded
- Confirm InitAuth() has been called
- Wait for authentication to complete before performing recognition

## Version Requirements

- **.NET**: 8.0+
- **.NET MAUI**: 8.0+
- **Android SDK**: API 21+ (Android 5.0+)
- **Dependencies**: Com.Uocr.UOCRManager

## Technical Support

For technical support, please contact UROVO technical support team.

## License

Copyright © UROVO Technology Co., Ltd.
