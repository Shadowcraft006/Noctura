using UnityEngine;

[CreateAssetMenu(fileName = "NewTool", menuName = "Items/Tool")]
public class ToolSO : ItemSO
{
    public GameObject toolPrefab;
    public float durability;
    public float efficiency;
}


