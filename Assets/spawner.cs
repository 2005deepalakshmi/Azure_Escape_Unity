using UnityEngine;

public class spawner : MonoBehaviour
{
    public GameObject capprefab;
    Vector2 screenHalf;
    float secondsBetween ;
    float newSpanTime;
    public Vector2 spanMinMax;
    public float spanRotMax;
    void Start()
    {
        screenHalf = new Vector2(Camera.main.aspect * Camera.main.orthographicSize, Camera.main.orthographicSize);
    }

    void Update()
    {
        if (Time.time > newSpanTime)
        {
            float secondsBetween = Mathf.Lerp(spanMinMax.y, spanMinMax.x, Difficulty.getDifficultyPercent());
            newSpanTime = Time.time + secondsBetween;
            float spanSize = Random.Range(spanMinMax.x, spanMinMax.y);
            float spanRot = Random.Range(-spanRotMax, spanRotMax);

            Vector2 spawnpos = new Vector2(Random.Range(-screenHalf.x, screenHalf.x), screenHalf.y+spanSize/2);
            GameObject newblock = (GameObject)Instantiate(capprefab, spawnpos, Quaternion.Euler(Vector3.forward*spanRot));
            newblock.transform.localScale = Vector2.one * spanSize;
        }
    }
} 