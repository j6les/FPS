using System.Collections;
using UnityEngine;

public class HandgunFire : MonoBehaviour
{
    [SerializeField] AudioSource gunFire;
    [SerializeField] GameObject handgun;
    [SerializeField] bool canFire = true;
    [SerializeField] GameObject XtraCross;
    [SerializeField] AudioSource emptyGunSound;
    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            if (canFire == true)
            {
                if (GlobalAmmo.handgunAmmoCount == 0)
                {
                    canFire = false;
                    StartCoroutine(EmptyGun());
                }
                else
                {
                    canFire = false;
                    StartCoroutine(FiringGun());
                }
            }
        }
    }

    IEnumerator FiringGun()
    {
        gunFire.Play();
        XtraCross.SetActive(true);
        GlobalAmmo.handgunAmmoCount -= 1;
        ShootRay();
        handgun.GetComponent<Animator>().Play("HandgunFire");
        yield return new WaitForSeconds(0.5f);
        handgun.GetComponent<Animator>().Play("New State");
        XtraCross.SetActive(false);
        yield return new WaitForSeconds(0.1f);
        canFire = true;
    }

    void ShootRay()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            return;
        }

        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, 100f))
        {
            Target target = hit.collider.GetComponentInParent<Target>();
            if (target != null)
            {
                target.TakeHit();
            }
        }
    }

    IEnumerator EmptyGun()
    {
        emptyGunSound.Play();
        yield return new WaitForSeconds(0.6f);
        canFire = true;
    }
}
