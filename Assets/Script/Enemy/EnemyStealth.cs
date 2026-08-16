using UnityEngine;
using UnityEngine.InputSystem;

public class EnemyStealth : Enemy
{
    [SerializeField] ParticleSystem effectSmoke;
    [SerializeField] GameObject stealthSmokeEffect;
 
    protected override void Update()
    {
        base.Update();

        if(Keyboard.current.yKey.wasPressedThisFrame)
        {
            if(effectSmoke.isPlaying)
            {
                EnableSmoke(false);
            }
            else
            {
                EnableSmoke(true);
                
            }
        }
    }

    public void EnableSmoke(bool b)
    {
        if (b)
        {
            effectSmoke.Play();
            stealthSmokeEffect.SetActive(true);
        }
        else
        {
            effectSmoke.Stop();
            stealthSmokeEffect.SetActive(false);
        }
    }
}
