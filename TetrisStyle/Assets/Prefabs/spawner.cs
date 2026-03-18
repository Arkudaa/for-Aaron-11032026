using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawner : MonoBehaviour
{
    public board myBoard;
    public Transform spawnPoint;
    public GameObject[] pieces;

    void Start()
    {
        Spawn();
    }

    public void Spawn()
    {
        if (myBoard == null)
        {
            Debug.LogError("myBoard is NULL");
            return;
        }

        if (spawnPoint == null)
        {
            Debug.LogError("spawnPoint is NULL");
            return;
        }

        if (pieces == null || pieces.Length == 0)
        {
            Debug.LogError("pieces array is empty");
            return;
        }

        int i = Random.Range(0, pieces.Length);
        GameObject tetramino = Instantiate(pieces[i], spawnPoint.position, Quaternion.identity);

        piece p = tetramino.GetComponent<piece>();

        if (p == null)
        {
            Debug.LogError("piece script not found on prefab");
            return;
        }

        p.board = myBoard;
    }
}
