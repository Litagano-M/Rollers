using UnityEngine;

public class BoulderEnemyController : BaseEnemyController
{
    private Vector3 moveDirection;

    private new void Start()
    {
        base.Start();
        Vector2 randomDirection = Random.onUnitCircle;
        moveDirection = new Vector3(randomDirection.x, 0, randomDirection.y);
    }

    protected override void Move()
    {
        enemyRb.AddForce(moveDirection * difficultyAdjustedMoveForce * Time.deltaTime, ForceMode.VelocityChange);
    }

    protected override void OnCollisionEnter(Collision collision)
    {
        base.OnCollisionEnter(collision);

        if (collision.gameObject.CompareTag("Wall"))
        {
            enemyRb.linearVelocity = Vector3.zero;
            enemyRb.angularVelocity = Vector3.zero;
            moveDirection = (player.transform.position - transform.position).normalized;
        }
    }
}
