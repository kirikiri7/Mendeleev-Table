using UnityEngine;
using UnityEngine.UI; 

public class SettingsManager : MonoBehaviour
{
    [Header("Ссылки на UI")]
    public Slider speedSlider;
    public Toggle invertToggle;
    public Toggle fullscreenToggle;
    public GameObject settingsPanel; 
    [Header("Ссылки на игровые объекты")]
    public TableCamera tableCamera; 
    private const string PREF_SPEED = "CamSpeed";
    private const string PREF_INVERT = "CamInvert";
    private const string PREF_FULLSCREEN = "AppFullscreen";

    public void ExitApplication()
    {
        Application.Quit();
        Debug.Log("Произошел выход из приложения!");
    }
    void Start()
    {
        float savedSpeed = PlayerPrefs.GetFloat(PREF_SPEED, 10f);
        bool savedInvert = PlayerPrefs.GetInt(PREF_INVERT, 0) == 1; 
        bool savedFullscreen = Screen.fullScreen;
        if (speedSlider != null) speedSlider.value = savedSpeed;
        if (invertToggle != null) invertToggle.isOn = savedInvert;
        if (fullscreenToggle != null) fullscreenToggle.isOn = savedFullscreen;
        ApplySettings(savedSpeed, savedInvert, savedFullscreen);
    }
    public void OnSpeedChanged(float newSpeed)
    {
        if (tableCamera != null)
        {
            tableCamera.moveSpeed = newSpeed;
        }
        PlayerPrefs.SetFloat(PREF_SPEED, newSpeed);
        PlayerPrefs.Save();
    }
    public void OnInvertChanged(bool isInverted)
    {
        if (tableCamera != null)
        {
            tableCamera.invertHorizontal = isInverted;
        }
        PlayerPrefs.SetInt(PREF_INVERT, isInverted ? 1 : 0);
        PlayerPrefs.Save();
    }
    public void OnFullscreenChanged(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt(PREF_FULLSCREEN, isFullscreen ? 1 : 0);
    }
    private void ApplySettings(float speed, bool invert, bool fullscreen)
    {
        if (tableCamera != null)
        {
            tableCamera.moveSpeed = speed;
            tableCamera.invertHorizontal = invert;
        }
        Screen.fullScreen = fullscreen;
    }
    public void ToggleSettingsWindow(bool isOpen)
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(isOpen);
        }
    }
}
