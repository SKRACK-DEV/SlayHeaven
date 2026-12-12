using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Audio;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Game";
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider textSizeSlider;
    [SerializeField] private TMP_Text previewText;

    private void Start()
    {
        float music = PlayerPrefs.GetFloat("musicVol", 0.8f);
        float size = PlayerPrefs.GetFloat("textSize", 36f);
        
        volumeSlider.value = music;
        textSizeSlider.value = size;
        ApplyMusic(music);
        ApplyTextSize(size);

        volumeSlider.onValueChanged.AddListener(ApplyMusic);
        textSizeSlider.onValueChanged.AddListener(ApplyTextSize);
    }

    private void ApplyMusic(float value)
    {
        float db = Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f;
        mixer.SetFloat("MusicVol", db);
        PlayerPrefs.SetFloat("musicVol", value);
    }

    private void ApplyTextSize(float value)
    {
        previewText.fontSize = value;
        PlayerPrefs.SetFloat("textSize", value);
    }
    
    public void OpenOptions()  { optionsPanel.SetActive(true); }

    public void CloseOptions()
    {
        PlayerPrefs.Save();
        optionsPanel.SetActive(false);
    }

    public void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR  //to do edycji p�niej bo to tylko do testowania w editorze, nie potrzebne w final wersji
        UnityEditor.EditorApplication.isPlaying = false;  

#else
            Application.Quit();

#endif

    }
}
