using System.Collections;
using System.Collections.Generic;
using System.Data;
using UnityEngine;

public class board : MonoBehaviour
{
    public int width = 10;
    public int height = 20;

    private Transform[,] grid;

    void Awake()
    {
        grid = new Transform[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                grid[x, y] = null;
            }
        }
    }

    Vector2Int Cell(Vector3 pos)
    {
        return new Vector2Int(Mathf.RoundToInt(pos.x), Mathf.RoundToInt(pos.y));
    }

    public bool isValid(Transform piece)
    {
        foreach (Transform b in piece)
        {
            Vector2Int c = Cell(b.position);

            if (c.y >= height)
            {
                if (c.x < 0 || c.x >= width) return false;
                continue;
            }

            if (c.x < 0 || c.x >= width || c.y < 0) return false;

            if (grid[c.x, c.y] != null && grid[c.x, c.y].parent != piece)
                return false;
        }

        return true;
    }

    public void Lock(Transform piece)
    {
        foreach (Transform b in piece)
        {
            Vector2Int c = Cell(b.position);

            if (c.x < 0 || c.x >= width || c.y < 0 || c.y >= height)
                continue;

            grid[c.x, c.y] = b;
        }
    }

    public void ClearLines()
    {
        for (int y = 0; y < height; y++)
        {
            if (RowFull(y))
            {
                DeleteRow(y);
                DropAbove(y);
                y--;
            }
        }
    }

    bool RowFull(int y)
    {
        for (int x = 0; x < width; x++)
        {
            if (grid[x, y] == null) return false;
        }
        return true;
    }

    void DeleteRow(int y)
    {
        for (int x = 0; x < width; x++)
        {
            Destroy(grid[x, y].gameObject);
            grid[x, y] = null;
        }
    }

    void DropAbove(int y)
    {
        for (int row = y + 1; row < height; row++)
        {
            for (int x = 0; x < width; x++)
            {
                if (grid[x, row] != null)
                {
                    grid[x, row - 1] = grid[x, row];
                    grid[x, row] = null;
                    grid[x, row - 1].position += Vector3.down;
                }
            }
        }
    }

}
