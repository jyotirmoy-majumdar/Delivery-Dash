using UnityEngine;

public class Package_Delivery : MonoBehaviour
{
    bool hasPackage;
    [SerializeField] float delay_time = 0.05f;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("IceCream_Package") && hasPackage == false)
        {
            hasPackage = true;
            Debug.Log("Got the Package");
            GetComponent<ParticleSystem>().Play();
            Destroy(collision.gameObject, delay_time);
        }
        if (collision.CompareTag("Customer") && hasPackage == true)
        {
            Debug.Log("Gave the Package");
            hasPackage = false;
            GetComponent<ParticleSystem>().Stop();
        }
    }
}
