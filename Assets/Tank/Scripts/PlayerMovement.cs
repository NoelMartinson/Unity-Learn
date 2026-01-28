using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Events;


public class Tank : MonoBehaviour
{
    [SerializeField] float speed = 5.0f;
    [SerializeField] float rotationSpeed = 90.0f;
    [SerializeField] float fireRate = 1.0f;

    [SerializeField] GameObject ammo;
    [SerializeField] GameObject muzzle;

    [SerializeField] Slider healthBar;

    [SerializeField] UnityEvent triggerEvent;


    private float fireTimer;

    private InputAction moveAction;
    private InputAction sprintAction;
    private InputAction attackAction;

    private Health health;
    private SoundManager soundManager;


    void OnEnable()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        sprintAction = InputSystem.actions.FindAction("Sprint");
        attackAction = InputSystem.actions.FindAction("Attack");

        moveAction?.Enable();
        sprintAction?.Enable();
        attackAction?.Enable();
    }

    void Start()
    {
        fireTimer = 0f;
        health = GetComponent<Health>();

        var smObj = GameObject.Find("Launch");
        if (smObj != null)
            soundManager = smObj.GetComponent<SoundManager>();
    }

    void Update()
    {
        Vector2 move = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;

        float direction = move.y;
        transform.Translate(Vector3.forward * direction * speed * Time.deltaTime);

        float rotation = move.x;
        transform.Rotate(Vector3.up * rotation * rotationSpeed * Time.deltaTime);

        if (sprintAction != null && sprintAction.IsPressed())
        {
            transform.Rotate(Vector3.up * rotation * rotationSpeed * 0.5f * Time.deltaTime);
        }

        if (healthBar != null && health != null)
            healthBar.value = health.CurrentHealthPercentage;

        fireTimer -= Time.deltaTime;

        if (attackAction != null && attackAction.IsPressed() && fireTimer <= 0f)
        {
            Fire();
            fireTimer = fireRate;
        }
    }

    private void Fire()
    {
        Instantiate(ammo, muzzle.transform.position, muzzle.transform.rotation);
        if (soundManager != null)
            soundManager.PlayRandomSoundAt(transform.position);
    }
}
