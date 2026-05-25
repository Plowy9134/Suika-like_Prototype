using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine;
using UnityEngine.UI;
public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject Menu;
    [SerializeField] private BallStatue[] ScriptableBalls;
    [SerializeField] private GameObject BaseBall;
    [SerializeField] private Transform SpawnPos;
    [SerializeField] private float spawnDuration;
    private GameObject onlyBall;
    private bool ballReady;
    private BallStatue nextBallStatue;
    [SerializeField] private Sprite[] Textures;
    [SerializeField] private Image nextImage;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private GameObject skillImage;
    [SerializeField] private GameObject RayExitObj;
    private bool skillReady;
    [SerializeField] private LayerMask targetMask;
    void Start()
    {
        StartCoroutine(ReadyBall());
    }
    public void SpawnBall(InputAction.CallbackContext context)
    {
        if (context.performed && ballReady)
        {
            ballReady = false;
            GoBall();
        }
    }
    private void GoBall()
    {
        onlyBall.GetComponent<Rigidbody>().isKinematic = false;
        onlyBall.transform.parent = null;
        StartCoroutine(onlyBall.GetComponent<Balls>().EnableZoneMode());
        onlyBall = null;
        StartCoroutine(ReadyBall());
        RandomProperty();

    }
    private IEnumerator ReadyBall()
    {
        yield return new WaitForSeconds(spawnDuration);
        if (Menu.activeSelf) yield break;
        if(nextBallStatue == null)
        {
            BallStatue BallStatue = ScriptableBalls[Random.Range(0, 4)];
            onlyBall = Instantiate(BaseBall, SpawnPos.position, SpawnPos.rotation);
            onlyBall.transform.parent = transform;
            onlyBall.GetComponent<ShowBall>().ballStatue = BallStatue;
            onlyBall.GetComponent<ShowBall>().BallAtch();
            onlyBall.GetComponent<Balls>().scoreManager = scoreManager;
            nextBallStatue = ScriptableBalls[Random.Range(0, 4)];
            nextImage.sprite = Textures[nextBallStatue.ballLevel];
        }
        else
        {
            onlyBall = Instantiate(BaseBall, SpawnPos.position, SpawnPos.rotation);
            onlyBall.transform.parent = transform;
            onlyBall.GetComponent<ShowBall>().ballStatue = nextBallStatue;
            onlyBall.GetComponent<ShowBall>().BallAtch();
            onlyBall.GetComponent<Balls>().scoreManager = scoreManager;
            nextBallStatue = ScriptableBalls[Random.Range(0, 4)];
            nextImage.sprite = Textures[nextBallStatue.ballLevel];
        }
        yield return new WaitForSeconds(1f);
        ballReady = true;
    }
    private void RandomProperty()
    {
        var a = Random.Range(0, 75);
        if(a == 1)
        {
            skillImage.SetActive(true);
            skillReady = true;
        }
    }
    public void Skill(InputAction.CallbackContext context)
    {
        if(context.performed&& skillReady)
        {
            Vector3 boxOrigin = RayExitObj.GetComponent<Collider>().bounds.center;
            Vector3 boxHalfExtents = RayExitObj.transform.localScale * 0.5f;
            Vector3 boxDirection = RayExitObj.transform.forward;
            float boxDistance = 1f;
            RaycastHit[] ishit = Physics.BoxCastAll(boxOrigin, boxHalfExtents, boxDirection, transform.rotation, boxDistance, targetMask);
            if (ishit.Length > 0)
            {
                GameObject[] collidedObjects = new GameObject[ishit.Length];
                for (int i = 0; i < ishit.Length; i++)
                {
                    collidedObjects[i] = ishit[i].collider.gameObject;
                }
                foreach (GameObject targetObj in collidedObjects)
                {
                    if(targetObj.GetComponent<ShowBall>().ballLevel == 0|| targetObj.GetComponent<ShowBall>().ballLevel == 1|| targetObj.GetComponent<ShowBall>().ballLevel == 2)
                    {
                        Destroy(targetObj);
                    }
                }
            }
            skillImage.SetActive(false);
            skillReady = false;
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Vector3 boxOrigin = RayExitObj.GetComponent<Collider>().bounds.center;
        Vector3 boxHalfExtents = RayExitObj.transform.localScale * 0.5f;
        Vector3 boxDirection = RayExitObj.transform.forward;
        float boxDistance = 1f;
        // Kutunun baþlangýç pozisyonunda çizilmesi
        Gizmos.DrawWireCube(boxOrigin, boxHalfExtents * 2);
        // Kutunun ileriye doðru mesafesi boyunca çizilmesi
        Gizmos.DrawWireCube(boxOrigin + boxDirection * boxDistance, boxHalfExtents * 2);
    }
}