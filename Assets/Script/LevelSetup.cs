using System.Collections.Generic;
using UnityEngine;

public class LevelSetup : MonoBehaviour
{
    [SerializeField] List<GameObject> ExtraToDelete;
    [SerializeField] List<GameObject> PortalAndCastle;


    public void DeleteObject()
    {
        if(CameraController.instance==null) return;
        
        for(int i = ExtraToDelete.Count-1; i >= 0; i--)
        {
            Destroy(ExtraToDelete[i]);
        }
        ExtraToDelete.Clear();

        for(int i=PortalAndCastle.Count-1;i>=0;i--)
            Destroy(PortalAndCastle[i]);
        PortalAndCastle.Clear();

        Destroy(gameObject);
    } 



}
