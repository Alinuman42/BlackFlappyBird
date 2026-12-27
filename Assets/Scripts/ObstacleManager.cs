using UnityEngine;
public class ObstacleManager : MonoBehaviour
{
    [Header("Movement")]
    public bool startiko;
    [SerializeField] private float maxspeed = 5f;
    public GameObject obstacle;
    [SerializeField] public float distance = 10f;
    public LayerMask layerMask;



    ScoreManager scoremanager;

    
    

    bool checkbool;

    public int myscore;
    public  RaycastHit2D hit;

    private void OnEnable()
    {
        startiko = true;
        checkbool = true;

       scoremanager = GameObject.Find("GameManager").GetComponent<ScoreManager>();

    }

    void Update()
    {
        if (startiko)
        {
            gameObject.transform.Translate((Vector3.left * Time.deltaTime) * maxspeed);
        }

        hit = Physics2D.Raycast(obstacle.transform.position, Vector2.down, distance, layerMask);
        Debug.DrawLine(obstacle.transform.position, obstacle.transform.position + Vector3.down * distance);

        if (hit.collider && checkbool)
        {
            scoremanager.AddScore();
            checkbool = false;  
        }



    }

  


}
