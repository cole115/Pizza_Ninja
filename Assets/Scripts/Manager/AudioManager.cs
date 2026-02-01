using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public static AudioManager Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject AM = new GameObject("AudioManager");
                instance = AM.AddComponent<AudioManager>();
                DontDestroyOnLoad(AM);
            }
            return instance;
        }
    }

    private void Awake()
    {
        // Singleton pattern
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
            Destroy(gameObject);
    }

    [SerializeField]
    private AudioMixer audioMixer;

    public AudioSource bgmAudioSource;
    public AudioSource sfxAudioSource;

    public AudioClip mainBgm;
    public AudioClip gameBgm;

    public AudioClip buttonClick;
    public AudioClip enemyHit;

    public float fadeInDuration = 3.0f;
    public float fadeOutDuration = 10.0f;

    Coroutine bgmCoroutine;
    AudioClip currentBgm;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        string sceneName = scene.name;

        if (sceneName == "MainMenu" || sceneName == "StageSelect" || sceneName == "Setting")
            PlayBgm(mainBgm);
        else
            PlayBgm(gameBgm);
    }

    private void PlayBgm(AudioClip bgmClip)
    {
        if (bgmClip != currentBgm)
        {
            currentBgm = bgmClip;
            bgmAudioSource.clip = bgmClip;
            bgmAudioSource.Play();
        }

        if (bgmCoroutine == null)
        {
            bgmCoroutine = StartCoroutine(LoopBgm());
        }
    }

    public IEnumerator LoopBgm()
    {
        while (true)
        {
            if (!bgmAudioSource.isPlaying)
            {
                bgmAudioSource.Play();
            }

            float remainingTime = bgmAudioSource.clip.length - bgmAudioSource.time - fadeOutDuration;
            if (remainingTime > 0)
            {
                yield return new WaitForSecondsRealtime(remainingTime);
            }

            yield return StartCoroutine(FadeOutCoroutine());

            bgmAudioSource.time = 0;
            bgmAudioSource.Play();

            yield return StartCoroutine(FadeInCoroutine());
        }
    }

    IEnumerator FadeOutCoroutine()
    {
        float startVolume = bgmAudioSource.volume;
        for (float t = 0; t < fadeOutDuration; t += Time.unscaledDeltaTime)
        {
            bgmAudioSource.volume = Mathf.Lerp(startVolume, 0, t / fadeOutDuration);
            yield return null;
        }
        bgmAudioSource.volume = 0;
        bgmAudioSource.Stop();
    }

    IEnumerator FadeInCoroutine()
    {
        float endVolume = 1.0f;
        bgmAudioSource.volume = 0;
        bgmAudioSource.Play();
        for (float t = 0; t < fadeInDuration; t += Time.unscaledDeltaTime)
        {
            bgmAudioSource.volume = Mathf.Lerp(0, endVolume, t / fadeInDuration);
            yield return null;
        }
        bgmAudioSource.volume = endVolume;
    }

    public void StopBgm()
    {
        bgmAudioSource.Stop();
        if (bgmCoroutine != null)
        {
            StopCoroutine(bgmCoroutine);
            bgmCoroutine = null;
        }
    }

    public void PlayButtonSound()
    {
        sfxAudioSource.clip = buttonClick;
        sfxAudioSource.Play();
    }

    public void PlayEnemyHit()
    {
        sfxAudioSource.clip = enemyHit;
        sfxAudioSource.Play();
    }

    public float currBgmVolume;
    public void SetBgmVolume(float volume)
    {
        audioMixer.SetFloat("BGM", Mathf.Log10(volume) * 20);
        currBgmVolume = volume;
    }

    public float currSfxVolume;
    public void SetSfxVolume(float volume)
    {
        audioMixer.SetFloat("SFX", Mathf.Log10(volume) * 20);
        currSfxVolume = volume;
    }
}