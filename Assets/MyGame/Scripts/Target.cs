using UnityEngine;

public class Target : MonoBehaviour
{
    public GameManager gameManager;
    public int value;

    private void Start()
    {
        //create a reference to the GameManager script
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        Destroy(gameObject, 2f);
    }


    private void OnMouseDown()
    {
        //call the IncrementScore() method from the GameManager Script
        gameManager.IncrementScore(value);
        Destroy(gameObject);
    }
}
