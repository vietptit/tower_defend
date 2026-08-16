using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("Kéo thả Slider vào đây")]
    public Slider moveSpeedSlider;
    public Slider panSpeedSlider;
    public Slider zoomSpeedSlider;
    public Slider audioBackGroundSlider;
    public Slider audioVFXSlider;
  
    private const string MOVE_SPEED_KEY = "MoveSpeedSetting";
    private const string PAN_SPEED_KEY = "PanSpeedSetting";
    private const string ZOOM_SPEED_KEY="ZoomSpeedSetting";
    private const string AUDIO_BACKGR_KEY="Audio_BG_Setting";
    private const string AUDIO_VFX_KEY="Audio_VFX_KEY";
    void OnEnable()
    {
       
        float savedMoveSpeed = PlayerPrefs.GetFloat(MOVE_SPEED_KEY, 0.5f);
        float savedPanSpeed = PlayerPrefs.GetFloat(PAN_SPEED_KEY, 0.7f);
        float saveZoomSpeed= PlayerPrefs.GetFloat(ZOOM_SPEED_KEY,1f);
        float saveAuBG=PlayerPrefs.GetFloat(AUDIO_BACKGR_KEY,0.5f);
        float saveaudioVFX=PlayerPrefs.GetFloat(AUDIO_VFX_KEY,0.5f);

        if (moveSpeedSlider != null)
        {
            moveSpeedSlider.value = savedMoveSpeed; 
            moveSpeedSlider.onValueChanged.Invoke(savedMoveSpeed);
            moveSpeedSlider.onValueChanged.AddListener(SaveMoveSpeed);
        }

        if (panSpeedSlider != null)
        {
            panSpeedSlider.value = savedPanSpeed;
            panSpeedSlider.onValueChanged.Invoke(savedPanSpeed);
            panSpeedSlider.onValueChanged.AddListener(SavePanSpeed);
        }

        if (zoomSpeedSlider != null)
        {
            zoomSpeedSlider.value=saveZoomSpeed;
            zoomSpeedSlider.onValueChanged.Invoke(saveZoomSpeed);
            zoomSpeedSlider.onValueChanged.AddListener(SaveZoomSpeed);
        }

        if (audioBackGroundSlider != null)
        {
            audioBackGroundSlider.value=saveAuBG;
            audioBackGroundSlider.onValueChanged.Invoke(saveAuBG);
            audioBackGroundSlider.onValueChanged.AddListener(SaveAudiBG);
        }

        if (audioVFXSlider != null)
        {
            audioVFXSlider.value=saveaudioVFX;
            audioVFXSlider.onValueChanged.Invoke(saveaudioVFX);
            audioVFXSlider.onValueChanged.AddListener(SaveAudiVFX);


            // audioVFXSlider2.value=saveaudioVFX;
            // audioVFXSlider2.onValueChanged.Invoke(saveaudioVFX);
            // audioVFXSlider2.onValueChanged.AddListener(SaveAudiVFX);
        }
    }


    private void SaveMoveSpeed(float value)
    {
        PlayerPrefs.SetFloat(MOVE_SPEED_KEY, value);
        PlayerPrefs.Save(); 
    }

    private void SavePanSpeed(float value)
    {
        PlayerPrefs.SetFloat(PAN_SPEED_KEY, value);
        PlayerPrefs.Save();
    }

    private void SaveZoomSpeed(float value)
    {
        PlayerPrefs.SetFloat(ZOOM_SPEED_KEY,value);
        PlayerPrefs.Save();    
    }

    private void SaveAudiBG(float value)
    {
        PlayerPrefs.SetFloat(AUDIO_BACKGR_KEY,value);
        PlayerPrefs.Save();    
    }

    private void SaveAudiVFX(float value)
    {
        PlayerPrefs.SetFloat(AUDIO_VFX_KEY,value);
        PlayerPrefs.Save();    
    }
}