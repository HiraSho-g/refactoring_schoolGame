using System.Collections.Generic;
using System.Xml.Serialization;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityPipeline.Microsoft.CodeAnalysis.CSharp.Syntax;

public class Snake_script
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Color32 SNAKE_COLOR = new Color32(0,255,255,255);

    public List<Vector2Int> body;

    List<SpriteRenderer> views = new List<SpriteRenderer>();

    public Snake_script(List<Vector2Int> body)
    {
        this.body = body;
    }

    public void Draw(SpriteRenderer prefab,Transform transform)
    {
        while (views.Count < body.Count)
        {
            SpriteRenderer view = Object.Instantiate(prefab, transform);
            // Python 18行: pygame.draw.rect(surface,Snake.SNAKE_COLOR,
            view.color = SNAKE_COLOR;
            // → sortingOrder は、大きいほど手前に表示される
            view.sortingOrder = 1;
            views.Add(view);
        }

            for (int i = 0; i < body.Count; i++)
        {
            views[i].transform.localPosition = new Vector3(body[i].x, -body[i].y, 0);
        }
    }

    public bool Move(KeyCode key,Foods foods,int colCnt,int rowCnt)
    {
        int x = body[0].x;
        int y = body[0].y;

        if (key == KeyCode.LeftArrow)
        {
            x -= 1;
        }
        else if (key == KeyCode.RightArrow)
        {
            x += 1;
        }
        else if (key == KeyCode.UpArrow)
        {
            y -= 1;
        }
        else if (key == KeyCode.DownArrow)
        {
            y += 1;
        }

        Vector2Int newHead = new Vector2Int(x,y);

        if(newHead == body[1])
        {
            newHead = body[0] + (body[0] - body[1]);
        }

        
        bool is_gameover = false;

        if (body.Contains(newHead))
        {
            is_gameover = true;
        }

        if (newHead.x < 0 || newHead.x >= colCnt || newHead.y < 0 || newHead.y >= rowCnt)
        {
            is_gameover = true;
        }

        body.Insert(0,newHead);

        if (foods.foodList.Contains(newHead))
        {
            foods.Move(this,newHead,colCnt,rowCnt);


            Debug.Log("get food!");
        }
        else
        {
            body.RemoveAt(body.Count -1);
        }
        return is_gameover;

    }
    
}
