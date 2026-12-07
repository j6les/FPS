using UnityEngine;

public class GlobalAmmo : MonoBehaviour
{
    public const int StartingAmmo = 10;
    public const int RefillAmount = 10;
    const KeyCode RefillKey = KeyCode.Q;
    public static int handgunAmmoCount = StartingAmmo;
    [SerializeField] GameObject ammoDisplay;
    void Update()
    {
        if (Input.GetKeyDown(RefillKey))
        {
            handgunAmmoCount += RefillAmount;
        }

        ammoDisplay.GetComponent<TMPro.TMP_Text>().text = "" + handgunAmmoCount;
    }
}
