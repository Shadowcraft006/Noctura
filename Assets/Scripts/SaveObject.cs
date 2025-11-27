using UnityEngine;

[System.Serializable]
public class SaveObject
{
    public string gameId;
    public Vector3 playerPosition;
    public Quaternion playerRotation;

    public SaveObject(string gameId, Transform playerTransform)
    {
        this.gameId = gameId;
        this.playerPosition = playerTransform.position;
        this.playerRotation = playerTransform.rotation;
    }
}
