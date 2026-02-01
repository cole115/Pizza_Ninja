using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class StageClearCondition
{
    public float timeLimit;
    public float minHealth;
}



[CreateAssetMenu(fileName = "StageConditions", menuName = "ScriptableObjects/StageConditions", order = 1)] 
public class StageCondition : ScriptableObject
{
    public StageClearCondition[] conditions;
}
