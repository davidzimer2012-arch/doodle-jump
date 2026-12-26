using UnityEngine;
using UnityEngine.Experimental.AI;

public class BonusCreator : MonoBehaviour
{
    [Header("Variables:")]
    [SerializeField]
    private float bonusSpawnChance = 0.2f;
    [SerializeField]
    private float bonusOffsetY = 0.8f;

    [SerializeField]
    private BonusData[] bonusPrefabs;
    public void TrySpawn(Transform parentPlatform)
    {
        if (Random.value > bonusSpawnChance) return;

        var bonusPos = parentPlatform.position + Vector3.up * bonusOffsetY;
        var bonus = Instantiate(bonusPrefabs[0].GetPrefab(), bonusPos, Quaternion.identity);
        bonus.transform.SetParent(parentPlatform);
    }
}
