using Microsoft.AspNetCore.Components;

namespace AutoCamera.Services;

/// <summary>
/// Interface for JavaScript interop with browser camera APIs.
/// </summary>
public interface ICameraInterop
{
    /// <summary>
    /// Request camera permission from the browser.
    /// </summary>
    /// <returns>True if permission granted, false otherwise.</returns>
    Task<bool> RequestCameraPermissionAsync();

    /// <summary>
    /// Start video stream and attach to video element.
    /// </summary>
    /// <param name="video">Video element reference from Blazor component.</param>
    /// <param name="useFrontCamera">True for front camera, false for rear camera.</param>
    /// <returns>True if stream started successfully, false otherwise.</returns>
    Task<bool> StartVideoStreamAsync(ElementReference video, bool useFrontCamera);

    /// <summary>
    /// Stop the current video stream and release camera.
    /// </summary>
    Task StopVideoStreamAsync();

    /// <summary>
    /// Capture current video frame as base64 PNG.
    /// </summary>
    /// <param name="video">Video element with active stream.</param>
    /// <returns>Base64 encoded image data (without data URL prefix), or null on failure.</returns>
    Task<string?> CaptureFrameAsync(ElementReference video);

    /// <summary>
    /// Download image to user's device.
    /// </summary>
    /// <param name="base64Data">Base64 encoded image data (without data URL prefix).</param>
    /// <param name="filename">Desired filename for download.</param>
    /// <returns>True if download initiated successfully, false otherwise.</returns>
    Task<bool> DownloadImageAsync(string base64Data, string filename);
}
