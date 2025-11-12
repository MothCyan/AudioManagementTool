# Unity 音频管理工具 - 项目总览

## 📋 项目描述

这是一个为Unity开发的**企业级音频管理系统**，提供完整的音频播放、控制、资源管理功能。系统采用模块化架构，易于集成和扩展。

## ✨ 核心功能

### 🎵 多种音频类型支持
- **背景音乐 (BGM)** - 循环播放的背景音乐
- **音效 (SFX)** - 一次性播放的游戏音效
- **UI音效** - 用户界面交互音效
- **3D音效** - 位置相关的空间音效

### 🔊 音量控制系统
- ✅ 全局主音量控制
- ✅ 背景音乐独立音量
- ✅ 音效独立音量
- ✅ UI音效独立音量
- ✅ 全局静音功能
- ✅ 实时音量变化事件

### ♻️ 高效的资源管理
- 📦 **对象池复用** - 复用AudioSource减少GC
- 💾 **智能缓存** - 避免重复加载
- 📊 **引用计数** - 准确的资源释放
- 📈 **内存监控** - 实时内存使用统计

### 🎛️ 高级功能
- 3D音效支持（位置播放、对象跟随）
- 音频队列播放
- 淡入淡出效果
- 播放速度控制
- 异步预加载
- 完整的统计信息

## 📁 项目结构

```
AudioManagement/
│
├── 📄 README.md                    # 详细API文档
├── 📄 QUICK_START.md              # 快速开始指南
├── 📄 ARCHITECTURE.md             # 架构设计文档
│
├── 📁 Core/
│   └── AudioManager.cs            # 主管理器（单例）
│
├── 📁 Volume/
│   ├── VolumeController.cs        # 音量控制器
│   └── VolumeMixer.cs             # 音量混合器
│
├── 📁 Audio/
│   ├── AudioSourcePool.cs         # 对象池
│   ├── AudioSource3D.cs           # 3D音效包装
│   ├── AudioFactory.cs            # 音频工厂
│   └── AudioPlayController.cs     # 播放控制器
│
├── 📁 Loading/
│   └── AudioLoader.cs             # 音频加载器
│
├── 📁 Resource/
│   └── AudioResourceManager.cs    # 资源管理器
│
├── 📁 Config/
│   └── AudioConfig.cs             # 配置和枚举
│
└── 📁 Examples/
    ├── AudioManagerExample.cs     # 基础使用示例
    └── AudioSystemDemo.cs         # 完整功能演示
```

## 🚀 快速开始

### 1️⃣ 安装

1. 将 `AudioManagement` 文件夹复制到项目的 `Assets/Script/` 目录
2. 确保项目中存在 `Assets/Resources/Audio/` 文件夹

### 2️⃣ 基本使用

```csharp
using AudioManagement.Core;
using UnityEngine;

public class MyGame : MonoBehaviour
{
    private void Start()
    {
        // 获取全局音频管理器
        var audioManager = AudioManager.Instance;
        
        // 播放背景音乐
        audioManager.PlayBGM("background_music");
        
        // 播放音效
        audioManager.PlaySFX("button_click");
        
        // 控制音量
        audioManager.SetMasterVolume(0.8f);
    }
}
```

### 3️⃣ 资源准备

创建以下文件夹结构并放入音频文件：
```
Assets/Resources/Audio/
├── BGM/
│   ├── menu_music.mp3
│   └── gameplay_music.mp3
└── SFX/
    ├── button_click.mp3
    ├── explosion.wav
    └── footstep.mp3
```

## 📚 API 快速参考

### 播放音频

```csharp
// 播放背景音乐
AudioManager.Instance.PlayBGM(audioName, loop, volume);

// 播放音效
AudioManager.Instance.PlaySFX(audioName, volume, loop);

// 播放UI音效
AudioManager.Instance.PlayUISound(audioName, volume);

// 播放3D音效
AudioManager.Instance.Play3DSound(audioName, position, volume, loop);

// 播放关联3D音效
AudioManager.Instance.Play3DSoundAttached(audioName, targetTransform, volume, loop);
```

### 控制播放

```csharp
// 停止
AudioManager.Instance.StopAllBGM();
AudioManager.Instance.StopAllSFX();

// 暂停/继续
AudioManager.Instance.PauseAllSFX();
AudioManager.Instance.ResumeAllSFX();
```

### 音量控制

```csharp
// 设置音量 (0-1)
AudioManager.Instance.SetMasterVolume(value);
AudioManager.Instance.SetBGMVolume(value);
AudioManager.Instance.SetSFXVolume(value);
AudioManager.Instance.SetUIVolume(value);

// 获取音量
float volume = AudioManager.Instance.GetMasterVolume();

// 静音
AudioManager.Instance.SetMuted(true);
AudioManager.Instance.ToggleMute();
```

### 资源管理

```csharp
// 预加载
AudioManager.Instance.PreloadAudio(audioName, audioType);

// 卸载
AudioManager.Instance.UnloadAudio(audioName);
AudioManager.Instance.UnloadAllAudios();

// 获取统计信息
AudioManager.Instance.PrintStatistics();
```

## 🎮 使用示例

### 示例1：菜单场景

```csharp
public class MenuUI : MonoBehaviour
{
    private void Start()
    {
        AudioManager.Instance.PlayBGM("menu_music");
    }

    public void OnPlayClicked()
    {
        AudioManager.Instance.PlayUISound("confirm");
        AudioManager.Instance.StopAllBGM();
    }
}
```

### 示例2：游戏场景

```csharp
public class GameManager : MonoBehaviour
{
    private void Start()
    {
        AudioManager.Instance.PlayBGM("gameplay_music");
    }

    public void OnEnemyHit()
    {
        AudioManager.Instance.PlaySFX("impact");
    }

    public void OnExplosion(Vector3 position)
    {
        AudioManager.Instance.Play3DSound("explosion", position);
    }
}
```

### 示例3：音量设置

```csharp
public class SettingsUI : MonoBehaviour
{
    public void OnVolumeSliderChanged(float value)
    {
        AudioManager.Instance.SetMasterVolume(value);
    }

    public void OnMuteButtonClicked()
    {
        AudioManager.Instance.ToggleMute();
    }
}
```

## ⚙️ 系统特性

| 特性 | 说明 |
|------|------|
| **单例模式** | 全局唯一的AudioManager实例 |
| **对象池** | 复用AudioSource，减少GC压力 |
| **缓存系统** | 智能缓存避免重复加载 |
| **事件系统** | 音量变化实时事件通知 |
| **3D支持** | 完整的3D音效空间定位 |
| **异步加载** | 支持异步预加载资源 |
| **统计监控** | 实时监控系统状态和内存 |
| **易于扩展** | 模块化设计便于定制 |

## 📊 性能指标

- ✅ 内存占用：最小化（通过对象池和引用计数）
- ✅ CPU占用：低负担（高效的事件系统）
- ✅ GC影响：最小化（对象复用）
- ✅ 加载速度：快速（缓存机制）

## 🔧 配置

在 `AudioConfig.cs` 中修改：

```csharp
// 对象池大小
POOL_INITIAL_SIZE = 10;      // 初始大小
POOL_MAX_SIZE = 50;          // 最大大小

// 3D音效参数
MAX_DISTANCE_3D = 500f;
MIN_DISTANCE_3D = 1f;
```

## 📖 文档

- **README.md** - 详细API文档和用法说明
- **QUICK_START.md** - 5分钟快速入门指南
- **ARCHITECTURE.md** - 系统架构和设计模式详解

## 🎯 使用场景

✅ 独立游戏开发  
✅ 企业应用开发  
✅ VR/AR项目  
✅ 移动游戏  
✅ PC游戏  
✅ 任何需要音频管理的Unity项目  

## 🔍 调试工具

```csharp
// 打印完整系统统计
AudioManager.Instance.PrintStatistics();

// 获取对象池信息
var (available, total) = AudioManager.Instance.GetPoolStatistics();

// 获取播放中的音频数
var (bgm, sfx, audio3d) = AudioManager.Instance.GetFactoryStatistics();

// 获取内存使用
float memory = AudioManager.Instance.GetResourceManager().GetMemoryUsage();
```

## 💡 最佳实践

1. **使用单例** - 始终通过 `AudioManager.Instance` 访问
2. **及时卸载** - 场景切换时卸载不需要的资源
3. **预加载常用** - 对频繁使用的音频提前预加载
4. **监控性能** - 定期检查统计信息
5. **合理配置** - 根据游戏特点调整对象池大小

## 🚨 常见问题

**Q: 如何播放多个BGM？**  
A: 系统支持同时播放多个BGM，但建议通过 `PlayBGM()` 的返回值进行单独控制

**Q: 3D音效如何实现？**  
A: 使用 `Play3DSoundAttached()` 可以让音效跟随对象移动

**Q: 如何节省内存？**  
A: 使用对象池（自动）、及时卸载资源、合理预加载

**Q: 支持哪些音频格式？**  
A: 支持Unity原生支持的所有格式：MP3、WAV、OGG等

## 📝 许可证

[您的许可证]

## 👨‍💻 作者

Audio Management System for Unity  
2024

## 📞 支持

遇到问题？查看：
1. QUICK_START.md - 快速开始
2. README.md - 详细文档
3. ARCHITECTURE.md - 架构说明
4. Examples/ - 示例代码

---

**祝你使用愉快！** 🎵
