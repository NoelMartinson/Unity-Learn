using UnityEngine;

public class Lifetime : MonoBehaviour
{
    [SerializeField] float lifetime = 1.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
