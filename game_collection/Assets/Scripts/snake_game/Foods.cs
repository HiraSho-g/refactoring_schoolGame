using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public class Foods
{
    Color32 FOOD_COLOR = new Color32(0,255,0,255);

    public List<Vector2Int> foodList;

    List<SpriteRenderer> views = new List<SpriteRenderer>();

    public Foods()
    {
        foodList = new List<Vector2Int>();
    }

    public void Add(Snake_script snake,int colCnt,int rowCnt)
    {
        while (true)
        {
            int col = Random.Range(0,colCnt);
            int row = Random.Range(0,rowCnt);

            Vector2Int pos  = new Vector2Int(col,row);

            if (foodList.Contains(pos))//if pos in food_list
            {
                continue;
            }
            if (snake.body.Contains(pos))
            {
                continue;    
            }
            foodList.Add(pos);

            break;

        }
    }

    public void Draw(SpriteRenderer prefab,Transform transform)
    {
        while (views.Count < foodList.Count)
        {
            SpriteRenderer view = Object.Instantiate(prefab, transform);
            view.color = FOOD_COLOR;
            view.sortingOrder = 2;
            views.Add(view);
        }

        for (int i = 0; i < foodList.Count; i++)
        {
            views[i].transform.localPosition = new Vector3(foodList[i].x, -foodList[i].y, 0);
        }

    }
    public void Move(Snake_script snake,Vector2Int pos,int colCnt,int rowCnt)
    {
        Add(snake,colCnt,rowCnt);

        int idx = foodList.IndexOf(pos);

        foodList.RemoveAt(idx);

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
