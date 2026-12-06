using UnityEngine;

public class DodgerEnemyController : BaseEnemyController
{
    [SerializeField] private float preturbationSeedX;
    [SerializeField] private float preturbationSeedZ;
    private float aimAvoidDistance = 3f;

    protected override void Start()
    {
        base.Start();

        float randomRange = 100;
        preturbationSeedX = Random.Range(-randomRange, randomRange);
        preturbationSeedZ = Random.Range(-randomRange, randomRange);
    }

    protected override void Move()
    {
        float distanceToAimingLine = DistanceToLine(playerController.GetAimingRay(), transform.position, out float avoidanceDirection);
        float avoidanceMoveForce = 2;

        Vector3 towardsPlayer = (player.transform.position - transform.position).normalized;
        Vector3 preturbation = GenerateXZPreturbation();

        enemyRb.transform.Translate(preturbation * 0.5f, Space.World);

        if (playerController.shootAction.IsPressed() && distanceToAimingLine < aimAvoidDistance)
        {
            Vector3 perpendicularToPlayer = Quaternion.AngleAxis(90 * avoidanceDirection, Vector3.up) * towardsPlayer;
            enemyRb.AddForce(perpendicularToPlayer * avoidanceMoveForce * difficultyAdjustedMoveForce * Time.deltaTime, ForceMode.VelocityChange);
        }
        else
        {
            enemyRb.AddForce(towardsPlayer * difficultyAdjustedMoveForce * Time.deltaTime, ForceMode.VelocityChange);
        }
    }

    private Vector3 GenerateXZPreturbation()
    {
        int noiseStepSize = 2;
        float noiseOffset = 0.5f;

        float preturbationX = Mathf.PerlinNoise1D(preturbationSeedX + Time.time * noiseStepSize) - noiseOffset;
        float preturbationZ = Mathf.PerlinNoise1D(preturbationSeedZ + Time.time * noiseStepSize) - noiseOffset;

        return new Vector3(preturbationX, 0, preturbationZ);
    }
    
    private float DistanceToLine(Ray ray, Vector3 point, out float sign)
    {
        sign = Mathf.Sign(Vector3.SignedAngle(point - ray.origin, ray.direction, Vector3.up));
        return Vector3.Cross(ray.direction, point - ray.origin).magnitude;
    }
}
