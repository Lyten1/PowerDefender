using UnityEngine;

public class FireBallMovement : MonoBehaviour
{
    public Enemy Target;
    private float Damage;
    public float Speed;
    public Vector3 lastPos = new Vector3();

    public void Init(Enemy target, float damage)
    {
        Target = target;
        Damage = damage;
    }

    void Update()
    {
        if (Target != null)
        {
            // Move towards the target
            transform.position = Vector3.MoveTowards(transform.position, Target.transform.position, Speed * Time.deltaTime);


            // Destroy fireball when it reaches the target
            if (Vector3.Distance(transform.position, Target.transform.position) < 0.1f)
            {
                GameLoopManager.EnqueueDamageData(new EnemyDamageData(Target, Damage, Target.DamageResistance));
                Destroy(gameObject);
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
