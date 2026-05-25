using UnityEngine;
[CreateAssetMenu(menuName ="BallsStatue/New Ball", fileName = "New Ball")]
public class BallStatue : ScriptableObject
{
    public Material material;
    public int ballLevel;
    public float size;
    public float score;
    public BallStatue LevelUpStatue;
}