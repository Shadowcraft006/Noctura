using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DropEntry
{
    public ItemSO item;

    [Range(0f, 1f)]
    public float dropChance = 1f; // Wahrscheinlichkeit, dass es überhaupt droppt

    [Range(0f, 1f)]
    public float repeatChance = 0f; // Wahrscheinlichkeit für jeden weiteren Drop

    [Min(1)]
    public int maxAmount = 1; // Maximal wie oft es aus diesem Pool kommen kann
}


[CreateAssetMenu(fileName = "New Drop Pool", menuName = "DropPool/Drop Pool")]
public class DropPoolSO : ScriptableObject
{
    public string poolName;
    public List<DropEntry> drops;
}
