using UnityEngine;

public class Lever : MonoBehaviour
{
    bool isActive = false;
    float rotationX;

    public GameObject platform;

    void Start()
    {
        rotationX = transform.rotation.eulerAngles.x;
        FlipLever(isActive);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isActive = !isActive;
            FlipLever(isActive);
            print(isActive);
            platform.SetActive(isActive);
        }
    }

    void FlipLever(bool isActive)
    {
        float rotateX = isActive ? -rotationX : rotationX;
        gameObject.transform.rotation = Quaternion.Euler(rotateX,0,0);
    }
}