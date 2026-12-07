using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField] int health = 1;

    public void TakeHit()
    {
        health--;
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
