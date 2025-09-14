using UnityEngine;
using Unity.Jobs;
using Unity.Burst;
using Unity.Collections;


public class TowerTargeting
{
    public enum TargetType
    {
        First,
        Last,
        Close
    }

    public static Enemy GetTarget(TowerBehaviour CurrentTower, TargetType TargetMethod)
    {
        Collider[] EnemiesInRange = Physics.OverlapSphere(CurrentTower.transform.position, CurrentTower.Range, CurrentTower.EnemiesLayer);
        NativeArray<EnemyData> EnemiesToCalculate = new NativeArray<EnemyData>(EnemiesInRange.Length, Allocator.TempJob);
        NativeArray<Vector3> NodePositions = new NativeArray<Vector3>(GameLoopManager.NodePositions, Allocator.TempJob);
        NativeArray<float> NodeDistances = new NativeArray<float>(GameLoopManager.NodeDistance, Allocator.TempJob);
        NativeArray<int> EnemyToIndex = new NativeArray<int>(new int[] { -1 }, Allocator.TempJob);


        int EnemyIndexToReturn = -1;


        for (int i = 0; i < EnemiesInRange.Length; i++)
        {
            Enemy CurrentEnemy = EnemiesInRange[i].GetComponent<Enemy>();
            int EnemyIndexInList = EntitySummoner.EnemyInGame.FindIndex(x => x == CurrentEnemy);
            EnemiesToCalculate[i] = new EnemyData(CurrentEnemy.transform.position, CurrentEnemy.NodeIndex, CurrentEnemy.Health, EnemyIndexInList);
            
        }


        SearchForEnemy EnemySearchJob = new SearchForEnemy
        {
            _EnemiesToCalculate = EnemiesToCalculate,
            _NodeDistances = NodeDistances,
            _NodePositions = NodePositions,
            _EnemyToIndex = EnemyToIndex,
            TargetingType = (int)TargetMethod,
            TowerPosition = CurrentTower.transform.position
        };

        switch (TargetMethod)
        {
            case TargetType.First:
                EnemySearchJob.CompareValue = Mathf.Infinity;
                break;
            case TargetType.Last:
                EnemySearchJob.CompareValue = Mathf.NegativeInfinity;
                break;
            case TargetType.Close:
                goto case 0;
        }

        JobHandle dependency = new JobHandle();
        JobHandle SearchJobHandle = EnemySearchJob.Schedule(EnemiesToCalculate.Length, dependency);

        SearchJobHandle.Complete();
        

        if (EnemyToIndex[0] != -1)
        {
            EnemyIndexToReturn = EnemiesToCalculate[EnemyToIndex[0]].EnemyIndex;

            EnemiesToCalculate.Dispose();
            NodePositions.Dispose();
            NodeDistances.Dispose();
            EnemyToIndex.Dispose();

            return EntitySummoner.EnemyInGame[EnemyIndexToReturn];
        }
        

        EnemiesToCalculate.Dispose();
        NodePositions.Dispose();
        NodeDistances.Dispose();
        EnemyToIndex.Dispose();


        return null;
              
    }

    struct EnemyData
    {
        public Vector3 EnemyPosition;

        public int EnemyIndex;
        public int NodeIndex;
        public float Health;

        public EnemyData(Vector3 position, int nodeIndex, float health, int enemyIndex)
        {
            EnemyPosition = position;
            NodeIndex = nodeIndex;
            Health = health;
            EnemyIndex = enemyIndex;
        }
    }

    private struct SearchForEnemy : IJobFor
    {

        public NativeArray<EnemyData> _EnemiesToCalculate;
        public NativeArray<Vector3> _NodePositions;
        public NativeArray<float> _NodeDistances;
        public NativeArray<int> _EnemyToIndex;

        public Vector3 TowerPosition;

        public float CompareValue;
        public int TargetingType;

        public void Execute(int index)
        {
            
            float CurrentEnemyDistanceToEnd = 0;
            float DistanceToEnemy = 0;
            switch (TargetingType)
            {
                case 0:
                    CurrentEnemyDistanceToEnd = GetDistanceToEnd(_EnemiesToCalculate[index]);
                    if (CurrentEnemyDistanceToEnd < CompareValue)
                    {
                        _EnemyToIndex[0] = index;
                        CompareValue = CurrentEnemyDistanceToEnd;
                    }
                    break;
                case 1:
                    CurrentEnemyDistanceToEnd = GetDistanceToEnd(_EnemiesToCalculate[index]);
                    if (CurrentEnemyDistanceToEnd > CompareValue)
                    {
                        _EnemyToIndex[0] = index;
                        CompareValue = CurrentEnemyDistanceToEnd;
                    }
                    break;
                case 2:
                    DistanceToEnemy = Vector3.Distance(TowerPosition, _EnemiesToCalculate[index].EnemyPosition);
                    if (DistanceToEnemy < CompareValue)
                    {
                        _EnemyToIndex[0] = index;
                        CompareValue = DistanceToEnemy;
                    }
                    break;
            }
            //throw new System.NotImplementedException();
        }

        float GetDistanceToEnd(EnemyData EnemyToEvaluate)
        { 
            int j = 0;
            Vector3 NeededNode = new Vector3(); 
            foreach(var Node in _NodePositions)
            {
                if(j == EnemyToEvaluate.NodeIndex)
                    NeededNode = Node;
                j++;    
            }



            float FinalDistance = Vector3.Distance(EnemyToEvaluate.EnemyPosition, NeededNode);

            j = 0;
            
            foreach (var Distance in _NodeDistances)
            {
                if(j >= EnemyToEvaluate.NodeIndex)
                    FinalDistance += Distance;
            }

            return FinalDistance;

        }
    }
}
