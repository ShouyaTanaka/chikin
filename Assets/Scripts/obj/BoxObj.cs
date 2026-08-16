using System.Linq;
using UnityEngine;

public class BoxObj : ActObject
{
    enum ObjState
    {
        Close,
        Open,
        Delete
    }

    [SerializeField] private itemEffect[] ieTable = new itemEffect[0];

    [Header("View")]
    [SerializeField] private SpriteRenderer targetRenderer;
    [SerializeField] private Sprite closedSprite;
    [SerializeField] private Sprite openedSprite;

    private ObjState state = ObjState.Close;

    private void Awake()
    {
        if (targetRenderer != null && closedSprite != null)
        {
            targetRenderer.sprite = closedSprite;
        }
    }

    public override void ActPlayer(Player player)
    {
        if (state != ObjState.Close || player == null)
        {
            return;
        }

        state = ObjState.Open;

        if (targetRenderer != null && openedSprite != null)
        {
            targetRenderer.sprite = openedSprite;
        }

        if (ieTable == null || ieTable.Length == 0)
        {
            state = ObjState.Delete;
            return;
        }

        itemEffect selectedEffect = ieTable[Random.Range(0, ieTable.Length)];
        if (selectedEffect != null)
        {
            player.DoEffect(selectedEffect);
        }

        state = ObjState.Delete;
    }
}