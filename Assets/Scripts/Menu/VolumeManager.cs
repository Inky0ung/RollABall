using UnityEngine;
using UnityEngine.UI;

public class VolumeManager : MonoBehaviour
{
    [Header("Components")]
    public AudioSource audioSource; 
    public Slider volumeSlider;     
    
    private const string VolumeKey = "MusicVolume"; 

    void Start()
    {
        if (audioSource != null && volumeSlider != null)
        {
            float savedVolume = PlayerPrefs.GetFloat(VolumeKey, 0.5f);
            
            volumeSlider.value = savedVolume;
            
            audioSource.volume = savedVolume;
            
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }
    }

    public void SetVolume(float value)
    {
        if (audioSource != null)
        {
            audioSource.volume = value; 
        }
        
        PlayerPrefs.SetFloat(VolumeKey, value);
        
        PlayerPrefs.Save(); 
    }
}