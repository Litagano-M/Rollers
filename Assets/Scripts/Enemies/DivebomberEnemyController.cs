using System.Collections;
using UnityEngine;

public class DivebomberEnemyController : BaseEnemyController
{
    private int keepAwayDistance = 5;
    private int divebombDistance = 7;
    private float divebombWaitTime = 2f;
    private float divebombForce = 50f;
    private float divebombDuration = 1.5f;
    private float divebombRechargeTime = 5f;
    private float orbitDirection;
    [SerializeField] private bool divebombReady = false;
    [SerializeField] private bool divebombStarted = false;

    protected override void Start()
    {
        orbitDirection = Mathf.Sign(Random.Range(-1f, 1f));
        base.Start();
        StartCoroutine(RechargeDivebomb());
    }

    protected override void Move()
    {
        Vector3 enemyToPlayer = player.transform.position - transform.position;
        float distanceToPlayer = enemyToPlayer.magnitude;

        if (divebombReady && distanceToPlayer < divebombDistance)
        {
            StartCoroutine(StartDivebomb());
        }
        else if (!divebombStarted)
        {
            Vector3 towardsPlayer = enemyToPlayer.normalized;
            Vector3 awayFromPlayer = -towardsPlayer;

            if (distanceToPlayer > keepAwayDistance)
            {
                enemyRb.AddForce(towardsPlayer * difficultyAdjustedMoveForce * Time.deltaTime, ForceMode.VelocityChange);
            }
            else
            {
                Vector3 perpendicularToPlayer = Quaternion.AngleAxis(90 * orbitDirection, Vector3.up) * towardsPlayer;
                float keepAwayMoveForce = keepAwayDistance - distanceToPlayer;
                float orbitMoveForce = 1.5f;

                enemyRb.AddForce(awayFromPlayer * keepAwayMoveForce * difficultyAdjustedMoveForce * Time.deltaTime, ForceMode.VelocityChange);
                enemyRb.AddForce(perpendicularToPlayer * orbitMoveForce * difficultyAdjustedMoveForce * Time.deltaTime, ForceMode.VelocityChange);
            }
        }
    }

    private IEnumerator StartDivebomb()
    {
        divebombReady = false;
        divebombStarted = true;

        yield return new WaitForSeconds(divebombWaitTime);

        StartCoroutine(Divebomb());
    }

    private IEnumerator Divebomb()
    {
        Vector3 towardsPlayer = (player.transform.position - transform.position).normalized;
        enemyRb.AddForce(towardsPlayer * divebombForce, ForceMode.Impulse);

        yield return new WaitForSeconds(divebombDuration);

        divebombStarted = false;
        StartCoroutine(RechargeDivebomb());
    }

    private IEnumerator RechargeDivebomb()
    {
        yield return new WaitForSeconds(divebombRechargeTime);

        divebombReady = true;
    }
}
