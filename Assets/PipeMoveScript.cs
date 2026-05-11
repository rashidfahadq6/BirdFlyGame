using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{
    public float moveSpeed;
    public float deadZone = -45;

    void Start()
    {
        float difficulty = PlayerPrefs.GetFloat("Difficulty", 2f);

        if (difficulty == 3f)
        {
            moveSpeed = 3f;
        }
        else
        {
            moveSpeed = 7f;
        }
    }

    void Update()
    {
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        if (transform.position.x < deadZone)
        {
            Destroy(gameObject);
        }
    }
}