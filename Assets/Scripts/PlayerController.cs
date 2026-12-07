using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveForce;
    public float weaponCooldown;
    public bool invulnerable;
    public LineRenderer aimingLaser;
    public GameObject bulletPrefab;
    public InputAction moveAction;
    public InputAction shootAction;
    public Material normalMaterial;
    public Material invulnMaterial;
    public ParticleSystem deathExplosionParticle;
    public AudioClip shootSound;
    public AudioClip deathSound;
    public AudioClip respawnSound;

    private Rigidbody playerRb;
    private Plane aimingPlane;
    private Ray aimRay;
    private Vector2 moveInput;
    private AudioSource playerAudio;
    private bool canShoot = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        playerAudio = Camera.main.GetComponent<AudioSource>();

        // Set up invisible infinite plane to be used for mouse aiming calculations in Update()
        GameObject floor = GameObject.Find("Floor");
        aimingPlane = new Plane(floor.transform.up, floor.transform.position);
    }

    void OnEnable()
    {
        moveAction.Enable();
        shootAction.Enable();
        aimingLaser.enabled = true;
        canShoot = true;
    }

    void OnDisable()
    {
        moveAction.Disable();
        shootAction.Disable();
        aimingLaser.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();

        Ray rayFromCamera = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        Vector3 aimDirection = Vector3.zero;

        // Cast a ray from the camera in the direction of the mouse to the aiming plane and calculate where the player is aiming
        if (aimingPlane.Raycast(rayFromCamera, out float enter))
        {
            Vector3 hitPoint = rayFromCamera.GetPoint(enter);
            aimDirection = (hitPoint - transform.position);

            PointAimingLaser(aimDirection);
        }


        if (shootAction.IsPressed())
        {
            Shoot(aimDirection);
        }
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    public void SetInvulnerability(bool isInvulnerable)
    {
        invulnerable = isInvulnerable;
        Material playerMaterial = GetComponent<MeshRenderer>().material;

        if (isInvulnerable)
        {
            GetComponent<MeshRenderer>().material = invulnMaterial;
            Debug.Log("Player is invulnerable");
        }
        else
        {
            GetComponent<MeshRenderer>().material = normalMaterial;
            Debug.Log("Player is vulnerable");
        }
    }

    public void Kill()
    {
        ParticleSystem deathExplosion = Instantiate(deathExplosionParticle, transform.position, deathExplosionParticle.transform.rotation);
        deathExplosion.Play();
        playerAudio.PlayOneShot(deathSound, 1f);
        gameObject.SetActive(false);
    }

    public void Respawn(Vector3 respawnPos)
    {
        transform.position = respawnPos;
        playerAudio.PlayOneShot(respawnSound, 1f);
        gameObject.SetActive(true);
    }

    public Ray GetAimingRay()
    {
        return aimRay;
    }

    private void MovePlayer()
    {
        Vector3 movementDirection = new Vector3(moveInput.x, 0, moveInput.y);
        playerRb.AddForce(movementDirection * moveForce * Time.deltaTime, ForceMode.VelocityChange);
    }

    private void PointAimingLaser(Vector3 direction)
    {
        // Project direction onto the XZ plane to make it parallel to the floor
        Vector3 directionOnXZPlane = new Vector3(direction.x, 0, direction.z);

        // Only update the aiming laser if the projection is not zero (in other words, if the player's cursor is not directly on top of the player object)
        if (directionOnXZPlane != Vector3.zero)
        {
            aimRay = new Ray(transform.position, directionOnXZPlane);

            // aimRay should only collide with the walls so the aiming laser is not blocked by enemies or the bullets the player fires
            GameObject[] walls = GameObject.FindGameObjectsWithTag("Wall");

            foreach (GameObject wall in walls)
            {
                if (wall.GetComponent<Collider>().Raycast(aimRay, out RaycastHit hitInfo, 100f))
                {
                    Vector3 aimLaserStartPos = aimRay.origin;
                    Vector3 aimLaserEndPos = hitInfo.point;
                    aimingLaser.SetPositions(new Vector3[] { aimLaserStartPos, aimLaserEndPos });
                }
            }
        }
    }

    private void Shoot(Vector3 direction)
    {
        if (canShoot)
        {
            // Project direction onto the XZ plane to make it parallel to the floor
            Vector3 directionOnXZPlane = new Vector3(direction.x, 0, direction.z);

            // Use projected vector and the forward vector to calculate angle around the player, parallel to floor, to shoot bullets at
            float angleOfDirection = Vector3.Angle(Vector3.forward, directionOnXZPlane);

            // Vector3.Angle only returns a value between 0 and 180, so this is needed to cover all 360 degrees
            float adjustedAngleOfDirection = -angleOfDirection * Mathf.Sign(direction.x);
            float randomSpread = Random.Range(-2.5f, 2.5f);

            Instantiate(bulletPrefab, transform.position, Quaternion.Euler(90, 0, adjustedAngleOfDirection + randomSpread));
            playerAudio.PlayOneShot(shootSound, volumeScale: 0.5f);
            canShoot = false;

            StartCoroutine(ShootCooldownRoutine());
        }
    }

    private IEnumerator ShootCooldownRoutine()
    {
        yield return new WaitForSeconds(weaponCooldown);
        canShoot = true;
    }

}
