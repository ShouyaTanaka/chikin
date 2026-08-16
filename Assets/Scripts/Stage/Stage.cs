using UnityEngine;

public class Stage : MonoBehaviour
{
    [Header("Connection")]
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform endPoint;

    public Transform StartPoint => startPoint;
    public Transform EndPoint => endPoint;

    public int StageIndex { get; private set; }

    public void Initialize(int index)
    {
        StageIndex = index;
    }
}