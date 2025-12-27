using Microsoft.AspNetCore.Components;

namespace AutoCamera.Services;

public interface ICameraService
{
    bool IsActive { get; }
    bool HasPermission { get; }
    string? ErrorMessage { get; }
    CameraFacing CurrentFacing { get; }
    
    event Action<CameraState>? OnStateChanged;
    event Action<string>? OnPhotoCaptured;
    
    Task<bool> RequestPermissionAsync();
    Task StartPreviewAsync(ElementReference videoElement);
    Task StopPreviewAsync();
    Task<string?> CapturePhotoAsync();
    Task SwitchCameraAsync();
}

public enum CameraFacing { Front, Rear }

public enum CameraState { Inactive, Requesting, Active, Error }
