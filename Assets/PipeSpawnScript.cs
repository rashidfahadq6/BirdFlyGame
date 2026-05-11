using UnityEngine;

public class PipeSpawnScript : MonoBehaviour
{
    public GameObject pipe;
    public GameObject coin;

    public float spawnRate = 4f;
    private float timer = 0;

    public float heightOffset = 10;

    public float easyGap = 2.5f;
    public float hardGap = 4f;

    void Start()
{
    float difficulty = PlayerPrefs.GetFloat("Difficulty", 2f);

    if (difficulty == 3f) // Easy
    {
        spawnRate = 2.5f;
        heightOffset = easyGap;
    }
    else // Hard
    {
        spawnRate = 2f;
        heightOffset = hardGap;
    }
}

    void Update()
    {
        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            spawnPipe();
            timer = 0;
        }
    }

    void spawnPipe()
    {
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;

        Instantiate(pipe,
            new Vector3(transform.position.x,
            Random.Range(lowestPoint, highestPoint), 0),
            transform.rotation);

        if (Random.value > 0.5f)
        {
            float randomCoinY = Random.Range(lowestPoint + 2f, highestPoint - 2f);
            float randomCoinX = transform.position.x + Random.Range(2f, 5f);

            Instantiate(coin,
                new Vector3(randomCoinX, randomCoinY, 0),
                transform.rotation);
        }
    }
}