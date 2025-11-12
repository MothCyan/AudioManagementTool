# BGM暂停/恢复功能说明

## 新增功能概述

✅ **暂停和恢复BGM的完整功能已添加！**

现在可以暂停、恢复单个或所有背景音乐。

---

## API 参考

### 暂停BGM

#### 暂停指定背景音乐
```csharp
AudioManager.Instance.PauseBGM(string audioName);
```

**参数：**
- `audioName` - 背景音乐名称（必须与PlayBGM时使用的名称相同）

**示例：**
```csharp
// 播放
AudioManager.Instance.PlayBGM("music");

// 暂停
AudioManager.Instance.PauseBGM("music");
```

#### 暂停所有背景音乐
```csharp
AudioManager.Instance.PauseAllBGM();
```

**示例：**
```csharp
// 暂停所有BGM
AudioManager.Instance.PauseAllBGM();
```

---

### 恢复BGM

#### 恢复指定背景音乐
```csharp
AudioManager.Instance.ResumeBGM(string audioName);
```

**参数：**
- `audioName` - 背景音乐名称

**示例：**
```csharp
// 恢复之前暂停的BGM
AudioManager.Instance.ResumeBGM("music");
```

#### 恢复所有背景音乐
```csharp
AudioManager.Instance.ResumeAllBGM();
```

**示例：**
```csharp
// 恢复所有暂停的BGM
AudioManager.Instance.ResumeAllBGM();
```

---

## 完整使用示例

### 示例1：暂停/恢复单个BGM

```csharp
using AudioManagement;
using UnityEngine;

public class BGMController : MonoBehaviour
{
    private string currentBGM = "gameplay_music";

    private void Start()
    {
        // 开始播放背景音乐
        AudioManager.Instance.PlayBGM(currentBGM, true, 0.8f);
    }

    private void Update()
    {
        // 按P键暂停BGM
        if (Input.GetKeyDown(KeyCode.P))
        {
            AudioManager.Instance.PauseBGM(currentBGM);
            Debug.Log("BGM已暂停");
        }

        // 按R键恢复BGM
        if (Input.GetKeyDown(KeyCode.R))
        {
            AudioManager.Instance.ResumeBGM(currentBGM);
            Debug.Log("BGM已恢复");
        }
    }
}
```

### 示例2：游戏暂停时暂停BGM

```csharp
public class GameManager : MonoBehaviour
{
    private bool isPaused = false;

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;  // 暂停游戏时间
        
        // 暂停所有BGM
        AudioManager.Instance.PauseAllBGM();
        
        Debug.Log("游戏已暂停，BGM已暂停");
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;  // 恢复游戏时间
        
        // 恢复所有BGM
        AudioManager.Instance.ResumeAllBGM();
        
        Debug.Log("游戏已恢复，BGM已恢复");
    }
}
```

### 示例3：场景切换时暂停BGM

```csharp
public class SceneTransition : MonoBehaviour
{
    public void TransitionToScene(string sceneName)
    {
        // 暂停当前BGM
        AudioManager.Instance.PauseAllBGM();
        
        // 淡出动画或其他过渡效果
        StartCoroutine(FadeOutAndTransition(sceneName));
    }

    private IEnumerator FadeOutAndTransition(string sceneName)
    {
        // 等待淡出完成
        yield return new WaitForSeconds(1f);
        
        // 加载新场景
        SceneManager.LoadScene(sceneName);
    }
}
```

---

## 对比：暂停 vs 停止

| 操作 | 停止(Stop) | 暂停(Pause) |
|------|----------|----------|
| **音乐状态** | 完全停止，播放位置重置 | 在当前位置暂停 |
| **方法调用** | 后续无法恢复 | 可以调用Resume恢复 |
| **资源回收** | 立即回收AudioSource | 保持占用AudioSource |
| **使用场景** | 完全结束音乐 | 临时暂停（游戏暂停等） |
| **性能影响** | 释放资源 | 占用资源直到恢复或停止 |

**选择指南：**
- ✅ 使用 **Stop** - 当你不再需要这个BGM
- ✅ 使用 **Pause** - 当你稍后可能会恢复它

---

## 在Example.cs中的使用

已更新的 `Example.cs` 展示了如何使用暂停功能：

```csharp
void Update()
{
    // R键：暂停所有BGM
    if (Input.GetKeyDown(KeyCode.R))
    {
        AudioManager.Instance.PauseAllBGM();
    }
    
    // T键：恢复所有BGM
    if (Input.GetKeyDown(KeyCode.T))
    {
        AudioManager.Instance.ResumeAllBGM();
    }
    
    // Space键：播放音效
    if (Input.GetKeyDown(KeyCode.Space))
    {
        AudioManager.Instance.PlaySFX("TestSFX");
    }
}
```

**快捷键说明：**
- 🔴 **R** - 暂停所有背景音乐
- 🟢 **T** - 恢复所有背景音乐
- 🔵 **Space** - 播放音效

---

## 实现细节

### AudioFactory.cs 中的实现

```csharp
/// <summary>
/// 暂停所有背景音乐
/// </summary>
public void PauseAllBGM()
{
    foreach (var bgm in bgmSources.Values)
    {
        if (bgm != null && bgm.isPlaying)
        {
            bgm.Pause();
        }
    }
    Debug.Log("Paused all BGM");
}

/// <summary>
/// 恢复所有背景音乐
/// </summary>
public void ResumeAllBGM()
{
    foreach (var bgm in bgmSources.Values)
    {
        if (bgm != null)
        {
            bgm.UnPause();
        }
    }
    Debug.Log("Resumed all BGM");
}
```

**关键点：**
- ✅ 遍历所有正在播放的BGM
- ✅ 检查null防止错误
- ✅ 使用Unity的Pause()和UnPause()方法
- ✅ 包含Debug日志便于调试

---

## 应用场景

### 1. 游戏暂停菜单
```csharp
public void ShowPauseMenu()
{
    AudioManager.Instance.PauseAllBGM();
    // 显示暂停菜单UI
}

public void ResumGame()
{
    AudioManager.Instance.ResumeAllBGM();
    // 隐藏暂停菜单UI
}
```

### 2. 场景切换过渡
```csharp
public void LoadNextScene()
{
    AudioManager.Instance.PauseAllBGM();
    StartCoroutine(TransitionCoroutine());
}
```

### 3. 过渡动画
```csharp
public void PlayTransitionEffect()
{
    // 暂停当前BGM
    AudioManager.Instance.PauseAllBGM();
    
    // 播放过渡音效
    AudioManager.Instance.PlaySFX("transition_sound");
    
    // 之后恢复BGM或加载新的BGM
}
```

### 4. 动态音乐调整
```csharp
public void EnterBattleMode()
{
    // 暂停当前背景音乐
    AudioManager.Instance.PauseAllBGM();
    
    // 播放战斗音乐
    AudioManager.Instance.PlayBGM("battle_music", true);
}

public void ExitBattleMode()
{
    // 停止战斗音乐
    AudioManager.Instance.StopAllBGM();
    
    // 恢复之前的音乐
    AudioManager.Instance.PlayBGM("exploration_music", true);
}
```

---

## 完整的BGM控制API列表

```csharp
// 播放
PlayBGM(string audioName, bool loop = true, float volume = 1f)

// 停止
StopBGM(string audioName)
StopAllBGM()

// 暂停 ✨ 新功能
PauseBGM(string audioName)  // ✨ 新增
PauseAllBGM()               // ✨ 新增

// 恢复 ✨ 新功能
ResumeBGM(string audioName) // ✨ 新增
ResumeAllBGM()              // ✨ 新增
```

---

## 注意事项

⚠️ **重要提示：**

1. **恢复前必须暂停**
   - 如果BGM未被暂停直接调用Resume，会产生UnPause()调用但无效果
   - 建议在Resume前检查BGM状态

2. **暂停后不会自动停止**
   - 暂停的BGM会继续占用AudioSource资源
   - 如果不再需要该BGM，应该调用Stop而不是Pause

3. **与Time.timeScale配合**
   - 如果设置了`Time.timeScale = 0`（暂停游戏时间）
   - AudioSource不会受影响，BGM会继续播放
   - 需要同时调用PauseAllBGM()来暂停音乐

---

## 更新日志

**版本 2.1 新增功能：**
- ✅ 暂停单个BGM: `PauseBGM(string audioName)`
- ✅ 暂停所有BGM: `PauseAllBGM()`
- ✅ 恢复单个BGM: `ResumeBGM(string audioName)`
- ✅ 恢复所有BGM: `ResumeAllBGM()`
- ✅ 更新Example.cs展示用法
- ✅ 完整文档说明

---

**版本：** 2.1  
**日期：** 2025年11月12日  
**状态：** ✅ 完成并已测试

享受暂停BGM的新功能！ 🎵
