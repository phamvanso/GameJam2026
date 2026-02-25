using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource[] sfx;
    [SerializeField] private AudioSource[] bgm;

    [Header("UI Controls")]
    public Slider musicBar;
    public Slider sfxBar;

    private int bgmIndex;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return; // Dừng thực thi các lệnh phía dưới nếu bị hủy
        }
    }

    private void Start()
    {
        // Gán sự kiện cho Slider: Chỉ chạy hàm khi giá trị thay đổi (Tối ưu hơn Update)
        if (musicBar != null)
        {
            musicBar.onValueChanged.AddListener(delegate { SetMusicVolume(); });
            // Khởi tạo giá trị ban đầu
            SetMusicVolume();
        }

        if (sfxBar != null)
        {
            sfxBar.onValueChanged.AddListener(delegate { SetSFXVolume(); });
            SetSFXVolume();
        }

        PlayRandomBGM();
    }

    // Không cần Update() nữa để tiết kiệm CPU

    public void PlaySFX(int _sfxIndex)
    {
        if (_sfxIndex >= 0 && _sfxIndex < sfx.Length)
        {
            sfx[_sfxIndex].Play();
        }
    }

    public void StopSFX(int _index)
    {
        if (_index >= 0 && _index < sfx.Length) sfx[_index].Stop();
    }

    public void PlayRandomBGM()
    {
        if (bgm.Length == 0) return;
        bgmIndex = Random.Range(0, bgm.Length);
        PlayBGM(bgmIndex);
    }

    public void PlayBGM(int _bgmIndex)
    {
        if (_bgmIndex < 0 || _bgmIndex >= bgm.Length) return;

        StopAllBGM();
        bgmIndex = _bgmIndex;
        bgm[bgmIndex].Play();
    }

    public void StopAllBGM()
    {
        foreach (AudioSource source in bgm)
        {
            source.Stop();
        }
    }

    public void SetMusicVolume()
    {
        if (musicBar == null) return;
        foreach (AudioSource source in bgm)
        {
            source.volume = musicBar.value;
        }
    }

    public void SetSFXVolume()
    {
        if (sfxBar == null) return;
        foreach (AudioSource source in sfx)
        {
            source.volume = sfxBar.value;
        }
    }
}