using DSGameUtils.Pools;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class SoundEffectManager
{
    public static GameObjectPool audioSourcePool;
    public static GameObjectPool dontDestroyAudioSourcePool;
    public static void PlaySound(AudioClip audioClip, float volume = 1f, bool dontDestroyOnLoad = false)
    {
        if (!audioClip) return;

        GameObject audioSourceObject;
        if (dontDestroyOnLoad)
        {
            audioSourceObject = GameObjectPool.GetOrCreatePooledGameObject(Resources.Load<GameObject>("SoundEffectObject"), ref dontDestroyAudioSourcePool);
            GameObject.DontDestroyOnLoad(audioSourceObject);
        }
        else
        {
            audioSourceObject = GameObjectPool.GetOrCreatePooledGameObject(Resources.Load<GameObject>("SoundEffectObject"), ref audioSourcePool);
        }
        AudioSource audioSource = audioSourceObject.GetComponent<AudioSource>();
        audioSource.PlayOneShot(audioClip, volume);
    }
    public static void PlaySound(params AudioClip[] randomAudioClips)
    {
        PlaySound(randomAudioClips[Random.Range(0, randomAudioClips.Length - 1)], 1f, false);
    }
    public static void PlaySound(AudioClip[] randomAudioClips, float volume, bool dontDestroyOnLoad = false)
    {
        PlaySound(randomAudioClips[Random.Range(0, randomAudioClips.Length - 1)], volume, dontDestroyOnLoad);
    }
    
    [RuntimeInitializeOnLoadMethod]
    private static void Initialize()
    {
        SceneManager.activeSceneChanged += (scene, scene2) => { audioSourcePool?.Clear(); };
#if UNITY_EDITOR
        EditorApplication.playModeStateChanged += (state) => { dontDestroyAudioSourcePool?.Clear(); };
#endif
    }
}
