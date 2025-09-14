using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.Jobs;
using Unity.Collections;
using Unity.Jobs;
using TMPro;


public class GameLoopManager : MonoBehaviour
{
    public static List<TowerBehaviour> TowersInGame;
    
    public static Vector3[] NodePositions;

    public static float[] NodeDistance;

    private static Queue<EnemyDamageData> DamageData;
    private static Queue<Enemy> EnemiesToRemove;
    private static Queue<int> EnemyIDsToSummon;

    public GameObject ExplosionVFXPrefab;


    public Transform NodeParent;
    public bool LoopShouldEnd;

    private static int Money = 100;
    private static int CastleHealth = 100;

    private static UIManager UIManager;

    void Start()
    {
        UIManager = new UIManager();
        UIManager.UpdateMoneyDisplay($"{Money} $");
        UIManager.UpdateHealthDisplay($"{CastleHealth} HP");
        

        DamageData = new Queue<EnemyDamageData>();
        TowersInGame = new List<TowerBehaviour>();
        EnemyIDsToSummon = new Queue<int>();
        EnemiesToRemove = new Queue<Enemy>();
        EntitySummoner.Init();

        NodePositions = new Vector3[NodeParent.childCount];
        for (int i = 0; i < NodePositions.Length; i++)
        {
            NodePositions[i] = NodeParent.GetChild(i).position;
        }


        NodeDistance = new float[NodePositions.Length - 1];
        for (int i = 0; i < NodeDistance.Length; i++)
        {
            NodeDistance[i] = Vector3.Distance(NodePositions[i], NodePositions[i + 1]);
        }

        StartCoroutine(GameLoop());
        StartCoroutine(Level1_Summon());


    }

  

    void SummonTest()
    {
        EnqueueEnemyIDToSummon(1);
    }

    IEnumerator Level1_Summon()
    {
        int enemyCount = Random.Range(6, 12);
        for (int i = 0; i < enemyCount; i++)
        {
            //EnqueueEnemyIDToSummon(Random.Range(1, 4)); // Random enemy ID (adjust range as needed)
            EnqueueEnemyIDToSummon(1);

            float delay = Random.Range(0.3f, 1.5f);
            yield return new WaitForSeconds(delay);
        }
        yield return new WaitForSeconds(8f);


        enemyCount = Random.Range(10, 12);
        for (int i = 0; i < enemyCount; i++)
        {
            //EnqueueEnemyIDToSummon(Random.Range(1, 4)); // Random enemy ID (adjust range as needed)
            EnqueueEnemyIDToSummon(2);

            float delay = Random.Range(0.3f, 1.2f);
            yield return new WaitForSeconds(delay);
        }
        yield return new WaitForSeconds(6f);

        enemyCount = Random.Range(3, 5);
        for (int i = 0; i < enemyCount; i++)
        {
            //EnqueueEnemyIDToSummon(Random.Range(1, 4)); // Random enemy ID (adjust range as needed)
            EnqueueEnemyIDToSummon(2);
            if (i == 2 || i == 3)
            {
                EnqueueEnemyIDToSummon(3);
            }

            float delay = Random.Range(0.5f, 1.5f);
            yield return new WaitForSeconds(delay);


        }
        yield return new WaitForSeconds(6f);

        while (GameObject.FindGameObjectsWithTag("Enemy").Length > 0)
        {
            yield return new WaitForSeconds(1f);
        }
        yield return new WaitForSeconds(1f);
        LoopShouldEnd = true;
        UIManager.FadeInImage("You win!");

    }


    IEnumerator GameLoop()
    {

        while (LoopShouldEnd == false)
        {

            // Spawn enemies
            if (EnemyIDsToSummon.Count > 0)
            {
                int enemyID = EnemyIDsToSummon.Dequeue();
                EntitySummoner.SummonEnemy(enemyID);
            }


            // Spawn towers

            // Move Enemies

            NativeArray<Vector3> NodesToUse = new NativeArray<Vector3>(NodePositions, Allocator.TempJob);
            NativeArray<float> EnemySpeeds = new NativeArray<float>(EntitySummoner.EnemyInGame.Count, Allocator.TempJob);
            NativeArray<int> NodeIndices = new NativeArray<int>(EntitySummoner.EnemyInGame.Count, Allocator.TempJob);
            TransformAccessArray EnemyAccess = new TransformAccessArray(EntitySummoner.EnemiesInGameTransform.ToArray(), 2);

            for (int i = 0; i < EntitySummoner.EnemyInGame.Count; i++)
            {
                EnemySpeeds[i] = EntitySummoner.EnemyInGame[i].Speed;
                NodeIndices[i] = EntitySummoner.EnemyInGame[i].NodeIndex;
            }

            MoveEnemiesJob MoveJob = new MoveEnemiesJob
            {
                NodePositions = NodesToUse,
                EnemySpeed = EnemySpeeds,
                NodeIndex = NodeIndices,
                deltaTime = Time.deltaTime
            };

            JobHandle MoveJobHandle = MoveJob.Schedule(EnemyAccess);
            MoveJobHandle.Complete();

            for (int i = 0; i < EntitySummoner.EnemyInGame.Count; i++)
            {
                EntitySummoner.EnemyInGame[i].NodeIndex = NodeIndices[i];

                if (EntitySummoner.EnemyInGame[i].NodeIndex == NodePositions.Length)
                {
                    EnqueueEnemyToRemove(EntitySummoner.EnemyInGame[i]);
                }
            }

            EnemySpeeds.Dispose();
            NodeIndices.Dispose();
            EnemyAccess.Dispose();
            NodesToUse.Dispose();

            //Tick Towers

            foreach (TowerBehaviour tower in TowersInGame)
            {
                tower.Target = TowerTargeting.GetTarget(tower, TowerTargeting.TargetType.First);
                tower.Tick();
            }

            //apply effects

            //damage enemies

            if (DamageData.Count > 0)
            {
                for (int i = 0; i < DamageData.Count; i++)
                {
                    EnemyDamageData CurrentDamageData = DamageData.Dequeue();
                    CurrentDamageData.TargetedEnemy.Health -= CurrentDamageData.TotalDamage / CurrentDamageData.Resistance;

                    if(CurrentDamageData.TargetedEnemy.Health <= 0f)
                    {
                        MoneyTransact(CurrentDamageData.TargetedEnemy.Reward);
                        EnqueueEnemyToRemove(CurrentDamageData.TargetedEnemy);
                    }
                }
            }

            // Remove enemies
            if (EnemiesToRemove.Count > 0)
            {
                for (int i = 0; i < EnemiesToRemove.Count; i++)
                {

                    if (EnemiesToRemove.Peek().NodeIndex == NodePositions.Length)
                    {
                        HealthUpdate(-EnemiesToRemove.Peek().Damage);
                        if (CastleHealth == 0)
                        {
                            LoopShouldEnd = true;
                            UIManager.FadeInImage("You lose!");
                            // Lose
                            yield return null;
                        }
                    }
                    EntitySummoner.RemoveEnemy(EnemiesToRemove.Dequeue(), ExplosionVFXPrefab);
                }
            }
            // Remove towers


            yield return null;
        }
    }

    public static void  EnqueueDamageData(EnemyDamageData damageData)
    {
        DamageData.Enqueue(damageData);
    }

    public static void EnqueueEnemyIDToSummon(int ID)
    {
        EnemyIDsToSummon.Enqueue(ID);
    }

    public static void EnqueueEnemyToRemove(Enemy EnemyToRemove)
    {
        EnemiesToRemove.Enqueue(EnemyToRemove);
    }

    public static void MoneyTransact(int MoneyToAdd)
    {
        Money += MoneyToAdd;
        UIManager.UpdateMoneyDisplay($"{Money} $");
    }

    public static int getMoney()
    {
        return Money;
    }


    public static void HealthUpdate(int Health)
    {
        CastleHealth += Health;
        if(CastleHealth < 0)
        {
            CastleHealth = 0;
        }
        UIManager.UpdateHealthDisplay($"{CastleHealth} HP");
    }

    public static int getHealth()
    {
        return CastleHealth;
    }


}

public struct EnemyDamageData
{
    public EnemyDamageData(Enemy target, float damage, float resistance) {
        TargetedEnemy = target;
        TotalDamage = damage;
        Resistance = resistance;
           
    }

    public Enemy TargetedEnemy;
    public float TotalDamage;
    public float Resistance;


}

public struct MoveEnemiesJob : IJobParallelForTransform
{
    [NativeDisableParallelForRestriction]
    public NativeArray<Vector3> NodePositions;

    [NativeDisableParallelForRestriction]
    public NativeArray<float> EnemySpeed;

    [NativeDisableParallelForRestriction]
    public NativeArray<int> NodeIndex;

    public float deltaTime;

    public void Execute(int index, TransformAccess transform)
    {
        if (NodeIndex[index] < NodePositions.Length)
        {
            Vector3 PositionToMoveTo = NodePositions[NodeIndex[index]];

            // Move towards the position
            transform.position = Vector3.MoveTowards(transform.position, PositionToMoveTo, EnemySpeed[index] * deltaTime);

            // Calculate rotation towards the position
            Vector3 direction = (PositionToMoveTo - transform.position).normalized;
            float RotationSpeed = 360f;
            if (direction != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, RotationSpeed * deltaTime);
            }

            // Check if the enemy reached the node
            if (transform.position == PositionToMoveTo)
            {
                NodeIndex[index]++;
            }
        }
    }

}