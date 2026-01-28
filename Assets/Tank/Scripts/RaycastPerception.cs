using UnityEngine;
using UnityEngine.Events;

public class RaycastPerception : MonoBehaviour
{
    [SerializeField] Transform source;
    [SerializeField] float distance;

    [SerializeField] string tagName;

    [SerializeField] Animator animator;

    [SerializeField] LayerMask layerMask = Physics.AllLayers;
    [SerializeField] UnityEvent perceivedGameObject;

    [SerializeField] float lostSightDelay = 0.15f; // small buffer to prevent flicker
    float lastSeenTime = -999f;


    Ray ray = new Ray();
    bool isPerceiving = false;

    void Start()
    {
        source = source ?? transform;
    }

    void Update()
    {
        ray.origin = source.position;
        ray.direction = source.forward;

        bool hitValidTarget = false;

        if (Physics.Raycast(ray, out RaycastHit hit, distance, layerMask, QueryTriggerInteraction.Collide))
        {            
            if (string.IsNullOrEmpty(tagName) || hit.collider.CompareTag(tagName))
            {
                hitValidTarget = true;
                lastSeenTime = Time.time;

                if (!isPerceiving)
                {
                    isPerceiving = true;
                    animator.speed = 0f; 
                }

                perceivedGameObject?.Invoke(); 
                Debug.DrawRay(ray.origin, ray.direction * hit.distance, Color.red);
            }
        }

        if (isPerceiving && (Time.time - lastSeenTime) > lostSightDelay)
        {
            isPerceiving = false;
            animator.speed = 1f;
            Debug.DrawRay(ray.origin, ray.direction * hit.distance, Color.red);
        }
    }
}
