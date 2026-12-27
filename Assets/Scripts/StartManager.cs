using System.Collections;

using UnityEngine;
using UnityEngine.SceneManagement;
public class StartManager : MonoBehaviour
{

    public AudioSource click;


   public void StartTheGame()
   {
        StartCoroutine(startiko());
   }


    IEnumerator startiko()
    {
        click.Play();
        yield return new WaitForSecondsRealtime(0.5f);
        SceneManager.LoadScene("Mainscene");


    }



}
