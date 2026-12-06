using UnityEngine;

public class SeekerEnemyController : BaseEnemyController
{
    protected override void Move()
    {
        Vector3 towardsPlayer = (player.transform.position - transform.position).normalized;

        enemyRb.AddForce(towardsPlayer * difficultyAdjustedMoveForce * Time.deltaTime, ForceMode.VelocityChange);
    }
}
