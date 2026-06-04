using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpawnHandler : MonoBehaviour
{
    [SerializeField] private float _spawnForce;
    [SerializeField] private List<GameObject> _prefabs;
    [SerializeField] private int _numberToSpawn;
    [SerializeField] private bool _usePool = true;
    [SerializeField] private bool _useAsync = true;
    
    private void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            if (_prefabs.Count == 0) return;

            if (_useAsync) {
                StartCoroutine(SpawnBatchAsync());
            }
            else
            {
                SpawnBatch();
            }
        }
    }

    private IEnumerator SpawnBatchAsync() {
        for (int i = 0; i < _numberToSpawn; i++)
        {
            SpawnOne();
            
            if (i % 10 == 0) yield return null;
        }
    }

    private void SpawnBatch() {
        for (int i = 0; i < _numberToSpawn; i++)
        {
            SpawnOne();
        }
    }
    
    private void SpawnOne()
    {
        GameObject prefab = _prefabs[Random.Range(0, _prefabs.Count)];
        GameObject instance;

        if (_usePool)
            instance = Pool.Instantiate(prefab, transform.position, Quaternion.identity);
        else
            instance = Instantiate(prefab, transform.position, Quaternion.identity);

        instance.GetComponent<Rigidbody>().AddForce(Vector3.up * _spawnForce, ForceMode.Impulse);
    }
}