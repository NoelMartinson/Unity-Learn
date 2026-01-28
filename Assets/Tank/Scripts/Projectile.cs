using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class Projectile : Ammo
{
    [SerializeField] GameObject effect;
    [SerializeField] float speed = 1.0f;
    Rigidbody rb;

    private SoundManager soundManager;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.AddRelativeForce(Vector3.forward * speed, ForceMode.Impulse);

        var smObj = GameObject.Find("ImpactExplosive");
        if (smObj != null)
            soundManager = smObj.GetComponent<SoundManager>();
    }

    void Update()
    {        
    }

    private void OnCollisionEnter(Collision collision)
    {
        Health health = collision.gameObject.GetComponent<Health>();
        if (health != null)
            health.OnDamage(damage);

        Instantiate(effect, transform.position, quaternion.identity);

        if (soundManager != null)
            soundManager.PlayRandomSoundAt(transform.position);
        Destroy(gameObject);
    }
}
