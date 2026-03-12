# UROVO OCR SDK for .NET MAUI

UROVO OCR SDK的.NET MAUI封装，提供光学字符识别（OCR）功能支持。

## 平台支持

- Android

## 功能特性

- **服务绑定**: 绑定OCR服务进行初始化
- **身份认证**: InitAuth授权验证
- **图片识别**: 识别指定路径的图片文件
- **回调监听**: 监听服务绑定状态和识别结果
- **状态管理**: 检查服务初始化状态

## 环境要求

- **.NET**: 8.0+
- **MAUI**: .NET MAUI workload
- **Android SDK**: API 21+
- **依赖**: Com.Uocr.UOCRManager

## 快速开始

### 1. 初始化OCR服务

在页面构造函数中绑定服务：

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
        // 创建监听器
        mOCRListener = new MOCRListener(this);
        mStatuListener = new MStatuListener(this);

        // 绑定OCR服务
        UOCRManager.Instance.BindService(GetAndroidContext(), mStatuListener);
#endif
    }

#if ANDROID
    // 获取Android Context
    private Context GetAndroidContext()
    {
        return Application.Context;
    }
#endif
}
```

### 2. 实现状态监听器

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
        // 注册OCR回调
        UOCRManager.Instance.RegisterCallback(mOCRListener);
        
        // 初始化授权
        UOCRManager.Instance.InitAuth();
#endif
    }
}
```

### 3. 实现OCR监听器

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

### 4. 执行识别

```csharp
private void OnCounterClicked(object sender, EventArgs e)
{
    // 获取图片路径
    string path = InputEntry.Text;
    
#if ANDROID
    // 检查服务是否已初始化
    if (!UOCRManager.Instance.InitStatus)
    {
        ShowInfo("failed, not init yet, retry again");
        UOCRManager.Instance.BindService(GetAndroidContext(), mStatuListener);
        return;
    }
    
    // 执行识别
    UOCRManager.Instance.RecognizePath(path);
#endif
}
```

## API文档

### UOCRManager (单例)

#### Instance
获取UOCRManager单例实例

```csharp
UOCRManager.Instance
```

**类型:** `UOCRManager`

#### BindService(Context context, StatusListener listener)
绑定OCR服务

```csharp
UOCRManager.Instance.BindService(GetAndroidContext(), mStatuListener);
```

**参数:**
- `context`: Android Context (通常使用`Application.Context`)
- `listener`: 状态监听器，监听服务绑定状态

**说明:** 必须在使用OCR功能前调用此方法

#### UnbindService()
解绑OCR服务

```csharp
UOCRManager.Instance.UnbindService();
```

**说明:** 页面销毁或不再需要OCR功能时调用

#### RegisterCallback(OCRListener listener)
注册OCR回调监听器

```csharp
UOCRManager.Instance.RegisterCallback(mOCRListener);
```

**参数:**
- `listener`: OCR监听器，监听授权和识别结果

**说明:** 必须在服务绑定成功后调用

#### InitAuth()
初始化授权

```csharp
UOCRManager.Instance.InitAuth();
```

**说明:** 
- 在服务绑定成功后调用
- 授权结果通过`OCRListener.AuthRes()`回调返回

#### RecognizePath(string path)
识别指定路径的图片

```csharp
UOCRManager.Instance.RecognizePath("/storage/emulated/0/DCIM/test.jpg");
```

**参数:**
- `path`: 图片文件的完整路径

**说明:** 
- 识别结果通过`OCRListener.OnRecognize()`回调返回
- 必须在服务初始化完成后调用

#### InitStatus
获取服务初始化状态

```csharp
bool isInit = UOCRManager.Instance.InitStatus;
```

**返回值:** 
- `true`: 服务已初始化
- `false`: 服务未初始化

**说明:** 执行识别前应检查此状态

### StatusListener (抽象类)

服务状态监听器

#### BindStatus(bool bind)
服务绑定状态回调

```csharp
public override void BindStatus(bool bind)
{
    if (bind)
    {
        // 服务绑定成功
        UOCRManager.Instance.RegisterCallback(mOCRListener);
        UOCRManager.Instance.InitAuth();
    }
    else
    {
        // 服务绑定失败
    }
}
```

**参数:**
- `bind`: 
  - `true`: 绑定成功
  - `false`: 绑定失败

### OCRListener (抽象类)

OCR结果监听器

#### AuthRes(int code, string msg)
授权结果回调

```csharp
public override void AuthRes(int code, string msg)
{
    MainThread.BeginInvokeOnMainThread(() =>
    {
        if (code == 0)
        {
            // 授权成功
            Console.WriteLine($"授权成功: {msg}");
        }
        else
        {
            // 授权失败
            Console.WriteLine($"授权失败 code:{code}, msg:{msg}");
        }
    });
}
```

**参数:**
- `code`: 授权结果码
  - `0`: 授权成功
  - `非0`: 授权失败
- `msg`: 结果描述信息

#### OnRecognize(ResultRoot resultRoot)
识别结果回调

```csharp
public override void OnRecognize(ResultRoot resultRoot)
{
    MainThread.BeginInvokeOnMainThread(() =>
    {
        if (resultRoot != null)
        {
            string text = resultRoot.Text;  // 识别出的文本
            Console.WriteLine($"识别结果: {text}");
        }
    });
}
```

**参数:**
- `resultRoot`: 识别结果对象
  - `resultRoot.Text`: 识别出的文本内容

### ResultRoot

识别结果数据类

#### Text
识别出的文本内容

```csharp
string text = resultRoot.Text;
```

**类型:** `string`

## 完整示例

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
            // 创建监听器
            mOCRListener = new MOCRListener(this);
            mStatuListener = new MStatuListener(this);

            // 绑定服务
            UOCRManager.Instance.BindService(GetAndroidContext(), mStatuListener);
#endif
        }

        // 识别按钮点击事件
        private void OnRecognizeClicked(object sender, EventArgs e)
        {
            // 获取图片路径
            string path = InputEntry.Text;
            
#if ANDROID
            // 检查服务状态
            if (!UOCRManager.Instance.InitStatus)
            {
                ShowInfo("服务未初始化，请稍后重试");
                UOCRManager.Instance.BindService(GetAndroidContext(), mStatuListener);
                return;
            }
            
            // 执行识别
            UOCRManager.Instance.RecognizePath(path);
            ShowInfo("正在识别...");
#endif
        }

        // 服务绑定状态回调
        public void OnBindStatus(bool isBind)
        {
            ShowInfo($"服务绑定状态: {isBind}");
            
            if (isBind)
            {
#if ANDROID
                // 注册OCR回调
                UOCRManager.Instance.RegisterCallback(mOCRListener);
                
                // 初始化授权
                UOCRManager.Instance.InitAuth();
#endif
            }
        }

        // 显示信息到UI
        private void ShowInfo(string info)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                InfoTv.Text = info;
            });
        }

#if ANDROID
        // 状态监听器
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

        // OCR监听器
        class MOCRListener : OCRListener
        {
            MainPage mainPage = null;

            public MOCRListener(MainPage mainPage)
            {
                this.mainPage = mainPage;
            }

            // 授权结果
            public override void AuthRes(int code, string msg)
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    if (code == 0)
                    {
                        mainPage?.ShowInfo($"授权成功: {msg}");
                    }
                    else
                    {
                        mainPage?.ShowInfo($"授权失败 code:{code}, msg:{msg}");
                    }
                });
            }

            // 识别结果
            public override void OnRecognize(ResultRoot resultRoot)
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    if (resultRoot != null && !string.IsNullOrEmpty(resultRoot.Text))
                    {
                        mainPage?.ShowInfo($"识别结果: {resultRoot.Text}");
                    }
                    else
                    {
                        mainPage?.ShowInfo("未识别到文本");
                    }
                });
            }
        }

        // 获取Android Context
        private Context GetAndroidContext()
        {
            return Application.Context;
        }
#endif

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            
#if ANDROID
            // 解绑服务
            UOCRManager.Instance.UnbindService();
#endif
        }
    }
}
```

## XAML界面示例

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
                Placeholder="输入图片路径，如: /storage/emulated/0/DCIM/test.jpg"
                FontSize="14" />

            <Button 
                Text="开始识别"
                Clicked="OnRecognizeClicked"
                HorizontalOptions="Center" />

            <Label 
                x:Name="InfoTv"
                Text="等待识别..."
                FontSize="18"
                HorizontalOptions="Center"
                VerticalOptions="Center" />

        </VerticalStackLayout>
    </ScrollView>

</ContentPage>
```

## 工作流程

```
1. 绑定服务
   UOCRManager.Instance.BindService()
           ↓
   StatusListener.BindStatus(true)
           ↓
2. 注册回调
   UOCRManager.Instance.RegisterCallback()
           ↓
3. 初始化授权
   UOCRManager.Instance.InitAuth()
           ↓
   OCRListener.AuthRes(code, msg)
           ↓
4. 执行识别
   UOCRManager.Instance.RecognizePath(path)
           ↓
   OCRListener.OnRecognize(resultRoot)
           ↓
5. 获取结果
   resultRoot.Text
```

## 注意事项

1. **服务绑定**:
   - 必须在使用OCR功能前调用`BindService()`
   - 绑定是异步操作，通过`BindStatus()`回调通知结果
   - 绑定失败时需要重新绑定

2. **初始化顺序**:
   ```csharp
   // 正确的顺序:
   BindService()           // 1. 绑定服务
     -> BindStatus(true)   // 2. 等待绑定成功
     -> RegisterCallback() // 3. 注册回调
     -> InitAuth()         // 4. 初始化授权
     -> RecognizePath()    // 5. 执行识别
   ```

3. **状态检查**:
   - 执行识别前必须检查`InitStatus`
   - 如果`InitStatus`为`false`，需要重新绑定服务

4. **线程安全**:
   - 所有监听器回调可能在后台线程执行
   - 更新UI时必须使用`MainThread.BeginInvokeOnMainThread()`

5. **资源释放**:
   - 页面销毁时调用`UnbindService()`释放资源
   - 在`OnDisappearing()`中解绑服务

6. **图片路径**:
   - 必须提供完整的文件系统路径
   - 确保应用有读取该路径的权限
   - 支持的格式: JPG, PNG等常见图片格式

7. **授权验证**:
   - `InitAuth()`必须在服务绑定成功后调用
   - 授权失败时无法使用识别功能
   - 授权结果通过`AuthRes()`回调返回

8. **错误处理**:
   - 检查`InitStatus`防止未初始化调用
   - 处理`AuthRes()`中的错误码
   - 验证`resultRoot`和`resultRoot.Text`是否为null

## 权限配置

在`AndroidManifest.xml`中添加必要权限：

```xml
<uses-permission android:name="android.permission.READ_EXTERNAL_STORAGE" />
<uses-permission android:name="android.permission.WRITE_EXTERNAL_STORAGE" />
```

对于Android 13+，还需要请求运行时权限：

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

## 优化建议

### 1. 异步处理

```csharp
private async void OnRecognizeClicked(object sender, EventArgs e)
{
    // 检查权限
    if (!await CheckStoragePermission())
    {
        ShowInfo("需要存储权限");
        return;
    }
    
    // 执行识别
    await Task.Run(() =>
    {
#if ANDROID
        UOCRManager.Instance.RecognizePath(InputEntry.Text);
#endif
    });
}
```

### 2. 错误处理增强

```csharp
public override void OnRecognize(ResultRoot resultRoot)
{
    MainThread.BeginInvokeOnMainThread(() =>
    {
        try
        {
            if (resultRoot == null)
            {
                mainPage?.ShowInfo("识别失败: 结果为空");
                return;
            }
            
            if (string.IsNullOrEmpty(resultRoot.Text))
            {
                mainPage?.ShowInfo("未识别到文本内容");
                return;
            }
            
            mainPage?.ShowInfo($"识别成功:\n{resultRoot.Text}");
        }
        catch (Exception ex)
        {
            mainPage?.ShowInfo($"处理结果出错: {ex.Message}");
        }
    });
}
```

### 3. 路径验证

```csharp
private bool ValidateImagePath(string path)
{
    if (string.IsNullOrWhiteSpace(path))
    {
        ShowInfo("请输入图片路径");
        return false;
    }
    
    if (!File.Exists(path))
    {
        ShowInfo("图片文件不存在");
        return false;
    }
    
    string ext = Path.GetExtension(path).ToLower();
    if (ext != ".jpg" && ext != ".png" && ext != ".jpeg")
    {
        ShowInfo("不支持的图片格式");
        return false;
    }
    
    return true;
}
```

## 故障排查

### 服务绑定失败
- 确认设备是否支持OCR功能
- 检查UOCR服务是否已安装
- 查看logcat日志获取详细错误

### 授权失败
- 检查设备授权状态
- 联系UROVO获取授权
- 确认授权未过期

### 识别失败
- 验证图片路径是否正确
- 确认应用有读取权限
- 检查图片格式是否支持
- 确保图片质量清晰

### InitStatus为false
- 检查服务是否绑定成功
- 确认InitAuth()已调用
- 等待授权完成后再执行识别

## 版本要求

- **.NET**: 8.0+
- **.NET MAUI**: 8.0+
- **Android SDK**: API 21+ (Android 5.0+)
- **依赖库**: Com.Uocr.UOCRManager

## 技术支持

如需技术支持,请联系UROVO技术支持团队。

## License

Copyright © UROVO Technology Co., Ltd.
