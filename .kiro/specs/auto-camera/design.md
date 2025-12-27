# Design Document: Auto Camera

## Overview

本项目使用 Blazor WebAssembly 构建一个自动拍照 Web 应用。核心架构采用 C# 编写所有业务逻辑，通过 JavaScript 互操作（JS Interop）调用浏览器的 MediaDevices API 访问相机。应用编译为 WebAssembly，可部署为静态文件到 Vercel 或 GitHub Pages。

### 技术栈
- **框架**: Blazor WebAssembly (.NET 8)
- **语言**: C# (核心逻辑), JavaScript (浏览器 API 桥接)
- **部署**: Vercel / GitHub Pages
- **测试**: xUnit + bUnit

## Architecture

```mermaid
graph TB
    subgraph "Blazor WebAssembly App"
        subgraph "C# Components"
            PC[PhotoCapture.razor<br/>拍照组件]
            PG[PhotoGallery.razor<br/>照片画廊]
            AT[AutoTimer.razor<br/>自动定时器]
        end
        
        subgraph "C# Services"
            CS[CameraService.cs<br/>相机服务]
            PS[PhotoService.cs<br/>照片管理服务]
            TS[TimerService.cs<br/>定时器服务]
        end
        
        subgraph "JS Interop"
            JI[CameraInterop.cs<br/>JS 互操作]
        end
    end
    
    subgraph "JavaScript Bridge"
        JS[camera.js<br/>浏览器 API 调用]
    end
    
    subgraph "Browser APIs"
        MD[MediaDevices API]
        CA[Canvas API]
    end
    
    PC --> CS
    PC --> AT
    PG --> PS
    AT --> TS
    CS --> JI
    JI --> JS
    JS --> MD
    JS --> CA
```

## Components and Interfaces

### 1. CameraService (核心 C# 服务)

```csharp
public interface ICameraService
{
    // 相机状态
    bool IsActive { get; }
    bool HasPermission { get; }
    string? ErrorMessage { get; }
    CameraFacing CurrentFacing { get; }
    
    // 事件
    event Action<CameraState>? OnStateChanged;
    event Action<string>? OnPhotoCaptured;
    
    // 操作
    Task<bool> RequestPermissionAsync();
    Task StartPreviewAsync(ElementReference videoElement);
    Task StopPreviewAsync();
    Task<string?> CapturePhotoAsync();
    Task SwitchCameraAsync();
}

public enum CameraFacing { Front, Rear }
public enum CameraState { Inactive, Requesting, Active, Error }
```

### 2. PhotoService (照片管理服务)

```csharp
public interface IPhotoService
{
    // 照片集合
    IReadOnlyList<CapturedPhoto> Photos { get; }
    CapturedPhoto? SelectedPhoto { get; }
    
    // 事件
    event Action? OnPhotosChanged;
    
    // 操作
    void AddPhoto(string base64Data);
    void SelectPhoto(Guid id);
    void DeletePhoto(Guid id);
    void ClearAll();
    Task DownloadPhotoAsync(Guid id);
}

public record CapturedPhoto(
    Guid Id,
    string Base64Data,
    DateTime CapturedAt
);
```

### 3. TimerService (自动拍照定时器)

```csharp
public interface ITimerService
{
    // 状态
    bool IsRunning { get; }
    int IntervalSeconds { get; }
    int RemainingSeconds { get; }
    
    // 事件
    event Action? OnTick;
    event Action? OnCaptureTrigger;
    
    // 操作
    void SetInterval(int seconds);
    void Start();
    void Stop();
}
```

### 4. CameraInterop (JS 互操作桥接)

```csharp
public class CameraInterop : ICameraInterop
{
    private readonly IJSRuntime _jsRuntime;
    
    public async Task<bool> RequestCameraPermissionAsync()
        => await _jsRuntime.InvokeAsync<bool>("cameraInterop.requestPermission");
    
    public async Task StartVideoStreamAsync(ElementReference video, bool useFrontCamera)
        => await _jsRuntime.InvokeVoidAsync("cameraInterop.startStream", video, useFrontCamera);
    
    public async Task StopVideoStreamAsync()
        => await _jsRuntime.InvokeVoidAsync("cameraInterop.stopStream");
    
    public async Task<string> CaptureFrameAsync(ElementReference video)
        => await _jsRuntime.InvokeAsync<string>("cameraInterop.captureFrame", video);
}
```

## Data Models

```csharp
// 相机状态模型
public class CameraState
{
    public bool IsActive { get; set; }
    public bool HasPermission { get; set; }
    public CameraFacing Facing { get; set; }
    public string? ErrorMessage { get; set; }
}

// 照片模型
public record CapturedPhoto
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Base64Data { get; init; } = string.Empty;
    public DateTime CapturedAt { get; init; } = DateTime.Now;
    
    public string DataUrl => $"data:image/png;base64,{Base64Data}";
}

// 自动拍照配置
public class AutoCaptureConfig
{
    public int IntervalSeconds { get; set; } = 5;
    public const int MinInterval = 1;
    public const int MaxInterval = 60;
    
    public bool IsValid => IntervalSeconds >= MinInterval && IntervalSeconds <= MaxInterval;
}
```

## Correctness Properties

*A property is a characteristic or behavior that should hold true across all valid executions of a system—essentially, a formal statement about what the system should do. Properties serve as the bridge between human-readable specifications and machine-verifiable correctness guarantees.*

### Property 1: Photo Gallery Consistency
*For any* sequence of photo captures, the Photo_Gallery SHALL contain exactly the photos that were captured and not deleted.
**Validates: Requirements 2.3, 4.1**

### Property 2: Auto-Capture Interval Bounds
*For any* interval value set by the user, the Auto_Capture_Timer SHALL constrain it to be between 1 and 60 seconds inclusive.
**Validates: Requirements 3.1**

### Property 3: Auto-Capture Timing
*For any* auto-capture session with interval N seconds, the number of photos captured after T seconds SHALL be approximately T/N (within timing tolerance).
**Validates: Requirements 3.2**

### Property 4: Countdown Consistency
*For any* active auto-capture session, the countdown value SHALL decrease by 1 each second and reset to the interval after each capture.
**Validates: Requirements 3.3**

### Property 5: Delete Removes Photo
*For any* photo in the gallery, deleting it SHALL result in the gallery no longer containing that photo.
**Validates: Requirements 4.4**

## Error Handling

| 场景 | 错误处理 |
|------|----------|
| 用户拒绝相机权限 | 显示友好提示，说明如何在浏览器设置中启用权限 |
| 浏览器不支持 MediaDevices API | 显示提示建议使用现代浏览器 |
| 相机被其他应用占用 | 显示提示请关闭其他使用相机的应用 |
| 切换相机失败（设备只有一个相机） | 静默处理，隐藏切换按钮 |
| 拍照失败 | 显示短暂错误提示，不中断自动拍照流程 |

## Testing Strategy

### 单元测试 (xUnit)
- 测试 `PhotoService` 的添加、删除、选择逻辑
- 测试 `TimerService` 的间隔验证和状态管理
- 测试 `AutoCaptureConfig` 的边界值验证

### 组件测试 (bUnit)
- 测试 Blazor 组件的渲染和交互
- 模拟 JS Interop 调用

### 属性测试 (FsCheck)
- 使用 FsCheck 进行属性测试
- 每个属性测试运行至少 100 次迭代
- 测试标签格式: **Feature: auto-camera, Property N: [property description]**

### JavaScript 测试
- 手动测试浏览器 API 集成
- 跨浏览器兼容性测试（Chrome, Safari, Firefox）
