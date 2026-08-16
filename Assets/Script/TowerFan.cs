using UnityEngine;
using UnityEngine.InputSystem; // Bắt buộc phải gọi thư viện này

public class TowerFan : Tower
{
   [SerializeField] GameObject SignQuad;

    protected override void Start()
    {
        base.Start();
        SignQuad.SetActive(false);
        SoundManager.instance.PlaySFXWind();
    }
}