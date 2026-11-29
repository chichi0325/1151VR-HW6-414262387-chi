using System;
using UnityEngine;

[Serializable]
public class LevelConfig
{
    public string levelName = "第 1 關";
    [Min(0.1f)] public float spawnInterval = 1.2f;
    [Min(0.5f)] public float fallSpeed = 6f;
    [Range(0f, 1f)] public float bombRate = 0.25f;
    public int targetScore = 100;
}