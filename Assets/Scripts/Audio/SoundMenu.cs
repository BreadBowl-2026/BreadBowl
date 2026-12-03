using UnityEngine;
using UnityEngine.UI;

public class SoundMenu : MonoBehaviour
{
    [Header("Master Volume")]
    [SerializeField] private Toggle masterToggle;
    [SerializeField] private Slider masterSlider;

    [Header("Music Volume")]
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private Slider musicSlider;

    [Header("SFX Volume")]
    [SerializeField] private Toggle sfxToggle;
    [SerializeField] private Slider sfxSlider;

    [Header("Dough Volume")]
    [SerializeField] private Toggle doughToggle;
    [SerializeField] private Slider doughSlider;


    private void Awake()
    {
        // Music
        masterToggle.isOn = !AudioManager.Instance.masterMuted;
        masterToggle.onValueChanged.AddListener((value) => AudioManager.Instance.SetMasterMuted(value));
        masterSlider.value = AudioManager.Instance.masterVolume;
        masterSlider.onValueChanged.AddListener((value) => AudioManager.Instance.SetMasterVolume(value));

        // Music
        musicToggle.isOn = !AudioManager.Instance.musicMuted;
        musicToggle.onValueChanged.AddListener((value) => AudioManager.Instance.SetMusicMuted(value));
        musicSlider.value = AudioManager.Instance.musicVolume;        
        musicSlider.onValueChanged.AddListener((value) => AudioManager.Instance.SetMusicVolume(value));

        // SFX
        sfxToggle.isOn = !AudioManager.Instance.sfxMuted;
        sfxToggle.onValueChanged.AddListener((value) => AudioManager.Instance.SetSFXMuted(value));
        sfxSlider.value = AudioManager.Instance.sfxVolume;        
        sfxSlider.onValueChanged.AddListener((value) => AudioManager.Instance.SetSFXVolume(value));

        // Dough
        doughToggle.isOn = !AudioManager.Instance.doughMuted;
        doughToggle.onValueChanged.AddListener((value) => AudioManager.Instance.SetDoughMuted(value));
        doughSlider.value = AudioManager.Instance.doughVolume;
        doughSlider.onValueChanged.AddListener((value) => AudioManager.Instance.SetDoughVolume(value));
    }

    public void OpenMenu()
    {
        gameObject.SetActive(true);
    }

    public void CloseMenu()
    {
        gameObject.SetActive(false);
    }
}
