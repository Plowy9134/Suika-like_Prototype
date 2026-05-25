using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Balls : MonoBehaviour
{
    [SerializeField] private float zoneEnableTime;
    [SerializeField] private Color ZoneColor;
    [SerializeField] private Color BaseColor;
    [SerializeField] private float colortime;
    public ScoreManager scoreManager;
    private bool inZone;
    private float timer;
    private bool zoneMode;
    private bool inCoroutine;
    private void OnCollisionEnter(Collision collision)
    {    
        if(collision.transform.CompareTag("Ball"))
        {
            if (collision.transform.GetComponent<ShowBall>().ballLevel == GetComponent<ShowBall>().ballLevel)
            {
                var showBall = collision.transform.GetComponent<ShowBall>();
                var manager = collision.transform.GetComponent<Balls>();
                if (showBall.LevelUpStatue == null)
                {
                    manager.GoManager(showBall.score, false);
                    Destroy(gameObject);
                }
                else
                {
                    manager.GoManager(showBall.score, false);
                    showBall.ballStatue = showBall.LevelUpStatue;
                    showBall.BallAtch();
                }
                collision.transform.position = (transform.position + collision.transform.position) / 2;
                Destroy(gameObject);
                return;
            }
        }
    }
    private void OnCollisionStay(Collision collision)
    {
        if (collision.transform.CompareTag("Ball"))
        {
            if (collision.transform.GetComponent<ShowBall>().ballLevel == GetComponent<ShowBall>().ballLevel)
            {
                var showBall = collision.transform.GetComponent<ShowBall>();
                var manager = collision.transform.GetComponent<Balls>();
                if (showBall.LevelUpStatue == null)
                {
                    manager.GoManager(showBall.score,true);
                    Destroy(gameObject);
                }
                else
                {
                    manager.GoManager(showBall.score, true);
                    showBall.ballStatue = showBall.LevelUpStatue;
                    showBall.BallAtch();
                }
                collision.transform.position = (transform.position + collision.transform.position) / 2;
                Destroy(gameObject);
                return;
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.transform.CompareTag("DeathZone"))
        {
            inZone = false;
            StartCoroutine(ColorTransiitonExit());
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("DeathZone") && zoneMode && !inCoroutine)
        {
            StartCoroutine(GameManager());
            StartCoroutine(ColorTransition());
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.transform.CompareTag("DeathZone") && zoneMode && !inCoroutine)
        {
            StartCoroutine(GameManager());
            StartCoroutine(ColorTransition());
        }
    }
    public void GoManager(float plusScore,bool combo)
    {
        StartCoroutine(scoreManager.UpScore(plusScore,combo));
    }
    public IEnumerator EnableZoneMode()
    {
        yield return new WaitForSeconds(zoneEnableTime);
        zoneMode = true;
    }
    private IEnumerator GameManager()
    {
        inCoroutine = true;
        inZone = true;
        while(inZone)
        {
            timer++;
            if (timer >= 3)
            {
                EndGame();
            }
            yield return new WaitForSeconds(1f);
        }
        if(!inZone)
        {
            timer = 0f;
            inCoroutine = false;
        }
    }
    private IEnumerator ColorTransition()
    {
        Material mymat = GetComponent<Renderer>().material;
        mymat.DisableKeyword("_EMISSION");
        while (inZone&& mymat.GetColor("_EmissionColor") != ZoneColor)
        {
            mymat.SetColor("_EmissionColor", new Color(ZoneColor.r, ZoneColor.g, ZoneColor.b, 5f) * 10f);
            mymat.EnableKeyword("_EMISSION");
            yield return null;
        }
    }
    private IEnumerator ColorTransiitonExit()
    {
        Material mymat = GetComponent<Renderer>().material;
        mymat.DisableKeyword("_EMISSION");
        while (!inZone && mymat.GetColor("_EmissionColor") != BaseColor)
        {
            mymat.SetColor("_EmissionColor", new Color(BaseColor.r, BaseColor.g, BaseColor.b, 5f) * 10f);
            mymat.EnableKeyword("_EMISSION");
            yield return null;
        }
    }
    private void EndGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}