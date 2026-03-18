using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class piece : MonoBehaviour
{
    public board board;
    public float fallTime = 0.8f;

    private float timer;

    void Update()
    {
        if (board == null)
        {
            Debug.LogError("board is NULL in piece");
            return;
        }

        timer += Time.deltaTime;

        float currentFall = Input.GetKey(KeyCode.DownArrow) ? 0.05f : fallTime;

        if (Input.GetKeyDown(KeyCode.LeftArrow))
            Move(Vector3.left);

        if (Input.GetKeyDown(KeyCode.RightArrow))
            Move(Vector3.right);

        if (Input.GetKeyDown(KeyCode.UpArrow))
            Rotate();

        if (timer >= currentFall)
        {
            timer = 0f;

            Debug.Log("Trying to move down");

            transform.position += Vector3.down;
            SnapToGrid();

            if (!board.isValid(transform))
            {
                Debug.Log("Can't move down, locking");

                transform.position += Vector3.up;
                board.Lock(transform);

                // временно без очистки линий и нового спавна
                enabled = false;
            }
        }
    }

    void Move(Vector3 dir)
    {
        transform.position += dir;
        SnapToGrid();

        if (!board.isValid(transform))
            transform.position -= dir;
    }

    void Rotate()
    {
        transform.Rotate(0, 0, -90);

        if (!board.isValid(transform))
            transform.Rotate(0, 0, 90);
    }

    void SnapToGrid()
    {
        transform.position = new Vector3(
            Mathf.Round(transform.position.x),
            Mathf.Round(transform.position.y),
            0
        );
    }
}
