// Camera Interop - JavaScript bridge for browser MediaDevices API
// Provides camera access, video streaming, and photo capture functionality

window.cameraInterop = {
    // Store the current media stream for cleanup
    _currentStream: null,

    // Request camera permission from the browser
    // Returns: true if permission granted, false otherwise
    requestPermission: async function () {
        try {
            const stream = await navigator.mediaDevices.getUserMedia({ video: true });
            // Stop the stream immediately - we just needed to check permission
            stream.getTracks().forEach(track => track.stop());
            return true;
        } catch (error) {
            console.error('Camera permission denied:', error);
            return false;
        }
    },

    // Start video stream and attach to video element
    // videoElement: HTMLVideoElement reference from Blazor
    // useFrontCamera: boolean - true for front camera, false for rear
    startStream: async function (videoElement, useFrontCamera) {
        try {
            // Stop any existing stream first
            this.stopStream();

            const facingMode = useFrontCamera ? 'user' : 'environment';
            const constraints = {
                video: {
                    facingMode: facingMode,
                    width: { ideal: 1920 },
                    height: { ideal: 1080 }
                },
                audio: false
            };

            this._currentStream = await navigator.mediaDevices.getUserMedia(constraints);
            videoElement.srcObject = this._currentStream;
            await videoElement.play();
            return true;
        } catch (error) {
            console.error('Failed to start camera stream:', error);
            return false;
        }
    },

    // Stop the current video stream and release camera
    stopStream: function () {
        if (this._currentStream) {
            this._currentStream.getTracks().forEach(track => track.stop());
            this._currentStream = null;
        }
    },

    // Capture current video frame as base64 PNG
    // videoElement: HTMLVideoElement with active stream
    // Returns: base64 encoded image data (without data URL prefix)
    captureFrame: function (videoElement) {
        try {
            if (!videoElement || !videoElement.videoWidth) {
                console.error('Video element not ready for capture');
                return null;
            }

            // Create canvas with video dimensions
            const canvas = document.createElement('canvas');
            canvas.width = videoElement.videoWidth;
            canvas.height = videoElement.videoHeight;

            // Draw current video frame to canvas
            const ctx = canvas.getContext('2d');
            ctx.drawImage(videoElement, 0, 0, canvas.width, canvas.height);

            // Convert to base64 PNG (remove the data URL prefix)
            const dataUrl = canvas.toDataURL('image/png');
            const base64Data = dataUrl.replace(/^data:image\/png;base64,/, '');

            return base64Data;
        } catch (error) {
            console.error('Failed to capture frame:', error);
            return null;
        }
    },

    // Download image to user's device
    // base64Data: base64 encoded image data (without data URL prefix)
    // filename: desired filename for download
    downloadImage: function (base64Data, filename) {
        try {
            // Create data URL from base64
            const dataUrl = 'data:image/png;base64,' + base64Data;

            // Create temporary link element for download
            const link = document.createElement('a');
            link.href = dataUrl;
            link.download = filename || 'photo.png';

            // Trigger download
            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);

            return true;
        } catch (error) {
            console.error('Failed to download image:', error);
            return false;
        }
    }
};
