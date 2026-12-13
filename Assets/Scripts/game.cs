using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class game : MonoBehaviour
{
    public GameObject MainMenu;
    public GameObject GameOver;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI BeeCounter;

    public GameObject Enemy;
    public GameObject Enemy2;
    public GameObject gamble;
    public Transform Maus;

    private int score;
    private int beesLeft;

    public void scoring(int amount)
    {
        score += amount;
        scoreText.text = "Score: " + score;
    }

    public void gameOver()
    {
        GameOver.SetActive(true);
    }

    public void restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void StartGame()
    {
        MainMenu.SetActive(false);
        StartCoroutine(RollBeeCounter());
    }

    IEnumerator RollBeeCounter()
    {
        BeeCounter.enabled = true;
        float delay = 0.05f;

        for (int i = 0; i < 12; i++)
        {
            BeeCounter.text = Random.Range(1, 12).ToString();
            yield return new WaitForSeconds(delay);
            delay += 0.015f;
        }

        int beeCount = ChooseBeeCount();
        BeeCounter.text = beeCount.ToString();

        if (beeCount == 11)
        {
            for (int i = 0; i < 6; i++)
            {
                yield return new WaitForSeconds(0.15f);
                BeeCounter.enabled = !BeeCounter.enabled;
            }

            yield return new WaitForSeconds(0.1f);
        }
        else
        {
            yield return new WaitForSeconds(1f);
        }

        BeeCounter.enabled = false;
        SpawnBees(beeCount);
    }

    int ChooseBeeCount()
    {
        int roll = Random.Range(0, 100);

        if (roll < 70)
            return Random.Range(6, 11);

        if (roll < 95)
            return Random.Range(1, 6);

        return 11;
    }

    void SpawnBees(int count)
    {
        beesLeft = count;

        Camera cam = Camera.main;
        float depth = -cam.transform.position.z;

        for (int i = 0; i < count; i++)
        {
            float alongEdge = Random.value;

            Vector3 spawnPoint = Random.Range(0, 4) switch
            {
                0 => new Vector3(-0.1f, alongEdge, depth),
                1 => new Vector3(1.1f, alongEdge, depth),
                2 => new Vector3(alongEdge, -0.1f, depth),
                _ => new Vector3(alongEdge, 1.1f, depth)
            };

            GameObject prefab = Enemy;

            if (Random.Range(0, 100) < 20)
                prefab = Enemy2;

            Vector3 position = cam.ViewportToWorldPoint(spawnPoint);
            GameObject bee = Instantiate(prefab, position, Quaternion.identity);
            bee.GetComponent<Bee>().Maus = Maus;
        }
    }

    public void BeeDefeated(int points)
    {
        scoring(points);
        beesLeft--;

        if (beesLeft == 0)
        {
            Camera cam = Camera.main;
            Vector3 spot = new Vector3(
                Random.Range(0.1f, 0.9f),
                Random.Range(0.1f, 0.9f),
                -cam.transform.position.z
            );

            Instantiate(gamble, cam.ViewportToWorldPoint(spot), Quaternion.identity);
        }
    }
}