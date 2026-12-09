using System;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class EnemySpawnerScript : MonoBehaviour
{
    [SerializeField] private GameObject prefabObj;
    [SerializeField] private GameObject enemyFolder;
    [SerializeField] private bool spawnOnStart = false;

    public GameObject SpawnEnemy() // Returns spawned enemy
    {
        GameObject clonedObj = Instantiate(prefabObj, enemyFolder.transform);
        CharacterController controller = clonedObj.GetComponent<CharacterController>();
        controller.enabled = false;
        controller.transform.position = transform.position;
        controller.enabled = true;

        EnemyStateSystem stateSystem = clonedObj.gameObject.GetComponent<EnemyStateSystem>();
        stateSystem.SetEnemyState(EnemyStateSystem.EnemyState.Spawning);  
        
        return clonedObj;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyFolder = GameObject.FindGameObjectWithTag("MainEnemyFolderContainer");
        if (enemyFolder == null)
        {
            print("Error w/ initialization of refrences!");
            return;
        }

        if (spawnOnStart)
        {
            SpawnEnemy();
        }
    }
}
