using System.Drawing;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject[] targets;
    public GameObject parentOfTargets;
    public GameObject winSprite;
    public Text scoreText;

    [Header("UI")]
    [SerializeField] private GameObject EndUI;
    [SerializeField] private GameObject PlayingUI;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text endScore;
    [SerializeField] private TMP_Text winText;

    

    [SerializeField] private float time = 60f;
    private bool roundOver = false;
    private int score = 0;
    


    private void Start()
    {
        EndUI.SetActive(false);
        PlayingUI.SetActive(true);
        InvokeRepeating("Spawn",1f,1f);
    }

    private void Update()
    {
        //if the player hits 10 times, the player has won and the Spawn method will not called further. 
        if(roundOver)
        {
            PlayingUI.SetActive(false);
            EndUI.SetActive(true);
            endScore.text = "Score: " + score;

            if (score >= 10)
            {
                winText.text = "YOU WON";
            }
            else
            {
                winText.text = "YOU LOSE";
            }

            CancelInvoke("Spawn");
            Destroy(GameObject.FindWithTag("Target"));
        }

        //every shoot (clicking left mouse button) produce a shooting sound.
        if (Input.GetMouseButtonDown(0))
        {
            gameObject.GetComponent<AudioSource>().Play();
        }
    }

    void FixedUpdate()
    {
        if (time > 0f)
        {
            time -= Time.fixedDeltaTime;
            timerText.text = time.ToString("00.000", CultureInfo.InvariantCulture) + "s";
            if (time <= 0)
             {
                 roundOver = true;
                 time = 0;
                 timerText.text = time.ToString("00.000", CultureInfo.InvariantCulture) + "s";
             }
        }
    }

    //Spawn a target at a random position within a specified x and y range.
    //Instantiate (make a concrete GameObject, i.e., a clone from the given prefeb target) the target as a child
    //of the GameObject ParentTargets. In this case transform.localPosition instead of transform.position is important!!
    private void Spawn()
    {
        float randomX = Random.Range(-365f, 365f);
        float randomY = Random.Range(-202f,202f);

        Vector2 random2DPosition = new Vector2(randomX, randomY);

        GameObject newTarget = Instantiate(targets[Random.Range(0, 3)], parentOfTargets.transform);
        newTarget.transform.localPosition = random2DPosition;
    }

    //is called in the class Target
    public void IncrementScore(int value)
    {
        score += value;
        print(score);

        scoreText.text = score.ToString();

    }

    public void Retry()
    {
        SceneManager.LoadScene(0);
    }
}
