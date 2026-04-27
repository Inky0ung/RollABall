using UnityEngine;

namespace Menu
{
    public class GraphicsManager : MonoBehaviour
    {
        private const string QualityKey = "GraphicsQuality";

        void Start()
        {
            int savedQuality = PlayerPrefs.GetInt(QualityKey, 2);
            ApplyQuality(savedQuality);
        }
        
        public void SetQualityLow()
        {
            ApplyQuality(0); 
        }

        public void SetQualityMedium()
        {
            ApplyQuality(1); 
        }

        public void SetQualityHigh()
        {
            ApplyQuality(2); 
        }
        
        private void ApplyQuality(int qualityIndex)
        {
            QualitySettings.SetQualityLevel(qualityIndex);

            PlayerPrefs.SetInt(QualityKey, qualityIndex);
            PlayerPrefs.Save();
        }
    }
}