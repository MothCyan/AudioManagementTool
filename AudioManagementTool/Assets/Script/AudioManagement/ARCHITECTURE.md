# 音频管理系统 - 架构设计文档

## 系统概览

```
┌─────────────────────────────────────────────────────┐
│           AudioManager (Main Entry Point)             │
│                   (Singleton)                         │
└──────────────────────┬────────────────────────────────┘
                       │
        ┌──────────────┼──────────────┐
        │              │              │
        ▼              ▼              ▼
   ┌─────────┐  ┌──────────┐  ┌─────────────┐
   │ Volume  │  │  Audio   │  │ Resource    │
   │ Control │  │ Factory  │  │ Manager     │
   └────┬────┘  └────┬─────┘  └─────────────┘
        │            │
        │    ┌───────┼─────────┐
        │    │       │         │
        ▼    ▼       ▼         ▼
     ┌───────────┐ ┌─────────────────┐
     │ Volume    │ │ Audio Source    │
     │ Mixer     │ │ Pool            │
     └───────────┘ └────────┬────────┘
                            │
                   ┌────────┴───────┐
                   │                │
                   ▼                ▼
              ┌─────────────┐  ┌─────────────┐
              │ Audio       │  │ Audio       │
              │ Loader      │  │ Source 3D   │
              └─────────────┘  └─────────────┘
```

## 模块详解

### 1. AudioManager (核心管理器)

**职责**:
- 单例模式确保全局唯一
- 协调所有子模块
- 提供统一的外部API
- 生命周期管理

**关键方法**:
- `Instance` - 获取单例实例
- `PlayBGM()`, `PlaySFX()`, `Play3DSound()` - 播放音频
- `SetMasterVolume()`, `SetMuted()` - 音量控制
- `PrintStatistics()` - 统计信息

### 2. VolumeController (音量控制器)

**职责**:
- 管理不同类型音频的音量
- 处理全局静音功能
- 发送音量变化事件
- 计算最终应用音量

**功能**:
```
Master Volume (0-1)
├── BGM Volume (0-1)
├── SFX Volume (0-1)
└── UI Volume (0-1)
```

**事件系统**:
- `OnMasterVolumeChanged` - 主音量改变
- `OnBGMVolumeChanged` - BGM音量改变
- `OnSFXVolumeChanged` - 音效音量改变
- `OnMutedChanged` - 静音状态改变

### 3. VolumeMixer (音量混合器)

**职责**:
- 将音量设置应用到AudioSource
- 自动响应音量变化事件
- 刷新所有活跃的音频源

**流程**:
```
VolumeController变化 → 发送事件 → VolumeMixer接收 → 刷新所有AudioSource → ApplyVolume()
```

### 4. AudioLoader (音频加载器)

**职责**:
- 从Resources加载音频文件
- 实现音频缓存机制
- 支持异步预加载
- 管理加载路径映射

**缓存策略**:
- 第一次加载时缓存
- 后续请求从缓存获取
- 避免重复加载

**支持的路径**:
```
AudioType.BGM    → Resources/Audio/BGM/
AudioType.SFX    → Resources/Audio/SFX/
AudioType.UI     → Resources/Audio/SFX/
AudioType.Audio3D → Resources/Audio/SFX/
```

### 5. AudioSourcePool (对象池)

**职责**:
- 创建和管理AudioSource对象
- 减少GC压力
- 提高性能

**工作流程**:
```
初始化
  ↓
创建POOL_INITIAL_SIZE个AudioSource
  ↓
放入Stack (可用池)
  ↓
需要时: Pop从可用池
  ↓
使用完: Push回可用池
  ↓
需要扩展: CreateNewAudioSource (最多POOL_MAX_SIZE个)
```

**配置参数**:
- `POOL_INITIAL_SIZE = 10` - 初始大小
- `POOL_MAX_SIZE = 50` - 最大大小

### 6. AudioFactory (音频工厂)

**职责**:
- 统一创建和播放音频
- 协调各种音频类型
- 管理播放中的音频
- 处理生命周期

**支持的音频类型**:

#### BGM (背景音乐)
```
PlayBGM(audioName, loop=true, volume=1f)
  ├─ 加载音频
  ├─ 获取AudioSource
  ├─ 配置BGM参数
  ├─ 应用音量
  └─ 开始播放
```

#### SFX (音效)
```
PlaySFX(audioName, volume=1f, loop=false)
  ├─ 加载音频
  ├─ 获取AudioSource
  ├─ 播放
  └─ 自动回收 (播放完毕后)
```

#### UI Sound (UI音效)
```
PlayUISound(audioName, volume=1f)
  ├─ 类似SFX
  └─ 使用UIVolume
```

#### 3D Sound (3D音效)
```
Play3DSound(position, volume=1f, loop=false)
  ├─ 配置3D参数 (spatialBlend=1f)
  ├─ 设置位置
  └─ 播放

Play3DSoundAttached(owner, volume=1f, loop=false)
  ├─ 绑定到Transform
  ├─ 跟随对象移动
  └─ 播放
```

### 7. AudioSource3D (3D音效包装)

**职责**:
- 包装AudioSource提供3D功能
- 管理与Owner的关联
- 提供位置更新

**特性**:
- `spatialBlend = 1f` - 完全3D
- `maxDistance` - 最大听觉距离
- `minDistance` - 最小听觉距离
- 自动位置同步

### 8. AudioResourceManager (资源管理)

**职责**:
- 管理已加载的资源
- 引用计数管理
- 内存监控
- 资源卸载

**引用计数机制**:
```
加载 → 计数=1
再次加载 → 计数=2
卸载 → 计数=1
卸载 → 计数=0 → 真正卸载
```

**内存管理**:
- 跟踪每个资源大小
- 计算总内存使用
- 提供统计信息

## 数据流

### 播放流程
```
AudioManager.PlaySFX("sound_name")
  ↓
AudioFactory.PlaySFX()
  ↓
AudioLoader.LoadAudio()
  ├─ 检查缓存
  └─ Resources.Load()
  ↓
AudioSourcePool.GetAudioSource()
  ├─ 检查可用池
  └─ 创建新对象 (如需要)
  ↓
配置AudioSource
  ├─ clip = audioClip
  ├─ volume = calculatedVolume
  └─ ...其他参数
  ↓
VolumeMixer.ApplyVolume()
  ├─ 获取typeVolume
  └─ volume = masterVolume × typeVolume
  ↓
AudioSource.Play()
  ↓
[播放中...]
  ↓
播放完毕
  ↓
AudioSourcePool.ReturnAudioSource()
  └─ 重置并放回池中
```

### 音量改变流程
```
用户调用 AudioManager.SetMasterVolume(0.5)
  ↓
VolumeController.SetMasterVolume(0.5)
  ├─ masterVolume = 0.5
  └─ OnMasterVolumeChanged?.Invoke(0.5)
  ↓
VolumeMixer订阅的事件触发
  ↓
VolumeMixer.RefreshAllAudioSources()
  ↓
FindObjectsOfType<AudioSource>()
  ↓
对每个AudioSource:
  ├─ GetAudioTypeFromSource()
  ├─ GetTypeVolume()
  ├─ CalculateFinalVolume()
  └─ audioSource.volume = finalVolume
```

## 设计模式应用

### 1. 单例模式 (Singleton)
```csharp
AudioManager.Instance // 全局唯一
```

### 2. 对象池模式 (Object Pool)
```csharp
AudioSourcePool // 重用AudioSource对象
```

### 3. 工厂模式 (Factory)
```csharp
AudioFactory // 统一创建和管理音频
```

### 4. 观察者模式 (Observer)
```csharp
VolumeController.OnMasterVolumeChanged // 事件通知
```

### 5. 策略模式 (Strategy)
```csharp
不同的AudioType使用不同的播放策略
```

## 扩展性

### 添加新的音频类型

1. 在 `AudioConfig.cs` 中添加类型：
```csharp
public enum AudioType
{
    // ... 现有类型
    Custom = 4  // 新类型
}
```

2. 在 `AudioLoader.cs` 中添加路径映射：
```csharp
case Config.AudioType.Custom:
    return Config.AudioConfig.CUSTOM_RESOURCE_PATH;
```

3. 在 `AudioFactory.cs` 中添加播放方法：
```csharp
public AudioSource PlayCustom(string audioName, ...)
{
    // 实现
}
```

### 添加音频效果

1. 继承 `AudioPlayController`
2. 实现淡入淡出、变速等效果
3. 注册到需要的地方

## 性能考虑

### 内存优化
- 使用对象池避免频繁创建销毁
- 音频缓存减少重复加载
- 定期卸载不需要的资源

### CPU优化
- 限制同时播放音效数量
- 使用异步加载避免阻塞
- 3D音效只在需要时启用

### 存储优化
- MP3格式压缩比最好
- WAV用于短音效
- OGG是折中方案

## 配置建议

根据游戏类型调整：

### 休闲游戏
```
POOL_INITIAL_SIZE = 5
POOL_MAX_SIZE = 20
MAX_SFX_COUNT = 5
```

### 动作游戏
```
POOL_INITIAL_SIZE = 15
POOL_MAX_SIZE = 50
MAX_SFX_COUNT = 15
```

### 大型游戏
```
POOL_INITIAL_SIZE = 20
POOL_MAX_SIZE = 100
MAX_SFX_COUNT = 30
```

## 调试建议

1. 启用日志：检查 `Debug.Log` 输出
2. 监控统计：定期调用 `PrintStatistics()`
3. 检查对象池：查看可用/总数比例
4. 监控内存：关注资源使用趋势

## 总结

这个音频系统通过模块化设计、对象池优化、事件驱动架构，提供了一个高效、可扩展、易于使用的音频管理解决方案。
