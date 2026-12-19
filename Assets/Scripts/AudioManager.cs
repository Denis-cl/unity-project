using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// Централизованный аудиоменеджер (Singleton). Все звуки играют ЧЕРЕЗ НЕГО —
/// прямых вызовов Play() в скриптах нет. Разводка по группам микшера:
/// SFX — игровые события, UI — кнопки, Music — фон (зациклен).
/// Pitch рандомизируется для всех SFX (анти-«замыливание»).
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Mixer")]
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private string masterParam = "MasterVolume";
    [SerializeField] private string musicParam = "MusicVolume";
    [SerializeField] private string sfxParam = "SFXVolume";
    [SerializeField] private string uiParam = "UIVolume";

    [Header("Источники (добавь 3 AudioSource на этот объект!)")]
    [SerializeField] private AudioSource sfxSource;     // Output = SFX
    [SerializeField] private AudioSource uiSource;      // Output = UI
    [SerializeField] private AudioSource musicSource;   // Output = Music

    [Header("Клипы (перетащи сюда)")]
    [SerializeField] private AudioClip coinClip;
    [SerializeField] private AudioClip coinBigClip;
    [SerializeField] private AudioClip damageClip;
    [SerializeField] private AudioClip explosionClip;
    [SerializeField] private AudioClip healClip;
    [SerializeField] private AudioClip healTickClip;
    [SerializeField] private AudioClip shieldClip;
    [SerializeField] private AudioClip recordClip;
    [SerializeField] private AudioClip clickClip;

    [Header("Вариативность")]
    [SerializeField, Range(0f, 0.3f)] private float pitchVariation = 0.1f;

    private void Awake()
    {
        Instance = this;
        musicSource.loop = true;
        if (musicSource.clip != null) musicSource.Play();
    }

    // --- SFX (с рандомизацией pitch) ---
    private void PlaySFX(AudioClip clip, float volume = 1f, float pitchMin = 0f, float pitchMax = 0f)
    {
        if (clip == null) return;
        float var = Random.Range(-pitchVariation, pitchVariation);
        sfxSource.pitch = 1f + Mathf.Clamp(var, pitchMin, pitchMax);
        sfxSource.PlayOneShot(clip, volume);
    }

    public void PlayCoin() => PlaySFX(coinClip);
    public void PlayCoinBig() => PlaySFX(coinBigClip, 1f, -0.2f, 0f);  // ниже = «тяжелее»
    public void PlayDamage() => PlaySFX(damageClip);
    public void PlayExplosion() => PlaySFX(explosionClip);
    public void PlayHeal() => PlaySFX(healClip);
    public void PlayHealTick() => PlaySFX(healTickClip, 0.5f);
    public void PlayShield() => PlaySFX(shieldClip);
    public void PlayRecord() => PlaySFX(recordClip, 1f);              // без вариативности — событие уникально
    public void PlayClick()                                                     // UI — через uiSource
    {
        if (clickClip == null) return;
        uiSource.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        uiSource.PlayOneShot(clickClip, 0.7f);
    }

    // --- Громкости (логарифмическая шкала дБ) ---
    public void SetMaster(float v) => SetVol(masterParam, v);
    public void SetMusic(float v) => SetVol(musicParam, v);
    public void SetSFX(float v) => SetVol(sfxParam, v);
    public void SetUI(float v) => SetVol(uiParam, v);

    private void SetVol(string param, float linear)
    {
        mixer.SetFloat(param, linear > 0.001f ? Mathf.Log10(linear) * 20f : -80f);
    }
}