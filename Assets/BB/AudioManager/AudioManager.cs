using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System.Security.Cryptography;

public class AudioManager : MonoBehaviour
{
    public AudioClipTable audioClipTable;

    public AudioSource effectsSource, effectsSourceTool, effectsSourceObj;
    public AudioSource musicSource;

    private static AudioManager instance = null;

    private Dictionary<AudioClipId, AudioClip> audioClipDict;

    public static AudioManager Instance
    {
        get { return instance; }
    }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;

            //audioClipDict = AudioClipTable.Instance.GetDictionary();
            audioClipDict = audioClipTable.GetDictionary();
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(gameObject);
    }

    public void SetMusicEnable(bool enabled)
    {
        musicSource.mute = !enabled;
    }

    public void GetMusicValue(float value)
    {
        musicSource.volume = value;
    }

    public void SetEffectEnable(bool enabled)
    {
        effectsSource.mute = !enabled;
        effectsSourceTool.mute = !enabled;
        effectsSourceObj.mute = !enabled;
    }

    public void GetEffectValue(float value)
    {
        effectsSource.volume = value;
    }

    public void StopMusic()
    {
        if (musicSource)
            musicSource.Stop();
    }

    public void StopEffect()
    {
        if (effectsSource)
            effectsSource.Stop();
    }

    public Tween CrossOut(float duration, bool stop = false)
    {
        return DOTween.To(() => musicSource.volume, (value) => musicSource.volume = value, 0f, duration)
            .OnComplete(() =>
            {
                if (stop) musicSource.Stop();
            });
    }

    public Tween CrossIn(float duration)
    {
        musicSource.Play();
        return DOTween.To(() => musicSource.volume, (value) => musicSource.volume = value, 1f, duration);
    }

    public void CrossInCoroutine(float duration)
    {
        StartCoroutine(AudioHelper.FadeIn(musicSource, duration));
    }

    public void PauseMusic()
    {
        if (musicSource)
            musicSource.Pause();
    }

    public static void Play_SFX(AudioClipId key)
    {
        instance.PlaySFX(key);
    }

    //#if UNITY_EDITOR
    public void PlaySFX(AudioClipId key)
    {
        if (audioClipDict.ContainsKey(key))
        {
            //Debug.Log("Play sfx: " + key);
            PlaySFX(audioClipDict[key]);
        }
        else
        {
            Debug.LogWarning("Audio Clip key " + key + " is not exist");
        }
    }

    public void PlayMusic(AudioClipId key, bool forceReplay = false)
    {
        if (audioClipDict.ContainsKey(key))
        {
            //Debug.Log("Play music: " + key);
            PlayMusic(audioClipDict[key], forceReplay);
        }
        else
        {
            Debug.LogWarning("Audio Clip key " + key + " is not exist");
        }
    }
    //#else
    //    //public void PlaySFX(AudioClipId key)
    //    //{
    //    //    PlaySFX(audioClipDict[key]);
    //    //}

    //    //public void PlayMusic(AudioClipId key)
    //    //{
    //    //    PlayMusic(audioClipDict[key]);
    //    //}

    //#endif

    public AudioClip GetAudioClip(AudioClipId key)
    {
        if (audioClipDict.ContainsKey(key))
        {
            AudioClip clip = audioClipDict[key];
            return clip;
        }
        else
        {
            Debug.LogWarning("Audio Clip key " + key + " is not exist");
            return null;
        }
    }
    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        effectsSource.PlayOneShot(clip);
    }

    public void PlayMusic(AudioClip clip, bool forceReplay = false)
    {
        if (musicSource.isPlaying && !forceReplay) return;
        musicSource.clip = clip;
        musicSource.Play();
    }

    public void PlayMusic(AudioSource audioSource, AudioClip clip, bool isLoop = true)
    {
        if (clip == null) return;
        Debug.Log("check call here 139");
        audioSource.loop = isLoop;
        audioSource.clip = clip;
        audioSource.Play();
    }

    public void PlaySFX(AudioSource audioSource, AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }

    public void StopSound(AudioSource audioSource)
    {
        if (audioSource.isPlaying)
        {
            Debug.Log("check 139139 stop sound");
            audioSource.Stop();
        }
    }
    public void PauseSound(AudioSource audioSource)
    {
        if (audioSource.isPlaying)
        {
            audioSource.Pause();
        }
    }
    public void PlaySoundVfxRepeated(float timePlay, float timeRepeat, AudioClipId id)
    {
        StartCoroutine(OnPlaySoundVfxRepeated(timePlay, timeRepeat, id));
    }
    protected IEnumerator OnPlaySoundVfxRepeated(float timePlay, float timeRepeat, AudioClipId id)
    {
        float elapsedTime = 0f;

        while (elapsedTime < timePlay)
        {
            PlaySFX(id);
            yield return new WaitForSeconds(timeRepeat);
            elapsedTime += timeRepeat;
        }
        StopEffect();
    }
}