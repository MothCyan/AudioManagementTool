using System.Collections;
using System.Collections.Generic;
using AudioManagement;
using Unity.VisualScripting;
using UnityEngine;

public class Example : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        var audioManager = AudioManager.Instance;
        audioManager.PlayBGM("TestBGM");
    }
    public void PlaySFXExample()
    {
        var audioManager = AudioManager.Instance;
        audioManager.PlaySFX("TestSFX");
    }
    public void PauseBGMExample()
    {
        var audioManager = AudioManager.Instance;
        audioManager.PauseAllBGM();  // ✅ 暂停所有BGM
    }
    public void ResumeBGMExample()
    {
        var audioManager = AudioManager.Instance;
        audioManager.ResumeAllBGM();  // ✅ 恢复所有BGM
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
