using UnityEngine;

[CreateAssetMenu(fileName = "SlowEf", menuName = "Effects/SlowEf")]
public class SlowEf : itemEffect
{
    [SerializeField] private float amount = 2f;

    public override void itemEf(Player player)
    {
        if (player == null)
        {
            return;
        }

        player.jumpPower += amount;
        player.moveSpeed -= amount;
    }
}

// [CreateAssetMenu(fileName = "", menuName = "Effects/")]