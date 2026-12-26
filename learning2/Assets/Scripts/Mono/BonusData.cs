using UnityEngine;

[CreateAssetMenu(fileName = "BonusData", menuName = "ScriptableObjects/BonusData", order = 1)]
public class BonusData : ScriptableObject
{
    [SerializeField]
    private GameObject prefab;
    [Min(0)]
    [SerializeField]
    private int weight;

    public GameObject GetPrefab() { return prefab; }
    public int GetWeight() { return weight; }
}
