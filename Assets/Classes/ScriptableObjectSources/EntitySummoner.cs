using UnityEngine;
using System.Collections.Generic;


public class EntitySummoner : MonoBehaviour
{
    public static List<Enemy> EnemyInGame;
    public static List<Transform> EnemiesInGameTransform;
    public static Dictionary<int, GameObject> EnemyPrefabs;
    public static Dictionary<int, Queue<Enemy>> EnemyObjectPools;


    

    private static bool IsInitialised;

    public static void Init()
    {
        if (!IsInitialised)
        {
            EnemyPrefabs = new Dictionary<int, GameObject>();
            EnemyObjectPools = new Dictionary<int, Queue<Enemy>>();
            EnemyInGame = new List<Enemy>();
            EnemiesInGameTransform = new List<Transform>();

            EnemySummonData[] Enemies = Resources.LoadAll<EnemySummonData>("Enemies");

            foreach (EnemySummonData enemy in Enemies)
            {
                EnemyPrefabs.Add(enemy.EnemyID, enemy.EnemyPrefab);
                EnemyObjectPools.Add(enemy.EnemyID, new Queue<Enemy>());
            }

            IsInitialised = true;

        }
        else
        {
            Debug.LogWarning("EntitySummoner has already been initialised");
        }

    }

    public static Enemy SummonEnemy(int EnemyID)
    {
        Enemy SummonedEnemy = null;


        if (EnemyPrefabs.ContainsKey(EnemyID))
        {
            Queue<Enemy> ReferencedQueue = EnemyObjectPools[EnemyID];

            if (ReferencedQueue.Count > 0)
            {
                SummonedEnemy = ReferencedQueue.Dequeue();
                SummonedEnemy.Init();
                SummonedEnemy.gameObject.SetActive(true);
            }
            else
            {

                // Debug.Log("Summoned Enemy ID: " + EnemyID); 
                GameObject NewEnemy = Instantiate(EnemyPrefabs[EnemyID], GameLoopManager.NodePositions[0], Quaternion.identity);
                SummonedEnemy = NewEnemy.GetComponent<Enemy>();
                SummonedEnemy.Init();
            }

        }
        else
        {
            Debug.LogWarning("EnemyID: " + EnemyID + " not found in EnemyPrefabs");
            return null;
        }

        EnemiesInGameTransform.Add(SummonedEnemy.transform);
        EnemyInGame.Add(SummonedEnemy);
        SummonedEnemy.ID = EnemyID;
        return SummonedEnemy;
    }

    public static void RemoveEnemy(Enemy EnemyToRemove, GameObject explosionPrefab)
    {
        if (EnemyToRemove == null) return;
        // Instantiate the explosion effect at the enemy's position and rotation
        if (explosionPrefab != null)
        {
            GameObject explosion = GameObject.Instantiate(explosionPrefab, EnemyToRemove.transform.position, Quaternion.identity);
            GameObject.Destroy(explosion, 2f); // Destroy after 2 seconds to clean up
        }

        // Remove the enemy from tracking lists
        EnemiesInGameTransform.Remove(EnemyToRemove.transform);
        EnemyInGame.Remove(EnemyToRemove);

        // Immediately destroy the enemy
        GameObject.Destroy(EnemyToRemove.gameObject);

    }


}
