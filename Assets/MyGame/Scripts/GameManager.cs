using System.Collections;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{

    [SerializeField] private GameObject frostOverlay;
    [SerializeField] private ParticleSystem cursorParticles;

    public bool doubleMultiplier = false;
    public int doubleMultiplierShotsLeft = 0;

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

    [Header("Target RNG")]
    [SerializeField] private float randTarget;
    [SerializeField] private int chosenTarget;

    [SerializeField] private float time = 60f;
    private bool roundOver = false;
    private int score = 0;
    


    private void Start()
    {
        cursorParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        gameObject.GetComponent<AudioSource>().time = 1.6f;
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

            if (score >= 500)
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
            gameObject.GetComponent<AudioSource>().time = 1.6f;
            gameObject.GetComponent<AudioSource>().Play();
            
            Vector3 mousePos = Input.mousePosition;
            mousePos.z = Mathf.Abs(Camera.main.transform.position.z);

            Vector3 spawnPos = Camera.main.ScreenToWorldPoint(mousePos);
            spawnPos.z = 0f; // Keep on the 2D gameplay plane

            cursorParticles.transform.position = Camera.main.ScreenToWorldPoint(mousePos);
            cursorParticles.Emit(5);
            Debug.Log("Particles!");




        }

        if (doubleMultiplier)
        {
            frostOverlay.SetActive(true);
        }
        else
        {
            frostOverlay.SetActive(false);
        }

        if (gameObject.GetComponent<AudioSource>().time > 2.6f) 
        {
            gameObject.GetComponent<AudioSource>().Stop();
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
        
        #region randomTargetChoosing

        randTarget = Random.Range(0f, 100f);

        if (randTarget < 40)
        {
            chosenTarget = 0;
        }
        else if (randTarget < 60)
        {
            chosenTarget = 1;
        } 
        else if (randTarget < 80)
        {
            chosenTarget = 2;
        }
        else if (randTarget < 90)
        {
            chosenTarget = 3;
        }
        else
        {
            chosenTarget = 4;
        }

        Debug.Log(randTarget + ", " + chosenTarget);

        #endregion

        GameObject newTarget = Instantiate(targets[chosenTarget], parentOfTargets.transform);
        newTarget.transform.localPosition = random2DPosition;
    }

    //is called in the class Target
    public void IncrementScore(int value)
    {
        if (doubleMultiplier)
        {
            score += value * 2;
        }
        else
        {
            score += value;
        }

        print(score);

        scoreText.text = score.ToString();

    }

    public void Retry()
    {
        SceneManager.LoadScene(0);
    }

        public IEnumerator Multiplier()
    {
        doubleMultiplier = true;
        yield return new WaitForSeconds(10f);
        doubleMultiplier = false;
    }

    public void PowerUpMultiplier()
    {
        StartCoroutine(Multiplier());
    }
}
