using UnityEngine;

public class EnemyII : MonoBehaviour
{
    public Transform player;
    public float speed = 2;
    public float chaseRange = 10;

    Rigidbody rb;
    void Start()
    {
       rb = gameObject.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector3.Distance(gameObject.transform.position,player.position);

        if(distance < chaseRange)
        {
            Vector3 direction = (player.position - transform.position).normalized;
            direction.y = 0;
            rb.MovePosition(rb.position + direction*speed*Time.deltaTime);
            Quaternion lookDir = Quaternion.LookRotation(direction);
            rb.rotation = Quaternion.Slerp(rb.rotation, lookDir, 10*Time.deltaTime);
                
            
        }
    }
}
