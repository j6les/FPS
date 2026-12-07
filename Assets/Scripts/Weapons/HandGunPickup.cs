using UnityEngine;

public class HandGunPickup : MonoBehaviour
{
    [SerializeField] float theDistance;
    [SerializeField] GameObject actionText;
    [SerializeField] GameObject theGun;
    [SerializeField] GameObject gunInHand;
    [SerializeField] GameObject gunMechanics;
    // Update is called once per frame
    void Update()
    {
        theDistance = PlayerCasting.distanceFromTarget;
    }

    void OnMouseOver()
    {
        if (theDistance <= 2)
        {
            actionText.SetActive(true);
        }
        if (Input.GetKey(KeyCode.E))
        {
            if (theDistance <= 2)
            {
                this.GetComponent<BoxCollider>().enabled = false;
                actionText.SetActive(false);
                gunInHand.SetActive(true);
                theGun.SetActive(false);
                gunMechanics.GetComponent<HandgunFire>().enabled = true;
                TargetSpawner.SpawnAround(transform.position);
            }
        }
    }

    void OnMouseExist()
    {
        actionText.SetActive(false);
    }
}
