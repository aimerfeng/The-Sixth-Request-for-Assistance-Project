# Requirements Document

## Introduction

本项目是一个基于 Blazor WebAssembly 的自动拍照 Web 应用。用户可以通过手机浏览器访问该应用，授权相机权限后，实现定时自动拍照功能。应用将编译为静态文件，可部署到 GitHub Pages 或 Vercel。

## Glossary

- **Camera_Service**: 负责与浏览器相机 API 交互的服务组件
- **Photo_Capture_Component**: 负责显示相机预览和拍照的 UI 组件
- **Auto_Capture_Timer**: 控制自动拍照间隔的定时器组件
- **Photo_Gallery**: 存储和显示已拍摄照片的组件
- **JS_Interop**: Blazor 与 JavaScript 互操作的桥接层

## Requirements

### Requirement 1: 相机访问与预览

**User Story:** As a user, I want to access my phone's camera through the web browser, so that I can see a live preview of what the camera sees.

#### Acceptance Criteria

1. WHEN the user opens the application THEN THE Camera_Service SHALL request camera permission from the browser
2. WHEN the user grants camera permission THEN THE Photo_Capture_Component SHALL display a live video preview from the camera
3. IF the user denies camera permission THEN THE Camera_Service SHALL display a clear error message explaining how to enable camera access
4. WHEN the camera is active THEN THE Photo_Capture_Component SHALL allow the user to switch between front and rear cameras (if available)

### Requirement 2: 手动拍照

**User Story:** As a user, I want to manually capture a photo, so that I can take pictures at specific moments.

#### Acceptance Criteria

1. WHEN the camera preview is active THEN THE Photo_Capture_Component SHALL display a capture button
2. WHEN the user clicks the capture button THEN THE Camera_Service SHALL capture the current frame as an image
3. WHEN a photo is captured THEN THE Photo_Gallery SHALL add the photo to the gallery immediately
4. WHEN a photo is captured THEN THE Camera_Service SHALL provide visual feedback (flash effect or sound)

### Requirement 3: 自动拍照

**User Story:** As a user, I want to set up automatic photo capture at regular intervals, so that I can take hands-free photos.

#### Acceptance Criteria

1. WHEN the camera is active THEN THE Auto_Capture_Timer SHALL allow the user to set a capture interval (1-60 seconds)
2. WHEN the user starts auto-capture mode THEN THE Auto_Capture_Timer SHALL capture photos at the specified interval
3. WHILE auto-capture is active THEN THE Photo_Capture_Component SHALL display a countdown timer to the next capture
4. WHEN the user stops auto-capture mode THEN THE Auto_Capture_Timer SHALL immediately stop capturing photos
5. WHEN auto-capture is active THEN THE Photo_Capture_Component SHALL display a clear indicator showing auto-capture is running

### Requirement 4: 照片管理

**User Story:** As a user, I want to view and manage my captured photos, so that I can review and download them.

#### Acceptance Criteria

1. WHEN photos are captured THEN THE Photo_Gallery SHALL display thumbnails of all captured photos
2. WHEN the user clicks a thumbnail THEN THE Photo_Gallery SHALL display the full-size photo
3. WHEN viewing a photo THEN THE Photo_Gallery SHALL allow the user to download the photo to their device
4. WHEN viewing a photo THEN THE Photo_Gallery SHALL allow the user to delete the photo from the gallery
5. WHEN the application is closed THEN THE Photo_Gallery SHALL clear all photos (no persistent storage required)

### Requirement 5: 响应式设计

**User Story:** As a user, I want the application to work well on both mobile and desktop browsers, so that I can use it on any device.

#### Acceptance Criteria

1. THE Photo_Capture_Component SHALL adapt its layout to different screen sizes
2. WHEN viewed on mobile THEN THE Photo_Capture_Component SHALL use touch-friendly button sizes
3. WHEN viewed on desktop THEN THE Photo_Capture_Component SHALL support keyboard shortcuts for capture

### Requirement 6: 部署配置

**User Story:** As a developer, I want the application to be deployable to Vercel and GitHub Pages, so that I can host it for free.

#### Acceptance Criteria

1. THE application SHALL compile to static files suitable for static hosting
2. THE application SHALL include proper configuration files for Vercel deployment
3. THE application SHALL include GitHub Actions workflow for automated deployment
