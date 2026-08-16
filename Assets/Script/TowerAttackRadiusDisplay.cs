using UnityEngine;

public class TowerAttackRadiusDisplay : MonoBehaviour
{
    public float radius = 5f;
    public int segment = 16;

    LineRenderer lineRenderer;

    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.useWorldSpace = false;
        lineRenderer.loop = true; 
    }

    public void DrawCircle()
    {

        lineRenderer.positionCount = segment;

        float degree = 360f / segment;
        

        Vector3 beginPos = new Vector3(radius, 0, 0);

        for (int i = 0; i < segment; i++)
        {
            float currentAngle = degree * i;

            Vector3 target = Quaternion.Euler(0, currentAngle, 0) * beginPos;
            

            lineRenderer.SetPosition(i, target);
        }
    }

    public void SetUp( Vector3 pos, float rad, int seg=16)
    {
        setActive(true);
        transform.position=pos;
        radius=rad;
        segment=seg;
        DrawCircle();
    }

    public void setActive(bool b) =>  gameObject.SetActive(b);

       
}