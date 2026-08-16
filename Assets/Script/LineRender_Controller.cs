using System;
using UnityEngine;

public class LineRender_Controller : MonoBehaviour
{   
    [Header("Left setting linerenderer")]
    [SerializeField] Transform RotorLeftFont;
    [SerializeField] Transform RotorLeft;
    [SerializeField] Transform RotorLeft2;
    [SerializeField] Transform RotorLeft3;
    [SerializeField] Transform RotorLeft4;
    [SerializeField] LineRenderer line_left1;
    [SerializeField] LineRenderer line_left2;
    [SerializeField] LineRenderer line_left3;

    [Header("Right setting linerenderer")]
    [SerializeField] Transform RotorRightFont;
    [SerializeField] Transform RotorRight;
    [SerializeField] Transform RotorRight2;
    [SerializeField] Transform RotorRight3;
    [SerializeField] Transform RotorRight4;
    [SerializeField] LineRenderer line_Right1;
    [SerializeField] LineRenderer line_Right2;
    [SerializeField] LineRenderer line_Right3;
    
    void Update()
    {
        line_left1.SetPosition(0,RotorLeft.position);
        line_left1.SetPosition(1,RotorLeft2.position);


        line_left2.SetPosition(0,RotorLeftFont.position);
        line_left2.SetPosition(1,RotorLeft3.position);

        line_left3.SetPosition(0,RotorLeftFont.position);
        line_left3.SetPosition(1,RotorLeft4.position);




        line_Right1.SetPosition(0,RotorRightFont.position);
        line_Right1.SetPosition(1,RotorRight2.position);


        line_Right2.SetPosition(0,RotorRightFont.position);
        line_Right2.SetPosition(1,RotorRight3.position);

        line_Right3.SetPosition(0,RotorRight.position);
        line_Right3.SetPosition(1,RotorRight4.position);
    }
}
