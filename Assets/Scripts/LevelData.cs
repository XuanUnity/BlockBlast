using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="Level", menuName ="Data")]
public class LevelData : ScriptableObject
{
    public List<Level> levels = new List<Level>();
}
[System.Serializable]
public class Level
{
    public int row;
    public int col;
}
