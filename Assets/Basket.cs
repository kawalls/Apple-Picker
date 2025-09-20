using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Basket : MonoBehaviour
{
    // Start is called before the first frame update
    public ScoreCounter scoreCounter;
    public RoundCounter roundCounter;
    void Start()
    {
        GameObject scoreGO = GameObject.Find("ScoreCounter");
        GameObject roundGO = GameObject.Find("Round");
        scoreCounter = scoreGO.GetComponent<ScoreCounter>();
        roundCounter = roundGO.GetComponent<RoundCounter>();
    }

    // Update is called once per frame

    void OnCollisionEnter(Collision coll)
    {
        GameObject collidedWith = coll.gameObject;
        if (collidedWith.CompareTag("Apple"))
        {
            Destroy(collidedWith);
            scoreCounter.score += 100;
            roundCounter.scoreBR += 100;

            HighScore.TRY_SET_HIGH_SCORE(scoreCounter.score);
            if ((roundCounter.scoreBR >= roundCounter.roundMilestone) && (roundCounter.round < 4))
            {
                roundCounter.makeMeHarder();
            }
        }
        else if (collidedWith.CompareTag("TreeBranch")) // Instant Game Over
        {
            SceneManager.LoadScene("GameOver");
        }
    }

    void Update()
    {
        Vector3 mousePos2D = Input.mousePosition;

        mousePos2D.z = -Camera.main.transform.position.z;

        Vector3 mousePos3D = Camera.main.ScreenToWorldPoint(mousePos2D);

        Vector3 pos = this.transform.position;
        pos.x = mousePos3D.x;
        this.transform.position = pos;
        
    }
}
