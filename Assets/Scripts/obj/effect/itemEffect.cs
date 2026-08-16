using UnityEngine;

public abstract class itemEffect : ScriptableObject
{
    [Header("Treasure")]
    [SerializeField] private string treasureName = "Unknown Treasure";
    [SerializeField] private Sprite treasureSprite;

    [SerializeField] public int score = 1000;

    public string TreasureName => treasureName;
    public Sprite TreasureSprite => treasureSprite;

    public abstract void itemEf(Player player);
}