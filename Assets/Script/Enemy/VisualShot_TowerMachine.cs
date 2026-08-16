using System.Collections;
using UnityEngine;

public class VisualShot_TowerMachine : MonoBehaviour
{
    [SerializeField] Gunbarrel_TowerMachineGun[] gunbarrel_TowerMachineGuns;
    
    [Header("Recoil References")]
    [SerializeField] Transform[] gunbarrel_ref;
    
    [Header("Recoil Settings")]
    [SerializeField] float recoilDistance = 0.2f; 
    [SerializeField] float recoilTime = 0.05f;   
    [SerializeField] float returnTime = 0.1f;    

    private Vector3[] originalLocalPositions; 
    int idx = 0;

    void Start()
    {
        
        originalLocalPositions = new Vector3[gunbarrel_ref.Length];
        for (int i = 0; i < gunbarrel_ref.Length; i++)
        {
            originalLocalPositions[i] = gunbarrel_ref[i].localPosition;
        }
    }

    public void Shot(Vector3 pos)
    {
     
        gunbarrel_TowerMachineGuns[idx].setUp(pos);
        SoundManager.instance.PlaySFXTowerMachine();
        StartCoroutine(DoRecoil(gunbarrel_ref[idx], originalLocalPositions[idx]));
        
        idx++;
        if (idx >= gunbarrel_TowerMachineGuns.Length)
            idx = 0;
    }

    private IEnumerator DoRecoil(Transform barrel, Vector3 originalLocalPos)
    {
       
        Vector3 recoilLocalPos = originalLocalPos - new Vector3(0, 0, recoilDistance);

        float timeElapsed = 0f;

        while (timeElapsed < recoilTime)
        {
            timeElapsed += Time.deltaTime;
            float t = timeElapsed / recoilTime;
            barrel.localPosition = Vector3.Lerp(originalLocalPos, recoilLocalPos, t);
            yield return null; 
        }
        barrel.localPosition = recoilLocalPos; 

        timeElapsed = 0f;
        while (timeElapsed < returnTime)
        {
            timeElapsed += Time.deltaTime;
            float t = timeElapsed / returnTime;
            barrel.localPosition = Vector3.Lerp(recoilLocalPos, originalLocalPos, t);
            yield return null;
        }
        barrel.localPosition = originalLocalPos;
    }
}