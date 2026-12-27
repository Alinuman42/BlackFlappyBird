using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [Header("TextmeshProUGUI")]
    public TextMeshProUGUI Mytext;
    public int score;
    private void Start()
    {
        score = 0;
        Mytext.text = score.ToString();

    }

    public void AddScore( )
    {
        score = score + 1;   
        Mytext.text = score.ToString();    

    }

}
