# 音频管理工具系统文档

## 项目概述

这是一个为Unity开发的完整、高效的音频管理系统。它提供了模块化的架构，支持背景音乐、音效、UI音效、3D音效等多种音频类型，并包含音量控制、对象池复用、资源管理等高级功能。

## 系统架构

```
AudioManagement/
├── Core/
│   └── AudioManager.cs          # 全局管理器（单例）
├── Volume/
│   ├── VolumeController.cs      # 音量控制器
│   └── VolumeMixer.cs           # 音量混合器
├── Audio/
│   ├── AudioSource3D.cs         # 3D音效包装类
│   ├── AudioSourcePool.cs       # 对象池
│   └── AudioFactory.cs          # 音频工厂
├── Loading/
│   └── AudioLoader.cs           # 音频加载器
├── Resource/
│   └── AudioResourceManager.cs  # 资源管理器
├── Config/
│   └── AudioConfig.cs           # 配置和枚举
└── Examples/
    └── AudioManagerExample.cs   # 使用示例
```

## 核心功能

### 1. 全局音量控制
- 主音量控制
- 背景音乐(BGM)音量控制
- 音效(SFX)音量控制
- UI音效音量控制
- 全局静音功能

### 2. 背景音乐管理
- 播放/停止背景音乐
- 支持循环播放
- 音乐之间的平滑切换

### 3. 音效系统
- 播放一次性音效
- UI音效专用通道
- 支持循环播放

### 4. 3D音效支持
- 位置播放（Point音效）
- 对象关联音效（Follow音效）
- 自定义3D参数（最小/最大距离、多普勒效应）

### 5. 音频对象池
- 自动创建和复用AudioSource
- 可配置池大小
- 性能优化

### 6. 资源管理
- 自动缓存加载的音频
- 引用计数管理
- 内存监控

## 快速开始

### 基础使用

```csharp
using AudioManagement.Core;
using UnityEngine;

public class MyAudioUser : MonoBehaviour
{
    private void Start()
    {
        // 获取全局音频管理器实例
        AudioManager audioManager = AudioManager.Instance;
        
        // 播放背景音乐
        audioManager.PlayBGM("menu_music");
        
        // 播放音效
        audioManager.PlaySFX("button_click");
        
        // 设置音量
        audioManager.SetMasterVolume(0.8f);
    }
}
```

### 详细API

#### 音量控制

```csharp
// 设置全局音量 (0-1)
AudioManager.Instance.SetMasterVolume(0.8f);

// 获取全局音量
float masterVol = AudioManager.Instance.GetMasterVolume();

// 设置背景音乐音量
AudioManager.Instance.SetBGMVolume(0.7f);

// 设置音效音量
AudioManager.Instance.SetSFXVolume(1f);

// 设置UI音效音量
AudioManager.Instance.SetUIVolume(1f);

// 设置静音
AudioManager.Instance.SetMuted(true);

// 切换静音
AudioManager.Instance.ToggleMute();

// 检查是否静音
bool isMuted = AudioManager.Instance.IsMuted();
```

#### 背景音乐

```csharp
// 播放背景音乐 (循环, 音量为0.8)
AudioSource bgm = AudioManager.Instance.PlayBGM("music_name", true, 0.8f);

// 停止指定背景音乐
AudioManager.Instance.StopBGM("music_name");

// 停止所有背景音乐
AudioManager.Instance.StopAllBGM();
```

#### 音效

```csharp
// 播放音效 (不循环, 音量为1.0)
AudioSource sfx = AudioManager.Instance.PlaySFX("sfx_name", 1f, false);

// 播放UI音效 (自动不循环)
AudioSource uiSound = AudioManager.Instance.PlayUISound("ui_sound", 1f);

// 停止所有音效
AudioManager.Instance.StopAllSFX();

// 暂停所有音效
AudioManager.Instance.PauseAllSFX();

// 恢复所有音效
AudioManager.Instance.ResumeAllSFX();
```

#### 3D音效

```csharp
// 在指定位置播放3D音效
Vector3 position = new Vector3(0, 0, 10);
AudioSource3D sound3D = AudioManager.Instance.Play3DSound("explosion", position);

// 关联到对象并播放3D音效（音效会跟随对象）
AudioSource3D attachedSound = AudioManager.Instance.Play3DSoundAttached(
    "footstep", 
    playerTransform,
    1f, 
    false
);

// 更新3D音效位置（跟随对象时自动更新）
attachedSound.UpdatePosition();

// 停止3D音效
AudioManager.Instance.Stop3DSound(sound3D);
```

#### 资源管理

```csharp
// 预加载音频
AudioManager.Instance.PreloadAudio("background_music", AudioType.BGM);

// 卸载单个音频
AudioManager.Instance.UnloadAudio("background_music");

// 卸载所有音频
AudioManager.Instance.UnloadAllAudios();

// 获取资源管理器进行高级操作
var resourceManager = AudioManager.Instance.GetResourceManager();
int resourceCount = resourceManager.GetLoadedResourceCount();
float memoryUsage = resourceManager.GetMemoryUsage();
```

#### 统计信息

```csharp
// 获取对象池统计 (可用数, 总数)
var (available, total) = AudioManager.Instance.GetPoolStatistics();

// 获取正在播放的音频数 (BGM数, SFX数, 3D音效数)
var (bgmCount, sfxCount, audio3dCount) = AudioManager.Instance.GetFactoryStatistics();

// 打印完整的系统统计
AudioManager.Instance.PrintStatistics();
```

## 资源文件夹结构

建议在Unity项目中创建以下资源文件夹结构：

```
Assets/
└── Resources/
    └── Audio/
        ├── BGM/
        │   ├── menu_music.mp3
        │   ├── gameplay_music.mp3
        │   └── ...
        └── SFX/
            ├── button_click.mp3
            ├── explosion.mp3
            ├── footstep.wav
            └── ...
```

然后加载时使用相对路径（不包括扩展名）：
```csharp
AudioManager.Instance.PlayBGM("menu_music");      // 从 Audio/BGM/menu_music.mp3 加载
AudioManager.Instance.PlaySFX("button_click");    // 从 Audio/SFX/button_click.mp3 加载
```

## 配置说明

编辑 `AudioConfig.cs` 中的常量来自定义系统行为：

```csharp
// 对象池初始大小（首次创建的AudioSource数量）
public const int POOL_INITIAL_SIZE = 10;

// 对象池最大大小（最多可以创建的AudioSource数量）
public const int POOL_MAX_SIZE = 50;

// 背景音乐最大数量
public const int MAX_BGM_COUNT = 2;

// 音效最大数量
public const int MAX_SFX_COUNT = 10;

// 3D音效最大距离
public const float MAX_DISTANCE_3D = 500f;

// 3D音效最小距离
public const float MIN_DISTANCE_3D = 1f;
```

## 高级用法

### 创建音频播放管理器

```csharp
public class GameAudioManager : MonoBehaviour
{
    private void PlayButtonSound()
    {
        AudioManager.Instance.PlayUISound("button_click", 0.8f);
    }

    private void PlayGameOverSound()
    {
        AudioManager.Instance.StopAllBGM();
        AudioManager.Instance.PlaySFX("game_over", 1f, false);
    }

    private void PlayFootstep(Transform playerTransform)
    {
        AudioManager.Instance.Play3DSoundAttached(
            "footstep",
            playerTransform,
            0.7f,
            false
        );
    }
}
```

### 响应音量变化事件

```csharp
private void Start()
{
    var volumeController = AudioManager.Instance.GetComponent<VolumeController>();
    
    // 订阅音量变化事件
    volumeController.OnMasterVolumeChanged += OnMasterVolumeChanged;
    volumeController.OnMutedChanged += OnMutedChanged;
}

private void OnMasterVolumeChanged(float newVolume)
{
    Debug.Log($"Master volume changed to: {newVolume}");
    // 更新UI音量条等
}

private void OnMutedChanged(bool isMuted)
{
    Debug.Log($"Muted: {isMuted}");
    // 更新UI静音按钮等
}
```

## 性能优化建议

1. **使用对象池**: 系统已自动使用对象池复用AudioSource，无需额外配置
2. **预加载常用音效**: 对于频繁使用的音效，可以提前预加载
3. **合理设置对象池大小**: 根据游戏同时播放音效的最大数量调整
4. **定期检查内存**: 使用 `PrintStatistics()` 监控内存使用情况
5. **及时卸载不需要的资源**: 关卡切换时卸载不需要的音频文件

## 故障排除

### 问题：播放音效无声音

**解决方案**：
1. 检查Resources文件夹路径是否正确
2. 检查音量是否设置为0或被静音
3. 检查AudioSource的输出设备设置
4. 确保音频文件格式被Unity支持（MP3, WAV, OGG等）

### 问题：对象池内存持续增长

**解决方案**：
1. 检查是否正确调用了 `ReturnAudioSource()` 或 `Stop3DSound()`
2. 使用 `PrintStatistics()` 检查当前池大小
3. 考虑减少同时播放的音效数量

### 问题：3D音效位置不正确

**解决方案**：
1. 确保 `UpdatePosition()` 在合适的时间被调用
2. 检查AudioListener是否正确放置在场景中
3. 验证 `minDistance` 和 `maxDistance` 的设置是否合理

## 示例代码

项目包含完整的使用示例，详见 `AudioManagerExample.cs`

按键绑定：
- **1**: 播放背景音乐
- **2**: 停止背景音乐
- **3**: 播放音效
- **4**: 播放UI音效
- **5**: 播放3D音效
- **M**: 切换静音
- **+**: 增加主音量
- **-**: 降低主音量
- **P**: 打印统计信息
- **U**: 卸载所有音频

## 许可证

[添加您的许可证信息]

## 联系方式

[添加您的联系方式]
