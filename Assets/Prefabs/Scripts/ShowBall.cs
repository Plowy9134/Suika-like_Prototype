using System.Collections;
using UnityEngine;
public class ShowBall : MonoBehaviour
{
    public BallStatue ballStatue;
    public int ballLevel;
    public float size;
    public BallStatue LevelUpStatue;
    public float score;
    public void BallAtch()
    {
        GetComponent<Renderer>().material = ballStatue.material;
        ballLevel = ballStatue.ballLevel;
        size = ballStatue.size;
        LevelUpStatue = ballStatue.LevelUpStatue;
        score = ballStatue.score;
        StartCoroutine(BallSize());
    }
    private IEnumerator BallSize()
    {
        while (transform.localScale != new Vector3(size, size, size))
        {
            if (transform.localScale.x - size == 0.2f)
            {
                transform.localScale = new Vector3(size, size, size);
            }
            transform.localScale = Vector3.Lerp(transform.localScale, new Vector3(size, size, size), 8f * Time.deltaTime);
            yield return null;
        }
    }
}