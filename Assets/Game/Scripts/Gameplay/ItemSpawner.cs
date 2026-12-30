using System.Collections;
using UnityEngine;

public sealed class ItemSpawner : MonoBehaviour
{
    [SerializeField] private GameBalanceConfig balance; //game balance scriptable object with balance values
    [SerializeField] private GameObject positivePrefab;
    [SerializeField] private GameObject negativePrefab;
    [SerializeField] private GameObject champagnePrefab;

    private Coroutine spawnRoutine;

    public void BeginRound()
    {
        StopSpawning();
        ClearItems();
        spawnRoutine = StartCoroutine(SpawnLoop());
    }

    public void StopSpawning()
    {
        if (spawnRoutine == null) return; //no loop runing, nothing to stop
        StopCoroutine(spawnRoutine);
        spawnRoutine = null;
    }

    private IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(1f); //1s delay before first spawn
        while (true)
        {
            float roll = Random.value;
            GameObject prefab = roll <= balance.champagneItemChance
                ? champagnePrefab
                : roll <= balance.champagneItemChance + balance.positiveItemChance
                    ? positivePrefab
                    : negativePrefab; //random value decides which prefab to spawn
            float x = Random.Range(balance.spawnMinimumX, balance.spawnMaximumX); //random x spawn point
            Instantiate(prefab, new Vector3(x, balance.spawnHeight, 0f), Quaternion.identity, transform); //quaternion.identity is no rotation, transform to spawn as child of itemspawner
            yield return new WaitForSeconds(balance.spawnInterval);
        }
    }

    private void ClearItems()
    {
        foreach (Transform child in transform)
            Destroy(child.gameObject);
    }
}
