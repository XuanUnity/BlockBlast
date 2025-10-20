using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cell : MonoBehaviour
{
    [SerializeField] private GameObject block;
    [SerializeField] private SpriteRenderer sprite;
    public bool isBlock;


    public void SetActiveBlock(bool  active)
    {
        block.SetActive(active);
    }
}
