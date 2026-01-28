using UnityEngine;
using UnityEngine.InputSystem;

public class BarrelMovement : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 45.0f;
    public float minAngle = -10f;     
    public float maxAngle = 30f;    

    private float zoomAmount;
    private float currentAngle;

    InputAction lookAction;

    void Start()
    {
        lookAction = InputSystem.actions.FindAction("Look");
    }

    void Update()
    {
        
        Vector2 scrollDelta = Mouse.current.scroll.ReadValue();    
        float scrollValue = scrollDelta.y;
        //float scrollValue = lookAction.ReadValue<Vector2>().y; 
        
        if (scrollValue != 0f)
        {
            currentAngle -= scrollValue * rotationSpeed * Time.deltaTime;            
            currentAngle = Mathf.Clamp(currentAngle, minAngle, maxAngle);
            transform.localRotation = Quaternion.Euler(currentAngle, 0f, 0f);         
            zoomAmount = Mathf.Clamp01(zoomAmount + scrollValue * 0.1f);
        }

    }
}
