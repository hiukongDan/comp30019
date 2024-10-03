using UnityEngine;

[CreateAssetMenu(fileName ="newPlayerMovementData", menuName ="PlayerData/PlayerMovementData")]
public class PlayerMovementData : ScriptableObject
{
    public float walkSpeed;
    public float speedUpMultiplier;
    public float rotateSpeed;
}
