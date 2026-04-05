using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    public AudioClip jumpClip;
    public AudioClip coinClip;
    public AudioClip stompClip;
    public AudioClip deathClip;
    public AudioClip blockClip;
    public AudioClip clearClip;
    public AudioClip damageClip;
    public AudioClip powerUpClip;
    public AudioClip bgmClip;

    private AudioSource audioSource;
    private AudioSource bgmSource;
    private bool bgmStarted;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        audioSource = gameObject.AddComponent<AudioSource>();

        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.loop = true;
        bgmSource.volume = 0.5f;
    }

    void Update()
    {
        // ブラウザのオーディオ制限対策：ユーザー操作後にBGMを開始
        if (!bgmStarted && bgmClip != null)
        {
            // 何かしらの入力があったらBGMを再生
            if (UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.anyKey.isPressed
                || (UnityEngine.InputSystem.Mouse.current != null && UnityEngine.InputSystem.Mouse.current.leftButton.isPressed)
                || (UnityEngine.InputSystem.Touchscreen.current != null && UnityEngine.InputSystem.Touchscreen.current.primaryTouch.press.isPressed))
            {
                StartBGM();
            }
        }

        // BGMが停止していたら再開（ブラウザのタブ切り替え等で止まる場合）
        if (bgmStarted && bgmClip != null && !bgmSource.isPlaying && bgmSource.enabled)
        {
            bgmSource.Play();
        }
    }

    void StartBGM()
    {
        if (bgmStarted) return;
        bgmStarted = true;
        bgmSource.clip = bgmClip;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        bgmSource.Stop();
        bgmStarted = false;
        bgmSource.enabled = false; // 自動再開を防ぐ
    }

    public void PlayJump()  { Play(jumpClip); }
    public void PlayCoin()  { Play(coinClip); }
    public void PlayStomp() { Play(stompClip); }
    public void PlayDeath() { Play(deathClip); }
    public void PlayBlock() { Play(blockClip); }
    public void PlayClear() { Play(clearClip); }
    public void PlayPowerUp() { Play(powerUpClip); }
    public void PlayDamage() { Play(damageClip); }

    void Play(AudioClip clip)
    {
        if (clip != null)
            audioSource.PlayOneShot(clip);
    }
}
