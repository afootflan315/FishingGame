using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fish : MonoBehaviour
{
    [Tooltip("基础分数")]
    public int baseScore = 10;
    [Tooltip("是否为稀有鱼")]
    public bool isRare = false;

    public int totalScore => isRare ? baseScore * 3 : baseScore; // 计算最终分数
    private bool isCaught = false;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        // 稀有鱼显示金色
        if (isRare)
        {
            spriteRenderer.color = new Color(1f, 0.8f, 0f); // 金色
        }
    }

    // 被钓到时调用
    public void BeCaught()
    {
        if (isCaught) return;
        isCaught = true;
        gameObject.SetActive(false); // 隐藏被钓到的鱼
    }
}