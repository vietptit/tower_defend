using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioShoot : MonoBehaviour
{
   [SerializeField] int numAudioPlayONeFrame=50;
   List<AudioSource>audioSources_pool= new List<AudioSource>();
   Dictionary<AudioClip,int> CountAudioClip= new Dictionary<AudioClip, int>();

    void Start()
    {
        Initialize();
    }

    void Initialize()
    {
        for(int i = 1; i <= numAudioPlayONeFrame; i++)
        {
            GameObject tmp= new GameObject("AudioSource_pool");
            tmp.transform.parent=transform;
            AudioSource aud=tmp.AddComponent<AudioSource>();
            aud.loop=false;
            aud.spatialBlend=0;
            aud.playOnAwake=false;
            aud.outputAudioMixerGroup=SoundManager.instance.vfxMixerGroup;
            audioSources_pool.Add(aud);
        }
    }

    public void PlayAudioForShotVFX(AudioClip audioClip)
    {
        if (!CountAudioClip.ContainsKey(audioClip))
        {
            CountAudioClip[audioClip] = 0;
        }
        else if (CountAudioClip[audioClip] >= 10) 
        {
            return;
        }
        
        AudioSource audioSource = GetAudioSource();
        if (audioSource != null)
        {
            audioSource.clip = audioClip;
            audioSource.Play();
            
            CountAudioClip[audioClip]++;
            StartCoroutine(ReleaseAudioRoutine(audioSource, audioClip));
        }
    }

    private IEnumerator ReleaseAudioRoutine(AudioSource a, AudioClip clip)
    {
        
        yield return new WaitForSeconds(clip.length);

        
        a.clip = null;

        if (CountAudioClip.ContainsKey(clip) && CountAudioClip[clip] > 0)
        {
            CountAudioClip[clip]--;
        }
    }





    AudioSource GetAudioSource()
    {
        for(int i = 0; i < audioSources_pool.Count; i++)
        {
            if (!audioSources_pool[i].isPlaying)
            {
                return audioSources_pool[i];
            }
        }

        Debug.Log("no find audiosource");
        return null;
    }

}
