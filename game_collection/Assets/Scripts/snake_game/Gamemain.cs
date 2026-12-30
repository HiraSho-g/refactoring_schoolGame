using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using JetBrains.Annotations;
using Newtonsoft.Json.Serialization;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.PlayerLoop;
using UnityEngine.TerrainTools;
using UnityEngine.TextCore;
using TMPro;
using UnityEngine.SceneManagement;



public class Gamemain : MonoBehaviour
{
    [SerializeField] SpriteRenderer blockPrefabs;
    [SerializeField] SpriteRenderer foodPrefabs;
    [SerializeField] GameObject overLabel;
    [SerializeField] TMP_Text scoreLabel;
    [SerializeField] GameObject resetButton;



    const int BLOCK_ROWS = 30;  //     # マスの縦の数 20
    const int BLOCK_COLS = 30 ;//     # マスの横の数 20

    const int FOOD_COUNT = 100           ; //                  # エサの数
    Color32 LINE_COLOR = new Color32(64,64,64,255); //                 # 区切り線の色

    KeyCode key = KeyCode.DownArrow;

    bool is_gameover = false;
    
    Snake_script snake;
    Foods foods;


    void Start()
    {
        overLabel.SetActive(false);
        resetButton.SetActive(false);
        List<Vector2Int> fBody = new List<Vector2Int>();
        fBody.Add(new Vector2Int(10, 10));
        fBody.Add(new Vector2Int(10, 9));
        fBody.Add(new Vector2Int(10, 8));

        
        snake = new Snake_script(fBody);
        
        foods = new Foods();
        
        for(int i=0;i < FOOD_COUNT ; i++)
        {
            foods.Add(snake,BLOCK_COLS,BLOCK_ROWS);
        }
        
        MakeBoard();
        Paint(snake,foods);
        InvokeRepeating("Tick",0.05f,0.05f);
        
    }
    
    void Tick()
    {
        is_gameover = snake.Move(key,foods,BLOCK_COLS,BLOCK_ROWS);
        Paint(snake,foods);
        if (is_gameover)
        {
            overLabel.SetActive(true);
            resetButton.SetActive(true);
            CancelInvoke("Tick");
        }
    }


    public void ResetGAME()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void Paint(Snake_script snake,Foods foods)
    {

        snake.Draw(blockPrefabs,transform);
        foods.Draw(foodPrefabs,transform);
        scoreLabel.text = "SCORE:"+(snake.body.Count - 3 );

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            key = KeyCode.LeftArrow;
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            key = KeyCode.RightArrow;
        }
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            key = KeyCode.UpArrow;
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            key = KeyCode.DownArrow;
        }


        
    }

    void MakeBoard()
    {
        float centerX = (BLOCK_COLS - 1) / 2f;
        float centerY = -(BLOCK_ROWS - 1) / 2f;

        MakeBlock(centerX, centerY, BLOCK_COLS, BLOCK_ROWS, Color.black, 0);

        for (int index = 0; index < BLOCK_COLS; index++)
        {
            MakeBlock(index - 0.5f, centerY, 0.1f, BLOCK_ROWS, LINE_COLOR, 3);
        }

        for (int index = 0; index < BLOCK_ROWS; index++)
        {
            MakeBlock(centerX, -index + 0.5f, BLOCK_COLS, 0.1f, LINE_COLOR, 3);
        }
    }

    void MakeBlock(float x, float y, float width, float height, Color32 color, int order)
    {
        SpriteRenderer block = Instantiate(blockPrefabs, transform);
        block.transform.localPosition = new Vector3(x, y, 0);
        block.transform.localScale = new Vector3(width, height, 1);
        block.color = color;
        block.sortingOrder = order;
    }
}
