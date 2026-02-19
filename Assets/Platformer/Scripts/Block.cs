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
        Rock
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
                break;

            case BlockType.Question:
                gameManager.AddCoin();
                break; 

            default:
                break;
        }
    }
}
