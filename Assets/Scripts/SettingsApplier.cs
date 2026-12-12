using UnityEngine;
using TMPro;
using UnityEngine.Audio;

public class SettingsApplier : MonoBehaviour
{
   [SerializeField] private AudioMixer mixer;  
   [SerializeField] private TMP_Text dialogueText;

   private void Start()
   {
      float music = PlayerPrefs.GetFloat("musicVol", 0.8f);
      mixer.SetFloat("MusicVol", music);
      
      dialogueText.fontSize = PlayerPrefs.GetFloat("textSize", 36f);
   }
}
