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

    private AudioManager audioManager;


    private void Awake()
    {
        audioManager = AudioManager.Instance;

        if (audioManager == null)
        {
            Debug.LogError("No AudioManager instance in the scene. Sound menu will not work properly.");
            return;
        }

        // Music
        masterToggle.isOn = !audioManager.masterMuted;
        masterToggle.onValueChanged.AddListener((value) => audioManager.SetMasterMuted(value));
        masterSlider.value = audioManager.masterVolume;
        masterSlider.onValueChanged.AddListener((value) => audioManager.SetMasterVolume(value));

        // Music
        musicToggle.isOn = !audioManager.musicMuted;
        musicToggle.onValueChanged.AddListener((value) => audioManager.SetMusicMuted(value));
        musicSlider.value = audioManager.musicVolume;        
        musicSlider.onValueChanged.AddListener((value) => audioManager.SetMusicVolume(value));

        // SFX
        sfxToggle.isOn = !audioManager.sfxMuted;
        sfxToggle.onValueChanged.AddListener((value) => audioManager.SetSFXMuted(value));
        sfxSlider.value = audioManager.sfxVolume;        
        sfxSlider.onValueChanged.AddListener((value) => audioManager.SetSFXVolume(value));

        // Dough
        doughToggle.isOn = !audioManager.doughMuted;
        doughToggle.onValueChanged.AddListener((value) => audioManager.SetDoughMuted(value));
        doughSlider.value = audioManager.doughVolume;
        doughSlider.onValueChanged.AddListener((value) => audioManager.SetDoughVolume(value));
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
