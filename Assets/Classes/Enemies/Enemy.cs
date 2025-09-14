using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int NodeIndex;
    public int ID;

    public float DamageResistance;
    public float MaxHealth;
    public float Health;
    public float Speed;
    public int Damage;
    public int Reward;

    public void Init()
    {
        Health = MaxHealth;
        transform.position = GameLoopManager.NodePositions[0];
        NodeIndex = 0;
    }


}
