using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UIElements;
using Unity.Collections;
using System.ComponentModel;
using System.Diagnostics;
using TMPro;
using UnityEngine.SceneManagement;

public class Tekiyoke_main : MonoBehaviour
{


    [SerializeField] SpriteRenderer blockPrefab;
    [SerializeField] SpriteRenderer charaPrefab;

    [SerializeField] Sprite renga;
    [SerializeField] Sprite enemy01;
    [SerializeField] Sprite enemy02;
    [SerializeField] Sprite enemy03;
    [SerializeField] Sprite myimage1;
    [SerializeField] Sprite myimage2;

    [SerializeField] TMP_Text scoreLabel;
    [SerializeField] TMP_Text enemyLabel;

    [SerializeField] GameObject overLabel;
    [SerializeField] GameObject resetButton;


    int[,] fieldMap =
    {
        {2,1,1,1,1,1,1,1,1,1,2},
        {1,1,1,1,1,1,1,1,1,1,1},
        {1,1,1,0,0,0,0,1,1,1,1},
        {1,1,1,0,1,1,0,1,1,1,1},
        {1,1,1,1,1,1,1,1,1,1,1},
        {1,1,1,0,1,1,0,1,1,1,1},
        {1,1,1,0,0,0,0,1,1,1,1},
        {1,1,1,1,1,1,1,1,1,1,1},
        {2,1,1,1,1,1,1,1,1,1,2}
    };

    Vector2Int[] directions =
    {
        new Vector2Int(0,1),
        new Vector2Int(0,-1),
        new Vector2Int(1,0),
        new Vector2Int(-1,0)
    };

    Vector2Int[] spawnPoints =
    {
        new Vector2Int(0,0),
        new Vector2Int(8,0),
        new Vector2Int(0,6),
        new Vector2Int(8,6)
    };



    string key = "";

    int score = 0;
    int count = 0;
    bool is_gameover = false;

    List<Vector2Int> enemy_pos_list = new List<Vector2Int>();
    List<SpriteRenderer> enemyviews = new List<SpriteRenderer>();
    


    Vector2Int playerpos = new Vector2Int(4,4);

    SpriteRenderer playerview;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Vector3 ToWorld(int x,int y)
    {
        return new Vector3(x,-y,0);
    }



    void put_block(int x,int y,Color32 color)
    {
        SpriteRenderer block = Instantiate(blockPrefab,transform);
        block.transform.localPosition = ToWorld(x,y);
        block.transform.localScale = new Vector3(79f/80f,79f / 80f,1);
        block.color = color;
    }

    void put_renga(int x,int y ,Sprite image)
    {
        SpriteRenderer block = Instantiate(charaPrefab,transform);
        block.transform.localPosition = ToWorld(x,y);
        block.sprite = image;
    }
    
    
    void Start()
    {
        for (int y = 0; y < fieldMap.GetLength(0); y++)
        {
            for (int x = 0; x < fieldMap.GetLength(1); x++)
            {
                if (fieldMap[y, x] == 1)
                {
                    put_block(x,y,new Color32(135,206,235,255));
                }
                else if (fieldMap[y,x]==2)
                {
                    put_block(x,y,new Color32(255,192,203,255));
                }
                else if (fieldMap[y,x]==0)
                {
                    put_renga(x,y,renga);
                }
                
            }
        }
        int right = fieldMap.GetLength(1) -1;
        int bottom = fieldMap.GetLength(0) -1;
        AddEnemy(new Vector2Int(0,0));
        AddEnemy(new Vector2Int(right,0));
        AddEnemy(new Vector2Int(0,bottom));
        AddEnemy(new Vector2Int(right,bottom));

        resetButton.SetActive(false);
        
        playerview = Instantiate(charaPrefab,transform);
        playerview.sortingOrder = 2;

        overLabel.SetActive(false);
    }

    void AddEnemy(Vector2Int pos)
    {
        enemy_pos_list.Add(pos);
        SpriteRenderer view = Instantiate(charaPrefab,transform);
        view.sortingOrder = 1;
        enemyviews.Add(view);
    }

    void Display_image(SpriteRenderer view,Vector2Int pos,Sprite img1,Sprite img2)
    {
        Sprite image = img1;

        if (count % 30 >= 15)
        {
            image =img2;
        }

        view.sprite = image;
        view.transform.localPosition = ToWorld(pos.x,pos.y);

    }

    public void resetGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }





    // Update is called once per frame
    void Update()
    {

        Keyboard keyboard = Keyboard.current;
        
        if (keyboard.downArrowKey.wasPressedThisFrame)
        {
            key = "Down";
        }
        else if (keyboard.upArrowKey.wasPressedThisFrame)
        {
            key = "Up";
        }
        else if (keyboard.rightArrowKey.wasPressedThisFrame)
        {
            key = "Right";
        }
        else if (keyboard.leftArrowKey.wasPressedThisFrame)
        {
            key = "Left";
        }
    }

    void FixedUpdate()
    {
        count += 1;

        bool is_player_move = false;

        int dx = 0;
        int dy = 0;

        if(key == "Down"){dy = 1;}
        if(key == "Up"){dy = -1;}
        if(key == "Right"){dx = 1;}
        if(key == "Left"){dx = -1;}

        if(dx != 0 || dy != 0)
        {
            bool is_move_ok = MoveCheck(playerpos.x + dx,playerpos.y + dy);

           if (is_move_ok)
            {
                playerpos.x += dx;
                playerpos.y +=dy;
                is_player_move = true;
            }

        }

        key = "";

        hit_check();




        if (is_player_move && !is_gameover)
        {
            score +=1;
            
            for(int i = 0; i < enemy_pos_list.Count ; i++)
            {
                while (true)
                {
                    int number = Random.Range(0,directions.Length);
                    Vector2Int nextPos = enemy_pos_list[i] + directions[number];


                    if (MoveCheck(nextPos.x, nextPos.y))
                    {
                        enemy_pos_list[i] = nextPos;
                        break;
                    }
                }
           }
        if(score == (enemy_pos_list.Count - 3) * 9)
            {
                int number = Random.Range(0,spawnPoints.Length);
                AddEnemy(spawnPoints[number]);
            }
            hit_check();
        }

        for(int i = 0; i < enemy_pos_list.Count ; i++)
        {
            if (is_gameover)
            {
                Display_image(enemyviews[i],enemy_pos_list[i],enemy03,enemy03);
            }
            else
            {
                Display_image(enemyviews[i],enemy_pos_list[i],enemy01,enemy02);
            }
        }



        Display_image(playerview,playerpos,myimage1,myimage2);

        scoreLabel.text = "score:" + score;
        enemyLabel.text = "enemy:" + enemy_pos_list.Count;

        if (is_gameover)
        {
            overLabel.SetActive(true);
            resetButton.SetActive(true);
            enabled = false;
        }

    }

    bool MoveCheck(int x,int y)
    {
        if(x < 0 || fieldMap.GetLength(1) <= x)
        {
            return false;
        }
        else if(y < 0 || fieldMap.GetLength(0) <= y)
        {
            return false;
        }
        else if(fieldMap[y,x] == 0)
        {
            return false;
        }
        
        return true;
        
    }

void hit_check()
    {
        foreach(Vector2Int enemyPos in enemy_pos_list)
        {
            if(enemyPos == playerpos)
            {
                is_gameover = true;
                break;
            }
        }
    }



}




