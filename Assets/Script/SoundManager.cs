using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;
    AudioSource Source_BackGround;
    public Transform parent;
    public AudioSource[] audioSources;
    [SerializeField]  AudioClip sourceMenu_background;
    [SerializeField] AudioClip sourceFight_Background;


    [Header("Audio Mixer Setup")]
    public AudioMixer mainMixer; 
    public AudioMixer vfxMixer;
    public AudioMixerGroup vfxMixerGroup;
   

    AudioShoot audioShoot;
    void Awake()
    {
        if (instance == null)
        {
            instance=this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
    }

    void Start()
    {
        Source_BackGround=GetComponent<AudioSource>();
        Source_BackGround.Play();

        audioSources=parent.GetComponentsInChildren<AudioSource>();
        PlayAudioBg();

        audioShoot=GetComponentInChildren<AudioShoot>();
    }

    // Update is called once per frame
    public void PlayAudioClick() => audioSources[1].Play();
    public void PlayAudioHover() => audioSources[0].Play();
    public void PlayAudioPound() => audioSources[2].Play();
    public void PlayPlaceObject() => audioSources[3].Play();
    

    public void PlaySFXShootCrossBow() =>audioShoot.PlayAudioForShotVFX(audioSources[4].clip);
    public void PlaySFXShootCanonBow() =>audioShoot.PlayAudioForShotVFX(audioSources[5].clip);
    public void PlaySFX_BOOM() =>audioShoot.PlayAudioForShotVFX(audioSources[6].clip);
    public void PlaySFXEnemyDie() => audioShoot.PlayAudioForShotVFX(audioSources[7].clip);
    public void PlaySFXTowerMachine() => audioShoot.PlayAudioForShotVFX(audioSources[8].clip);
    public void PlaySFXHarpoonMachine() => audioShoot.PlayAudioForShotVFX(audioSources[9].clip);
    public void PlaySFXHammerSmashing() => audioShoot.PlayAudioForShotVFX(audioSources[10].clip);
    public void PlaySFXWind() => audioShoot.PlayAudioForShotVFX(audioSources[11].clip);
    public void PLayAudioFight() => PlayAudioFollowAudioClip(sourceFight_Background);
    public void PlayAudioBg() => PlayAudioFollowAudioClip(sourceMenu_background);
    
    public void PlayAudioFollowAudioClip(AudioClip audioClip)
    {
        Source_BackGround.clip=audioClip;
        Source_BackGround.Play();
    }


    public void SetMasterVolume(float sliderValue)
    {
        float dB = Mathf.Log10(sliderValue) * 20; 
        mainMixer.SetFloat("MasterVolume", dB); 
    }

    public void SetVfxVoluume(float sliderValue)
    {
        float dB = Mathf.Log10(sliderValue) * 20; 
        vfxMixer.SetFloat("VfxExposed", dB); 
    }
}
