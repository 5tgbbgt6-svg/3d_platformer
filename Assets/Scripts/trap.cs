using UnityEngine;

public class DisappearPlatform : MonoBehaviour
{
    public float delay = 5f; 
    private bool isTriggered = false;

    
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Если этот скрипт на платформе, лучше использовать OnTriggerEnter (см. ниже)
    }

   
    void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Player") && !isTriggered)
        {
            isTriggered = true;
           
            Invoke("Disappear", delay);
        }
    }

    void Disappear()
    {
       
        Destroy(gameObject);
        
      
    }
}
