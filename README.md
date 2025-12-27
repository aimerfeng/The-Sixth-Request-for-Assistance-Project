# AutoCamera 📸

一个基于 Blazor WebAssembly 的自动拍照 Web 应用。支持手动拍照、定时自动拍照、照片管理等功能。

## ✨ 功能特性

- 🎥 **相机预览** - 实时显示相机画面，支持前后摄像头切换
- 📷 **手动拍照** - 一键拍照，即时保存
- ⏱️ **自动拍照** - 设置 1-60 秒间隔，自动定时拍照
- 🖼️ **照片管理** - 查看、下载、删除已拍摄的照片
- 📱 **响应式设计** - 完美适配手机和桌面浏览器
- ⌨️ **键盘快捷键** - 桌面端支持空格键拍照

## 🛠️ 技术栈

- **框架**: Blazor WebAssembly (.NET 8)
- **语言**: C# + JavaScript
- **部署**: Vercel / GitHub Pages
- **测试**: xUnit + bUnit + FsCheck

## 🏗️ 项目架构

```
AutoCamera/
├── Components/          # Blazor 组件
│   ├── PhotoCapture.razor    # 拍照组件
│   ├── AutoTimer.razor       # 自动定时器组件
│   └── PhotoGallery.razor    # 照片画廊组件
├── Services/            # C# 服务层
│   ├── CameraService.cs      # 相机服务
│   ├── PhotoService.cs       # 照片管理服务
│   └── TimerService.cs       # 定时器服务
├── Interop/             # JS 互操作
│   └── CameraInterop.cs      # JavaScript 桥接
└── wwwroot/
    └── js/camera.js     # 浏览器 API 调用
```

## 💻 核心代码展示

### CameraService - 相机服务

```csharp
public class CameraService : ICameraService
{
    private readonly ICameraInterop _cameraInterop;
    
    public bool IsActive { get; private set; }
    public bool HasPermission { get; private set; }
    public CameraFacing CurrentFacing { get; private set; } = CameraFacing.Rear;
    
    public event Action<CameraState>? OnStateChanged;
    public event Action<string>? OnPhotoCaptured;
    
    public async Task<bool> RequestPermissionAsync()
    {
        OnStateChanged?.Invoke(CameraState.Requesting);
        HasPermission = await _cameraInterop.RequestCameraPermissionAsync();
        OnStateChanged?.Invoke(HasPermission ? CameraState.Inactive : CameraState.Error);
        return HasPermission;
    }
    
    public async Task<string?> CapturePhotoAsync()
    {
        if (!IsActive) return null;
        var base64 = await _cameraInterop.CaptureFrameAsync(_videoElement);
        OnPhotoCaptured?.Invoke(base64);
        return base64;
    }
    
    public async Task SwitchCameraAsync()
    {
        CurrentFacing = CurrentFacing == CameraFacing.Front ? CameraFacing.Rear : CameraFacing.Front;
        if (IsActive)
        {
            await StopPreviewAsync();
            await StartPreviewAsync(_videoElement);
        }
    }
}
```

### TimerService - 自动拍照定时器

```csharp
public class TimerService : ITimerService
{
    public bool IsRunning { get; private set; }
    public int IntervalSeconds { get; private set; } = 5;
    public int RemainingSeconds { get; private set; }
    
    public const int MinInterval = 1;
    public const int MaxInterval = 60;
    
    public event Action? OnTick;
    public event Action? OnCaptureTrigger;
    
    public void SetInterval(int seconds)
    {
        // 确保间隔在有效范围内 (1-60秒)
        IntervalSeconds = Math.Clamp(seconds, MinInterval, MaxInterval);
    }
    
    public void Start()
    {
        if (IsRunning) return;
        IsRunning = true;
        RemainingSeconds = IntervalSeconds;
        
        _timer = new System.Timers.Timer(1000);
        _timer.Elapsed += (s, e) =>
        {
            RemainingSeconds--;
            OnTick?.Invoke();
            
            if (RemainingSeconds <= 0)
            {
                OnCaptureTrigger?.Invoke();
                RemainingSeconds = IntervalSeconds;
            }
        };
        _timer.Start();
    }
}
```

### PhotoService - 照片管理服务

```csharp
public class PhotoService : IPhotoService
{
    private readonly List<CapturedPhoto> _photos = new();
    
    public IReadOnlyList<CapturedPhoto> Photos => _photos.AsReadOnly();
    public CapturedPhoto? SelectedPhoto { get; private set; }
    
    public event Action? OnPhotosChanged;
    
    public void AddPhoto(string base64Data)
    {
        var photo = new CapturedPhoto
        {
            Id = Guid.NewGuid(),
            Base64Data = base64Data,
            CapturedAt = DateTime.Now
        };
        _photos.Add(photo);
        OnPhotosChanged?.Invoke();
    }
    
    public void DeletePhoto(Guid id)
    {
        var photo = _photos.FirstOrDefault(p => p.Id == id);
        if (photo != null)
        {
            _photos.Remove(photo);
            OnPhotosChanged?.Invoke();
        }
    }
}
```

## 🚀 部署

### 部署到 Vercel

1. Fork 本仓库
2. 在 [Vercel](https://vercel.com) 导入项目
3. Vercel 会自动检测 `vercel.json` 配置并部署

### 部署到 GitHub Pages

1. Fork 本仓库
2. 在仓库设置中启用 GitHub Pages
3. 选择 "GitHub Actions" 作为部署源
4. 推送代码到 `main` 分支，自动触发部署

## 🔧 本地开发

### 环境要求

- .NET 8 SDK
- 现代浏览器 (Chrome, Firefox, Safari, Edge)

### 运行项目

```bash
# 克隆仓库
git clone https://github.com/your-username/AutoCamera.git
cd AutoCamera

# 还原依赖
dotnet restore

# 运行项目
dotnet run --project AutoCamera
```

访问 `https://localhost:5001` 查看应用。

### 运行测试

```bash
dotnet test
```

## 📖 使用说明

1. **授权相机** - 首次使用时，浏览器会请求相机权限，请点击"允许"
2. **手动拍照** - 点击拍照按钮或按空格键（桌面端）
3. **自动拍照** - 设置间隔时间，点击"开始"按钮
4. **查看照片** - 点击缩略图查看大图
5. **下载照片** - 在大图模式下点击下载按钮
6. **切换相机** - 点击切换按钮在前后摄像头间切换

## 📄 License

MIT License
