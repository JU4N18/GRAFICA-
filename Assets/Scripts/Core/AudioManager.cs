using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Audio Clips - Music")]
    public AudioClip backgroundMusic;
    public AudioClip medievalHappyMusic;
    public AudioClip medievalFolkMusic;

    [Header("Audio Clips - SFX")]
    public AudioClip playerAttackSound;
    public AudioClip enemyDeathSound;
    public AudioClip itemPickupSound;
    public AudioClip shieldSound;
    public AudioClip footstepsSound;
    public AudioClip footstepsGrassSound;
    public AudioClip vocalSound;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        PlayBackgroundMusic();
    }

    public void PlayBackgroundMusic()
    {
        if (musicSource != null && backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void PlayPlayerAttack()
    {
        PlaySFX(playerAttackSound);
    }

    public void PlayEnemyDeath()
    {
        PlaySFX(enemyDeathSound);
    }

    public void PlayItemPickup()
    {
        PlaySFX(itemPickupSound);
    }

    // Método para reproducir sonidos personalizados
    public void PlaySound(AudioClip clip, float volume = 1f)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip, volume);
        }
    }
}