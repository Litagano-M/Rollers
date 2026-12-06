using UnityEngine;

public abstract class BaseEnemyController : MonoBehaviour
{
    public float baseMoveForce;
    public int pointWorth;
    public ParticleSystem deathExplosionParticle;
    public AudioClip deathSound;

    [SerializeField] protected float difficultyAdjustedMoveForce;
    protected GameObject player;
    protected GameManager gameManager;
    protected PlayerController playerController;
    protected AudioSource enemyAudio;
    protected Rigidbody enemyRb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        player = GameObject.Find("Player");
        playerController = player.GetComponent<PlayerController>();
        enemyAudio = Camera.main.GetComponent<AudioSource>();
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
        enemyRb = GetComponent<Rigidbody>();
        difficultyAdjustedMoveForce = baseMoveForce + (5 * Mathf.Floor(gameManager.DifficultyFactor));
    }

    private void FixedUpdate()
    {
        Move();
    }

    protected abstract void Move();

    protected virtual void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (playerController.invulnerable)
            {
                Debug.Log("Player has spawn invulnerability, repulsing enemy");
                int invulnerabilityRepulseForce = 25;
                Vector3 awayFromPlayer = (transform.position - player.transform.position).normalized;

                enemyRb.AddForce(awayFromPlayer * invulnerabilityRepulseForce, ForceMode.Impulse);
            }
            else
            {
                Debug.Log("Enemy hit player");
                gameManager.DestroyPlayer();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Projectile"))
        {
            Kill();
        }
    }

    private void Kill()
    {
        ParticleSystem deathExplosion = Instantiate(deathExplosionParticle, transform.position, deathExplosionParticle.transform.rotation);
        deathExplosion.Play();
        enemyAudio.PlayOneShot(deathSound, 0.5f);
        gameManager.AddScore(pointWorth);

        Destroy(gameObject);
    }
}
