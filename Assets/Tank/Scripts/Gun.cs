using System.Collections;
using UnityEngine;

public class Gun : MonoBehaviour
{
    [SerializeField] Ammo ammo;
    [SerializeField] Transform muzzle;

    [SerializeField] float fireRate = 1.0f;
    [SerializeField] int maxAmmoCount = 10;

    private SoundManager soundManager;


    private int ammoCount;
    public int AmmoCount 
    { 
        get { return ammoCount; } 
        set { ammoCount = Mathf.Clamp(value, 0, maxAmmoCount); }
    }

    public bool IsReadyToFire {get; set;} = true;

    void Start()
    {
        AmmoCount = maxAmmoCount;

        var smObj = GameObject.Find("Launch");
        if (smObj != null)
            soundManager = smObj.GetComponent<SoundManager>();
    }

    public void OnFire()
    {
        if (IsReadyToFire && AmmoCount > 0)
        {
            AmmoCount--;
            Instantiate(ammo, muzzle.position, muzzle.rotation);
            if (soundManager != null)
                soundManager.PlayRandomSoundAt(transform.position);
            IsReadyToFire = false;
            StartCoroutine(ResetFireCR());
        }
    }

    private IEnumerator ResetFireCR()
    {
        yield return new WaitForSeconds(fireRate);
        IsReadyToFire = true;
    }
}
