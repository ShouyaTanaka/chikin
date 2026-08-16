using UnityEngine;

[CreateAssetMenu(fileName = "ZoomEf", menuName = "Effects/ZoomEf")]
public class ZoomEf : itemEffect
{
    [SerializeField] private float zoomAmount = 1.5f;
    [SerializeField] private float minOrthographicSize = 3f;
    [SerializeField] private float cameraYShift = 1.75f;

    public override void itemEf(Player player)
    {
        if (player == null)
        {
            return;
        }

        Camera cam = player.followCamera;
        if (cam == null)
        {
            return;
        }

        if (cam.orthographic)
        {
            cam.orthographicSize = Mathf.Max(minOrthographicSize, cam.orthographicSize - zoomAmount);
            player.AddCameraOffset(new Vector3(0f, -cameraYShift, 0f));
            return;
        }

        cam.fieldOfView = Mathf.Max(20f, cam.fieldOfView - zoomAmount * 10f);
        player.AddCameraOffset(new Vector3(0f, -cameraYShift, 0f));
    }
}
