using UnityEngine;
using System.Collections;

public class CameraSwitch : MonoBehaviour
{
    public Camera mainCamera;
    public Camera cutCamera;
    public float duration = 3f;

    public void Switch()
    {
        StartCoroutine(Swap());
    }

    IEnumerator Swap()
    {
        mainCamera.enabled = false;
        cutCamera.enabled = true;

        yield return new WaitForSeconds(duration);

        cutCamera.enabled = false;
        mainCamera.enabled = true;
    }
}
