using UnityEngine;

[CreateAssetMenu(fileName = "New Boss", menuName = "Clicker/Boss Data")]
public class BossData : ScriptableObject
{
    public Sprite BossSprite;
    public float MaxHealth;
    public float TimeLimit = 30f; // НОВА ЗМІННА: Час на вбивство цього конкретного боса
}