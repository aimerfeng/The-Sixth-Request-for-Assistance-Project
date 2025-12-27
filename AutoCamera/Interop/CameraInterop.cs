using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace AutoCamera.Services;

/// <summary>
/// JavaScript interop wrapper for browser camera API access.
/// Encapsulates all JS calls as C# async methods.
/// </summary>
public class CameraInterop : ICameraInterop
{
    private readonly IJSRuntime _jsRuntime;

    public CameraInterop(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime ?? throw new ArgumentNullException(nameof(jsRuntime));
    }

    /// <summary>
    /// Request camera permission from the browser.
    /// </summary>
    /// <returns>True if permission granted, false otherwise.</returns>
    public async Task<bool> RequestCameraPermissionAsync()
    {
        try
        {
            return await _jsRuntime.InvokeAsync<bool>("cameraInterop.requestPermission");
        }
        catch (JSException)
        {
            return false;
        }
    }

    /// <summary>
    /// Start video stream and attach to video element.
    /// </summary>
    /// <param name="video">Video element reference from Blazor component.</param>
    /// <param name="useFrontCamera">True for front camera, false for rear camera.</param>
    /// <returns>True if stream started successfully, false otherwise.</returns>
    public async Task<bool> StartVideoStreamAsync(ElementReference video, bool useFrontCamera)
    {
        try
        {
            return await _jsRuntime.InvokeAsync<bool>("cameraInterop.startStream", video, useFrontCamera);
        }
        catch (JSException)
        {
            return false;
        }
    }

    /// <summary>
    /// Stop the current video stream and release camera.
    /// </summary>
    public async Task StopVideoStreamAsync()
    {
        try
        {
            await _jsRuntime.InvokeVoidAsync("cameraInterop.stopStream");
        }
        catch (JSException)
        {
            // Silently handle - stream may already be stopped
        }
    }

    /// <summary>
    /// Capture current video frame as base64 PNG.
    /// </summary>
    /// <param name="video">Video element with active stream.</param>
    /// <returns>Base64 encoded image data (without data URL prefix), or null on failure.</returns>
    public async Task<string?> CaptureFrameAsync(ElementReference video)
    {
        try
        {
            return await _jsRuntime.InvokeAsync<string?>("cameraInterop.captureFrame", video);
        }
        catch (JSException)
        {
            return null;
        }
    }

    /// <summary>
    /// Download image to user's device.
    /// </summary>
    /// <param name="base64Data">Base64 encoded image data (without data URL prefix).</param>
    /// <param name="filename">Desired filename for download.</param>
    /// <returns>True if download initiated successfully, false otherwise.</returns>
    public async Task<bool> DownloadImageAsync(string base64Data, string filename)
    {
        try
        {
            return await _jsRuntime.InvokeAsync<bool>("cameraInterop.downloadImage", base64Data, filename);
        }
        catch (JSException)
        {
            return false;
        }
    }
}
