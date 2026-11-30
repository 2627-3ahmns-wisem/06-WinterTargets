using UnityEngine;

public class Target : MonoBehaviour
{
    
    public GameManager gameManager;
    public int value;
    public float maxSpeed;

    private Vector2 targetMovement;
    

    private void Start()
    {
        //create a reference to the GameManager script
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        Destroy(gameObject, 2f);

        targetMovement = new Vector2(Random.Range(-maxSpeed, maxSpeed), Random.Range(-maxSpeed, maxSpeed));
    }

    private void FixedUpdate()
    {
        transform.Translate(targetMovement * Time.fixedDeltaTime);
    }

    private void OnMouseDown()
    {
        //call the IncrementScore() method from the GameManager Script
        gameManager.IncrementScore(value);
        Destroy(gameObject);
    }
}
