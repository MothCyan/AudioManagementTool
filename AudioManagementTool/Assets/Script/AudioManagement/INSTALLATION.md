# 音频管理系统 - 安装和设置指南

## 📦 安装步骤

### 步骤1：文件准备

1. 确保 `AudioManagement` 文件夹位置正确：
```
Assets/
└── Script/
    └── AudioManagement/  ← 应在此位置
```

2. 检查所有文件是否完整：
```
AudioManagement/
├── ARCHITECTURE.md
├── PROJECT_OVERVIEW.md
├── QUICK_START.md
├── README.md
├── Audio/
│   ├── AudioFactory.cs
│   ├── AudioPlayController.cs
│   ├── AudioSource3D.cs
│   └── AudioSourcePool.cs
├── Config/
│   └── AudioConfig.cs
├── Core/
│   └── AudioManager.cs
├── Examples/
│   ├── AudioManagerExample.cs
│   ├── AudioSystemDemo.cs
│   └── AudioSystemIntegrationTest.cs
├── Loading/
│   └── AudioLoader.cs
├── Resource/
│   └── AudioResourceManager.cs
└── Volume/
    ├── VolumeController.cs
    └── VolumeMixer.cs
```

### 步骤2：资源文件夹配置

在 `Assets/Resources` 中创建音频文件夹：

```bash
# Windows PowerShell 命令
$basePath = "Assets\Resources\Audio"
New-Item -Path "$basePath\BGM" -ItemType Directory -Force
New-Item -Path "$basePath\SFX" -ItemType Directory -Force
```

或手动创建：
```
Assets/
└── Resources/
    └── Audio/
        ├── BGM/      (背景音乐)
        └── SFX/      (音效)
```

### 步骤3：放置音频文件

将音频文件放入对应文件夹：

**BGM 文件夹** (`Resources/Audio/BGM/`):
- menu_music.mp3 (菜单背景音乐)
- gameplay_music.mp3 (游戏背景音乐)
- boss_music.mp3 (Boss战斗音乐)

**SFX 文件夹** (`Resources/Audio/SFX/`):
- button_click.mp3 (按钮点击)
- ui_click.mp3 (UI交互)
- explosion.wav (爆炸)
- hit.mp3 (击中)
- footstep.wav (脚步)

### 步骤4：验证安装

1. 打开 Unity 编辑器
2. 等待项目编译完成
3. 在 Hierarchy 中创建一个新的 GameObject
4. 添加 `AudioManagerExample.cs` 脚本
5. 运行项目

如果没有报错，说明安装成功！

## 🎮 初次使用

### 快速测试

1. 在场景中创建空GameObject：
```
GameObject → Create Empty
```

2. 添加 `AudioSystemIntegrationTest.cs` 脚本：
```csharp
public class TestAudio : MonoBehaviour
{
    private void Start()
    {
        AudioManager.Instance.PrintStatistics();
    }
}
```

3. 运行项目并查看 Console 输出

### 运行演示

1. 在场景中创建空GameObject
2. 添加 `AudioSystemDemo.cs` 脚本
3. 运行并按照提示按键进行操作：
   - **B**: 播放背景音乐
   - **S**: 播放音效
   - **U**: 播放UI音效
   - **T**: 播放3D音效
   - **P**: 打印统计

## 🔧 配置调整

### 对象池配置

编辑 `Config/AudioConfig.cs`:

```csharp
// 初始池大小（开始创建的对象数）
public const int POOL_INITIAL_SIZE = 10;

// 最大池大小（最多创建的对象数）
public const int POOL_MAX_SIZE = 50;
```

**推荐值**:
- 休闲游戏: `INITIAL=5, MAX=20`
- 中等游戏: `INITIAL=10, MAX=50`
- 大型游戏: `INITIAL=20, MAX=100`

### 3D 音效参数

```csharp
// 3D音效最大可听距离
public const float MAX_DISTANCE_3D = 500f;

// 3D音效最小可听距离
public const float MIN_DISTANCE_3D = 1f;
```

### 音频类型计数限制

```csharp
// 最多同时播放的BGM数
public const int MAX_BGM_COUNT = 2;

// 最多同时播放的SFX数
public const int MAX_SFX_COUNT = 10;
```

## 📝 使用示例

### 示例1：基础初始化

```csharp
using AudioManagement.Core;
using UnityEngine;

public class GameStartup : MonoBehaviour
{
    private void Start()
    {
        // 获取AudioManager单例
        var audioManager = AudioManager.Instance;
        
        // 设置初始音量
        audioManager.SetMasterVolume(0.8f);
        
        // 播放主菜单背景音乐
        audioManager.PlayBGM("menu_music");
        
        Debug.Log("Game initialized!");
    }
}
```

### 示例2：响应用户操作

```csharp
public class UIManager : MonoBehaviour
{
    public void OnPlayButtonClicked()
    {
        // 播放UI音效
        AudioManager.Instance.PlayUISound("button_click");
        
        // 停止菜单音乐
        AudioManager.Instance.StopAllBGM();
        
        // 播放游戏音乐
        AudioManager.Instance.PlayBGM("gameplay_music");
    }

    public void OnSettingsButtonClicked()
    {
        AudioManager.Instance.PlayUISound("open_menu");
    }
}
```

### 示例3：游戏逻辑

```csharp
public class Player : MonoBehaviour
{
    public void TakeDamage()
    {
        // 在玩家位置播放被击中音效
        AudioManager.Instance.Play3DSoundAttached("hit", transform);
    }

    public void Jump()
    {
        AudioManager.Instance.PlaySFX("jump", 0.7f);
    }
}
```

### 示例4：音量控制界面

```csharp
using UnityEngine.UI;

public class VolumeSetting : MonoBehaviour
{
    public Slider masterVolumeSlider;
    public Slider bgmVolumeSlider;
    public Slider sfxVolumeSlider;
    public Toggle muteToggle;

    private void Start()
    {
        // 绑定事件
        masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        bgmVolumeSlider.onValueChanged.AddListener(SetBGMVolume);
        sfxVolumeSlider.onValueChanged.AddListener(SetSFXVolume);
        muteToggle.onValueChanged.AddListener(SetMuted);

        // 初始化UI值
        masterVolumeSlider.value = AudioManager.Instance.GetMasterVolume();
        bgmVolumeSlider.value = AudioManager.Instance.GetBGMVolume();
        sfxVolumeSlider.value = AudioManager.Instance.GetSFXVolume();
    }

    private void SetMasterVolume(float value)
    {
        AudioManager.Instance.SetMasterVolume(value);
    }

    private void SetBGMVolume(float value)
    {
        AudioManager.Instance.SetBGMVolume(value);
    }

    private void SetSFXVolume(float value)
    {
        AudioManager.Instance.SetSFXVolume(value);
    }

    private void SetMuted(bool value)
    {
        AudioManager.Instance.SetMuted(value);
    }
}
```

## 🐛 故障排除

### 问题1：编译错误

**症状**: 编译时出现命名空间错误

**解决**:
1. 检查文件是否在正确的文件夹中
2. 确保所有 `.cs` 文件都存在
3. 检查是否有重复的文件名
4. Unity 重新编译：File → Reimport All

### 问题2：无声音播放

**症状**: 播放时没有声音

**解决步骤**:
1. 检查是否在 Console 看到加载错误
2. 验证音频文件在正确位置：`Assets/Resources/Audio/`
3. 检查音频文件名是否匹配（大小写敏感）
4. 验证音量不是0或被静音
5. 检查 MainCamera 上是否有 AudioListener 组件

### 问题3：对象池内存增长

**症状**: 运行时内存持续增加

**解决**:
1. 调用 `PrintStatistics()` 检查池大小
2. 确保正确调用了停止/卸载方法
3. 减小对象池最大大小
4. 定期卸载不需要的资源

### 问题4：3D音效位置错误

**症状**: 3D音效方向不对

**解决**:
1. 确保 AudioListener 在 MainCamera 上
2. 检查音效最小/最大距离设置
3. 调用 `UpdatePosition()` 更新位置
4. 检查 AudioSource spatialBlend 设置

## ✅ 完整检查清单

- [ ] AudioManagement 文件夹在正确位置
- [ ] 所有 .cs 文件都存在
- [ ] Resources/Audio/ 文件夹已创建
- [ ] 音频文件已放入对应文件夹
- [ ] MainCamera 有 AudioListener 组件
- [ ] 项目编译无错误
- [ ] 演示脚本能正常运行
- [ ] 音效能正常播放
- [ ] Console 无警告信息

## 📚 后续学习

1. 阅读 `README.md` - 学习完整API
2. 查看 `QUICK_START.md` - 5分钟快速入门
3. 研究 `ARCHITECTURE.md` - 理解系统设计
4. 查看 `Examples/` 文件夹 - 学习实际用法
5. 根据需要自定义和扩展

## 🎉 恭喜！

你现在已经成功安装了音频管理系统！

开始使用：
```csharp
AudioManager.Instance.PlayBGM("your_music_name");
```

有问题？查看各个 `.md` 文档或代码中的注释。

祝编程愉快！🎵
