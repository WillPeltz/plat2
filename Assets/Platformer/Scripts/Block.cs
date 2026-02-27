using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Block : MonoBehaviour
{
    // Different behavior depending on block type
    public enum BlockType
    {
        Brick,
        Question,
        Strong,
        Rock,
        Flag,
        Lava
    }

    public BlockType blockType;
    GameManager gameManager;

    // Start is called before the first frame update
    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnClicked() 
    {
        switch (blockType)
        {
            case BlockType.Brick:
                Destroy(gameObject);
                gameManager.AddScore();
                break;

            case BlockType.Question:
                gameManager.AddCoin();
                break; 

            case BlockType.Flag:
                Debug.Log("YOU WIN!");
                break;

            case BlockType.Lava:
                Debug.Log("YOU LOSE!");
                break;

            default:
                break;
        }
    }
}
