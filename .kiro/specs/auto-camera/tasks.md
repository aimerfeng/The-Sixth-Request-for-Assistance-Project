# Implementation Plan: Auto Camera

## Overview

使用 Blazor WebAssembly (.NET 8) 实现自动拍照 Web 应用。按照模块化方式逐步构建，确保每个步骤都可验证。

## Tasks

- [x] 1. 项目初始化
  - 创建 Blazor WebAssembly 项目
  - 配置项目结构（Services, Components, Interop 文件夹）
  - 添加必要的 NuGet 包（FsCheck.Xunit, bUnit）
  - _Requirements: 6.1_

- [x] 2. JavaScript 互操作层
  - [x] 2.1 创建 wwwroot/js/camera.js
    - 实现 `requestPermission()` - 请求相机权限
    - 实现 `startStream(videoElement, useFrontCamera)` - 启动视频流
    - 实现 `stopStream()` - 停止视频流
    - 实现 `captureFrame(videoElement)` - 捕获当前帧为 base64
    - 实现 `downloadImage(base64, filename)` - 下载图片
    - _Requirements: 1.1, 1.2, 2.2_
  - [x] 2.2 创建 CameraInterop.cs
    - 实现 IJSRuntime 包装类
    - 封装所有 JS 调用为 C# 异步方法
    - _Requirements: 1.1, 1.2, 2.2_

- [x] 3. 核心 C# 服务
  - [x] 3.1 实现 PhotoService
    - 实现 IPhotoService 接口
    - 照片添加、删除、选择逻辑
    - 事件通知机制
    - _Requirements: 2.3, 4.1, 4.4_
  - [ ]* 3.2 PhotoService 属性测试
    - **Property 1: Photo Gallery Consistency**
    - **Property 5: Delete Removes Photo**
    - **Validates: Requirements 2.3, 4.1, 4.4**
  - [x] 3.3 实现 TimerService
    - 实现 ITimerService 接口
    - 间隔验证（1-60秒）
    - 倒计时逻辑
    - _Requirements: 3.1, 3.2, 3.3, 3.4_
  - [ ]* 3.4 TimerService 属性测试
    - **Property 2: Auto-Capture Interval Bounds**
    - **Property 3: Auto-Capture Timing**
    - **Property 4: Countdown Consistency**
    - **Validates: Requirements 3.1, 3.2, 3.3**
  - [x] 3.5 实现 CameraService
    - 实现 ICameraService 接口
    - 相机状态管理
    - 调用 CameraInterop 进行实际操作
    - _Requirements: 1.1, 1.2, 1.3, 1.4, 2.2_

- [x] 4. Checkpoint - 核心服务完成
  - 确保所有测试通过，如有问题请询问用户

- [x] 5. Blazor 组件
  - [x] 5.1 创建 PhotoCapture.razor
    - 视频预览区域
    - 拍照按钮
    - 相机切换按钮
    - 自动拍照控制面板
    - _Requirements: 1.2, 1.4, 2.1, 3.5_
  - [x] 5.2 创建 AutoTimer.razor
    - 间隔设置滑块/输入框
    - 开始/停止按钮
    - 倒计时显示
    - _Requirements: 3.1, 3.3, 3.5_
  - [x] 5.3 创建 PhotoGallery.razor
    - 缩略图网格
    - 全屏查看模态框
    - 下载和删除按钮
    - _Requirements: 4.1, 4.2, 4.3, 4.4_

- [x] 6. 主页面集成
  - [x] 6.1 更新 MainLayout.razor
    - 响应式布局
    - 移动端适配
    - _Requirements: 5.1, 5.2_
  - [x] 6.2 更新 Index.razor
    - 集成所有组件
    - 键盘快捷键支持
    - _Requirements: 5.3_

- [x] 7. Checkpoint - 功能完成
  - 确保所有测试通过，如有问题请询问用户

- [x] 8. 部署配置
  - [x] 8.1 创建 Vercel 配置
    - 创建 vercel.json
    - 配置静态文件路由
    - _Requirements: 6.2_
  - [x] 8.2 创建 GitHub Actions 工作流
    - 创建 .github/workflows/deploy.yml
    - 配置自动构建和部署
    - _Requirements: 6.3_
  - [x] 8.3 创建 README.md
    - 项目介绍
    - **核心 C# 代码展示**
    - 部署说明
    - 使用说明
    - _Requirements: 6.1, 6.2, 6.3_

- [ ] 9. Final Checkpoint
  - 确保所有测试通过，如有问题请询问用户

## Notes

- 标记 `*` 的任务为可选任务，可跳过以加快 MVP 开发
- 每个任务都引用了具体的需求编号以便追溯
- 检查点确保增量验证
- 属性测试验证通用正确性属性
- 单元测试验证具体示例和边界情况
