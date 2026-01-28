using UnityEngine;
using UnityEngine.Events;

public class Turret : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 1.0f; 
    [SerializeField] float maxAngle = 45f;          
    [SerializeField] float fireRate = 1.0f;
    [SerializeField] Ammo ammo;
    [SerializeField] Transform muzzle;

    [SerializeField] UnityEvent triggerEvent;


    float fireTimer;
    float startYRotation;

    private SoundManager soundManager;


    void Start()
    {
        fireTimer = fireRate;
        startYRotation = transform.eulerAngles.y;

        var smObj = GameObject.Find("Launch");
        if (smObj != null)
            soundManager = smObj.GetComponent<SoundManager>();
    }

    void Update()
    {
        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0)
        {
            fireTimer += fireRate;
            if (soundManager != null)
                soundManager.PlayRandomSoundAt(transform.position);
            Instantiate(ammo, muzzle.position, muzzle.rotation);
        }

        float angle = Mathf.Sin(Time.time * rotationSpeed) * maxAngle;
        transform.rotation = Quaternion.Euler(
            0,
            startYRotation + angle,
            0
        );
    }
}
