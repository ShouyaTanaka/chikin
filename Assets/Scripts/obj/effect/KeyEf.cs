using UnityEngine;

[CreateAssetMenu(fileName = "KeyEf", menuName = "Effects/KeyEf")]
public class KeyEf : itemEffect
{
    public override void itemEf(Player player)
    {
        if (player == null)
        {
            return;
        }

        player.LeftKey = KeyCode.D;
        player.RightKey = KeyCode.A;
    }
}