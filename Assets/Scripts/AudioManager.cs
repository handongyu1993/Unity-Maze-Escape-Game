using UnityEngine;

namespace MazeEscape
{
    public class AudioManager : MonoBehaviour
    {
        [Header("Audio Sources")]
        [SerializeField] private AudioSource m_MusicSource;
        [SerializeField] private AudioSource m_SfxSource;
        
        [Header("Audio Clips")]
        [SerializeField] private AudioClip m_BackgroundMusic;
        [SerializeField] private AudioClip m_LevelCompleteSound;
        [SerializeField] private AudioClip m_GameOverSound;
        [SerializeField] private AudioClip m_ButtonClickSound;
        [SerializeField] private AudioClip m_FootstepSound;
        
        [Header("Settings")]
        [SerializeField] private float m_MusicVolume = 0.7f;
        [SerializeField] private float m_SfxVolume = 0.8f;
        [SerializeField] private bool m_MusicEnabled = true;
        [SerializeField] private bool m_SfxEnabled = true;
        
        public static AudioManager Instance { get; private set; }
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeAudio();
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        private void InitializeAudio()
        {
            if (m_MusicSource == null)
            {
                m_MusicSource = gameObject.AddComponent<AudioSource>();
                m_MusicSource.loop = true;
                m_MusicSource.volume = m_MusicVolume;
            }
            
            if (m_SfxSource == null)
            {
                m_SfxSource = gameObject.AddComponent<AudioSource>();
                m_SfxSource.volume = m_SfxVolume;
            }
            
            LoadAudioSettings();
        }
        
        public void PlayBackgroundMusic()
        {
            if (m_MusicEnabled && m_BackgroundMusic != null)
            {
                m_MusicSource.clip = m_BackgroundMusic;
                m_MusicSource.Play();
            }
        }
        
        public void StopBackgroundMusic()
        {
            m_MusicSource.Stop();
        }
        
        public void PlayLevelCompleteSound()
        {
            PlaySfx(m_LevelCompleteSound);
        }
        
        public void PlayGameOverSound()
        {
            PlaySfx(m_GameOverSound);
        }
        
        public void PlayButtonClickSound()
        {
            PlaySfx(m_ButtonClickSound);
        }
        
        public void PlayFootstepSound()
        {
            PlaySfx(m_FootstepSound);
        }
        
        public void PlaySfx(AudioClip clip)
        {
            if (m_SfxEnabled && clip != null && m_SfxSource != null)
            {
                m_SfxSource.PlayOneShot(clip);
            }
        }
        
        public void SetMusicVolume(float volume)
        {
            m_MusicVolume = Mathf.Clamp01(volume);
            m_MusicSource.volume = m_MusicVolume;
            SaveAudioSettings();
        }
        
        public void SetSfxVolume(float volume)
        {
            m_SfxVolume = Mathf.Clamp01(volume);
            m_SfxSource.volume = m_SfxVolume;
            SaveAudioSettings();
        }
        
        public void SetMusicEnabled(bool enabled)
        {
            m_MusicEnabled = enabled;
            if (!enabled)
            {
                StopBackgroundMusic();
            }
            else
            {
                PlayBackgroundMusic();
            }
            SaveAudioSettings();
        }
        
        public void SetSfxEnabled(bool enabled)
        {
            m_SfxEnabled = enabled;
            SaveAudioSettings();
        }
        
        private void LoadAudioSettings()
        {
            m_MusicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.7f);
            m_SfxVolume = PlayerPrefs.GetFloat("SfxVolume", 0.8f);
            m_MusicEnabled = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;
            m_SfxEnabled = PlayerPrefs.GetInt("SfxEnabled", 1) == 1;
            
            m_MusicSource.volume = m_MusicVolume;
            m_SfxSource.volume = m_SfxVolume;
        }
        
        private void SaveAudioSettings()
        {
            PlayerPrefs.SetFloat("MusicVolume", m_MusicVolume);
            PlayerPrefs.SetFloat("SfxVolume", m_SfxVolume);
            PlayerPrefs.SetInt("MusicEnabled", m_MusicEnabled ? 1 : 0);
            PlayerPrefs.SetInt("SfxEnabled", m_SfxEnabled ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}