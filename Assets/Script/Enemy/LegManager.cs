using UnityEngine;

public class LegManager : MonoBehaviour
{
    [Header("Nhóm A (Vd: Trái-1, Phải-2, Trái-3)")]
    public LegPointToGround[] groupA;

    [Header("Nhóm B (Vd: Phải-1, Trái-2, Phải-3)")]
    public LegPointToGround[] groupB;

    void Update()
    {
       
        bool isGroupAMoving = CheckGroupMoving(groupA);
        bool isGroupBMoving = CheckGroupMoving(groupB);

       
        if (!isGroupBMoving)
        {
            foreach (LegPointToGround leg in groupA)
            {
                
                if (leg.WantsToStep) 
                {
                    leg.TakeStep();
                }
            }
        }

       
        isGroupAMoving = CheckGroupMoving(groupA);

       
        if (!isGroupAMoving)
        {
            foreach (LegPointToGround leg in groupB)
            {
              
                if (leg.WantsToStep) 
                {
                    leg.TakeStep();
                }
            }
        }
    }

    
    private bool CheckGroupMoving(LegPointToGround[] group)
    {
        foreach (LegPointToGround leg in group)
        {
            if (leg.IsMoving) 
            {
                return true; 
            }
        }
        return false;
    }
}