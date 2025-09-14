using UnityEngine;

public class TowerBehaviour : MonoBehaviour
{
    public LayerMask EnemiesLayer;
    public Enemy Target;

    public Transform ShootingPoint;
    public GameObject FireBall;
    

    public float Damage;
    public float Firerate;
    public float Range;

    public int Cost;

    private float Delay;

    

    
    void Start()
    {
    
    }

    public void Tick()
    {
        if (Target)
        {
            if (Delay > 0f)
            {
                Delay -= Time.deltaTime;
                return;
            }
                            
            GameObject fireballInstance = Instantiate(FireBall, ShootingPoint.transform.position, Quaternion.identity);

            // Set the target for the fireball
            FireBallMovement fireballMovement = fireballInstance.GetComponent<FireBallMovement>();
            if (fireballMovement != null)
            {
                fireballMovement.Init(Target, Damage);
            }
            Delay = 1f / Firerate;

            

        }

    }

    private void OnDrawGizmos()
    {
        if(Target != null)
        {
            Gizmos.DrawWireSphere(transform.position, Range);
            Gizmos.DrawLine(transform.position, Target.transform.position);
        }
    }
}
