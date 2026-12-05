using UnityEngine;

public class EDamage : MonoBehaviour
{
    public int damage;

    public float attackrange = 2;
    public float attackCD = 1;
    float nextAttackTime = 0;
    

    // Update is called once per frame
    void Update()
    {
       if(Time.time>= nextAttackTime)
        {
            Collider[] hitPlayers = Physics.OverlapSphere(transform.position,attackrange);
            foreach(Collider collider in hitPlayers)
            {
                if(collider.CompareTag("Player"))
                {
                    PlayerHealth = collider.GetComponent<PlayerHealth>();
                    player.TakeDamage(damage);
                    nextAttackTime.time + 1/attackCD;
                }
            }
        } 
    }
}
