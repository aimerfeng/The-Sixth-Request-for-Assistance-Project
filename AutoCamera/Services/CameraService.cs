using Microsoft.AspNetCore.Components;

namespace AutoCamera.Services;

public class CameraService : ICameraService
{
    private readonly ICameraInterop _cameraInterop;
    private ElementReference _videoElement;
    
    public bool IsActive { get; private set; }
    public bool HasPermission { get; private set; }
    public string? ErrorMessage { get; private set; }
    public CameraFacing CurrentFacing { get; private set; } = CameraFacing.Rear;
    
    public event Action<CameraState>? OnStateChanged;
    public event Action<string>? OnPhotoCaptured;
    
    public CameraService(ICameraInterop cameraInterop)
    {
        _cameraInterop = cameraInterop;
    }
    
    public async Task<bool> RequestPermissionAsync()
    {
        OnStateChanged?.Invoke(CameraState.Requesting);
        try
        {
            HasPermission = await _cameraInterop.RequestCameraPermissionAsync();
            OnStateChanged?.Invoke(HasPermission ? CameraState.Inactive : CameraState.Error);
            if (!HasPermission)
            {
                ErrorMessage = "Camera permission denied. Please enable camera access in your browser settings.";
            }
            return HasPermission;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to request camera permission: {ex.Message}";
            OnStateChanged?.Invoke(CameraState.Error);
            return false;
        }
    }
    
    public async Task StartPreviewAsync(ElementReference videoElement)
    {
        _videoElement = videoElement;
        try
        {
            await _cameraInterop.StartVideoStreamAsync(videoElement, CurrentFacing == CameraFacing.Front);
            IsActive = true;
            ErrorMessage = null;
            OnStateChanged?.Invoke(CameraState.Active);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to start camera: {ex.Message}";
            OnStateChanged?.Invoke(CameraState.Error);
        }
    }
    
    public async Task StopPreviewAsync()
    {
        try
        {
            await _cameraInterop.StopVideoStreamAsync();
            IsActive = false;
            OnStateChanged?.Invoke(CameraState.Inactive);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to stop camera: {ex.Message}";
        }
    }
    
    public async Task<string?> CapturePhotoAsync()
    {
        if (!IsActive) return null;
        
        try
        {
            var base64 = await _cameraInterop.CaptureFrameAsync(_videoElement);
            if (base64 != null)
            {
                OnPhotoCaptured?.Invoke(base64);
            }
            return base64;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to capture photo: {ex.Message}";
            return null;
        }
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
