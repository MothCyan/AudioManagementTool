# 音频管理系统 - 快速开始指南

## 5分钟快速入门

### 第1步：准备音频文件

1. 在Unity项目中创建以下文件夹结构：
```
Assets/
└── Resources/
    └── Audio/
        ├── BGM/          (背景音乐)
        └── SFX/          (音效)
```

2. 将你的音频文件放入对应文件夹：
   - `.mp3`, `.wav`, `.ogg` 等格式都支持

### 第2步：在场景中添加音频管理器

1. 创建一个空GameObject或使用现有的Manager对象
2. 将以下脚本添加到该对象（任意位置）：
```csharp
using AudioManagement.Core;
using UnityEngine;

public class MyGame : MonoBehaviour
{
    private void Start()
    {
        // 第一次调用会自动创建AudioManager
        AudioManager audioManager = AudioManager.Instance;
    }
}
```

### 第3步：播放音乐

```csharp
using AudioManagement.Core;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private void Start()
    {
        var audioManager = AudioManager.Instance;
        
        // 播放背景音乐
        audioManager.PlayBGM("your_music_name");
    }
}
```

### 第4步：响应事件

```csharp
// 在按钮点击时播放音效
public void OnButtonClicked()
{
    AudioManager.Instance.PlayUISound("button_click");
}

// 播放游戏音效
public void OnEnemyHit()
{
    AudioManager.Instance.PlaySFX("hit_sound");
}
```

## 常见场景

### 场景1：菜单界面

```csharp
public class MenuManager : MonoBehaviour
{
    private void Start()
    {
        // 播放菜单背景音乐
        AudioManager.Instance.PlayBGM("menu_music", true);
    }

    public void OnPlayClicked()
    {
        // 停止菜单音乐
        AudioManager.Instance.StopAllBGM();
        
        // 播放确认音效
        AudioManager.Instance.PlayUISound("confirm");
        
        // 加载游戏场景
        SceneManager.LoadScene("GameScene");
    }

    public void OnSettingsClicked()
    {
        AudioManager.Instance.PlayUISound("menu_open");
    }
}
```

### 场景2：游戏场景

```csharp
public class GameplayManager : MonoBehaviour
{
    private void Start()
    {
        var audioManager = AudioManager.Instance;
        
        // 停止菜单音乐
        audioManager.StopAllBGM();
        
        // 播放游戏音乐
        audioManager.PlayBGM("gameplay_music", true);
    }

    public void OnPlayerShoot()
    {
        AudioManager.Instance.PlaySFX("shoot");
    }

    public void OnEnemyDeath(Transform enemyTransform)
    {
        // 在敌人位置播放3D爆炸音效
        AudioManager.Instance.Play3DSoundAttached("explosion", enemyTransform);
    }

    public void OnGameOver()
    {
        AudioManager.Instance.StopAllBGM();
        AudioManager.Instance.PlaySFX("game_over_sound");
    }
}
```

### 场景3：音量控制UI

```csharp
public class SettingsUI : MonoBehaviour
{
    public void OnMasterVolumeSliderChanged(float value)
    {
        AudioManager.Instance.SetMasterVolume(value);
    }

    public void OnBGMVolumeSliderChanged(float value)
    {
        AudioManager.Instance.SetBGMVolume(value);
    }

    public void OnSFXVolumeSliderChanged(float value)
    {
        AudioManager.Instance.SetSFXVolume(value);
    }

    public void OnMuteToggleChanged(bool isMuted)
    {
        AudioManager.Instance.SetMuted(isMuted);
    }
}
```

### 场景4：3D音效

```csharp
public class Player : MonoBehaviour
{
    public void PlayFootstep()
    {
        // 在玩家位置播放脚步声，音效会随玩家移动
        AudioManager.Instance.Play3DSoundAttached("footstep", transform);
    }

    public void PlayAttackSound()
    {
        // 在玩家位置播放攻击音效
        AudioManager.Instance.Play3DSound("attack_sound", transform.position);
    }
}
```

## 调试技巧

### 查看系统状态

```csharp
// 打印完整的系统统计信息
AudioManager.Instance.PrintStatistics();

// 获取对象池统计
var (available, total) = AudioManager.Instance.GetPoolStatistics();
Debug.Log($"Pool: {available}/{total}");

// 获取播放中的音频数
var (bgm, sfx, audio3d) = AudioManager.Instance.GetFactoryStatistics();
Debug.Log($"Playing: BGM={bgm}, SFX={sfx}, 3D={audio3d}");

// 获取资源内存使用
float memory = AudioManager.Instance.GetResourceManager().GetMemoryUsage();
Debug.Log($"Memory: {memory:F2} MB");
```

### 常见问题排查

**Q: 没有声音**
- A: 检查是否在 `Assets/Resources/Audio/` 中放置了音频文件
- 检查文件名是否正确（大小写敏感）
- 检查音量是否为0或被静音
- 检查 MainCamera 上是否有 AudioListener 组件

**Q: 内存持续增长**
- A: 检查是否正确卸载了音频资源
- 使用 `PrintStatistics()` 监控内存
- 关卡切换时调用 `UnloadAllAudios()`

**Q: 3D音效方向不对**
- A: 确保 AudioListener 在 MainCamera 上
- 检查音效最小/最大距离设置
- 调用 `UpdatePosition()` 更新3D音效位置

## 性能建议

1. **使用对象池**：系统已自动使用，无需手动管理
2. **及时卸载**：关卡切换时卸载不需要的音频
3. **合理预加载**：对频繁使用的音效进行预加载
4. **监控内存**：定期检查 `PrintStatistics()` 输出

## 完整示例项目

查看 `AudioManagerExample.cs` 和 `AudioSystemDemo.cs` 获取完整的演示代码。

## 获取帮助

1. 查看 `README.md` 获取详细API文档
2. 查看代码中的 XML 注释
3. 运行 `AudioSystemDemo.cs` 查看演示

祝你使用愉快！
