using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;


public class Bird : MonoBehaviour
{
    Rigidbody2D rigidbody2;
    [Tooltip("Scalers")]

    [SerializeField] bool controlBool;
    [Range(0f,10f)]
    public float maxSpeed = 5f;  // max speed of bird ( Jump Force) 
    [Range(-12f, 5f)]
    public float minSpeed = -8f; // min speed  of bird ( Jump Force) 
    [Range(5f, 15f)]
    public float rotaitonspeed = 9f; // Time.daltTime * rotationspeed Mantigi, rotationSpeed of y-axis
    [SerializeField] float linearVelocity;  // velocity of y-axis

    [Space(20)]

    [Header("Y end axes")]
    public float maxYaxis;
    public float MinYaxis;


    [Header("Sounds")]
    public AudioSource Flysound;
    public AudioSource BirdCrash;
    public AudioSource Click;







    [Space(20)]


    [Header("Objects")]
    public GameObject EndPanel;
  

    


    void Start()
    {
       
        Time.timeScale = 1f;
        rigidbody2 = GetComponent<Rigidbody2D>();
        rigidbody2.gravityScale = 2f;
        controlBool = false;
        
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)
            && Time.timeScale > 0f)
        {
            controlBool = true;

       
        }

        linearVelocity = rigidbody2.linearVelocityY;
    }

    private void FixedUpdate()  
    {
        if (controlBool)
        {
           
            rigidbody2.linearVelocityY = maxSpeed;    
            controlBool = false;
        }
            
        if(gameObject.transform.position.y > maxYaxis || gameObject.transform.position.y < MinYaxis)
        {
       
            endgame();
        }

        LimitFallLimit();
        // Bu metot, bir de?erin belirledi?in iki s?n?r aras?nda nerede oldu?unu 0–1 aral???nda hesaplar.
        // alt sinir  // üst sinir // ölcülen deger
        var c = Mathf.InverseLerp(minSpeed, maxSpeed, rigidbody2.linearVelocityY);
      
        // Mathf.LerpAngle() iki aci arasinda yumusak gecis yapmasini saglar 
        // Rigidbody2D.MoveRotation()  kusuk fizik sistemi üzerinden dönmesini saglar
        float targetAngle = Mathf.LerpAngle(-25f, 25f, c);
       

        // Mathf.LerpAngle() iki aci arasinda yumusak gecis yapmasini saglar 
        // Rigidbody2D.MoveRotation()  kusuk fizik sistemi üzerinden dönmesini saglar
        float smoothAngle = Mathf.LerpAngle(rigidbody2.rotation, targetAngle, rotaitonspeed * Time.fixedDeltaTime);

        rigidbody2.MoveRotation(smoothAngle);

    }

    void LimitFallLimit()
    {                                      
        if (rigidbody2.linearVelocityY <= minSpeed)
        {
            rigidbody2.linearVelocityY = minSpeed;
        }

    }
  

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider != null && collision.collider.CompareTag("obstacles")) // varsa demek bu mal essek ya
        {
            endgame();
        }

    }



   

    public void endgame()
    {
        BirdCrash.Play();
        Time.timeScale = 0;
        EndPanel.SetActive(true);
    }

    public void RestartGame()
    {
        StartCoroutine(restart());
    }

    public void MainMenu()
    {
        StartCoroutine(menu());
    }
 

   IEnumerator  menu()
   {
        Click.Play();
        yield return new WaitForSecondsRealtime(0.5f);
        Time.timeScale = 1f;
        SceneManager.LoadScene("Startscene");
    }

   IEnumerator restart()
    {
        Click.Play();
        yield return new WaitForSecondsRealtime(0.5f);
        Time.timeScale = 1f;
        SceneManager.LoadScene("Mainscene");
    }
    public void PlayFlapSound()
    {
        if (!Flysound.isPlaying)
        {
            Flysound.Play();
        }
    }
}
