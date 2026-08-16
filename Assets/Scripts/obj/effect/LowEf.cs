using UnityEngine;

[CreateAssetMenu(fileName = "LowEf", menuName = "Effects/LowEf")]
public class LowEf : itemEffect
{
    [SerializeField] private float amount = 2f;

    public override void itemEf(Player player)
    {
        if (player == null)
        {
            return;
        }

        player.jumpPower -= amount;
        player.moveSpeed += amount;
    }
}