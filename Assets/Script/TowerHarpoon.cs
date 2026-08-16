using UnityEngine;

public class TowerHarpoon : Tower
{
    [SerializeField] NarrowController narrowController;
    [SerializeField] float force;
    
    protected override void AttackEnemy(RaycastHit hit)
    {
        // KHÔNG dùng base.AttackEnemy(hit) nữa để mũi tên tự lo việc trừ máu
        SoundManager.instance.PlaySFXHarpoonMachine();
        // Tính toán hướng bay thẳng vào tâm của quái vật
        Vector3 direction = (enemy.GetTargetCenter() - narrowController.transform.position).normalized;
        narrowController.SetUp(direction * force, damage, this, range);
    }

    protected override bool CanAttackEnemy()
    {
        // Chỉ cho phép Trụ bắn khi mũi tên đang nằm yên ở nhà (rảnh rỗi)
        bool isArrowIdle = !narrowController.isReturning && !narrowController.isFlying && narrowController.stuckEnemy == null;

        // Nếu Trụ đã hồi chiêu xong VÀ mũi tên đang ở nhà -> Cho phép bắn
        if (base.CanAttackEnemy() && isArrowIdle) 
        {
            return true;
        }
        
        return false;
    }
}