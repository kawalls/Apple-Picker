using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ApplePicker : MonoBehaviour
{
    // Start is called before the first frame update



    [Header("Inscribed")]
    public RoundCounter roundCounter;
    public AppleTree appleTree;
    public ScoreCounter scoreCounter;
    public GameObject basketPrefab;
    public int numBaskets = 4;
    public float basketBottomY = -14f;
    public float basketSpacingY = 2f;
    public List<GameObject> basketList;
    void Start()
    {

        GameObject roundGO = GameObject.Find("Round");
        roundCounter = roundGO.GetComponent<RoundCounter>();

        GameObject apGO = GameObject.Find("AppleTree");
        appleTree = apGO.GetComponent<AppleTree>();

        GameObject scoreGO = GameObject.Find("ScoreCounter");
        scoreCounter = scoreGO.GetComponent<ScoreCounter>();

        basketList = new List<GameObject>();
        for (int i = 0; i < numBaskets; i++)
        {
            GameObject tBasketGO = Instantiate<GameObject>(basketPrefab);
            Vector3 pos = Vector3.zero;
            pos.y = basketBottomY + (basketSpacingY * i);
            tBasketGO.transform.position = pos;
            basketList.Add(tBasketGO);
        }
    }

    public void AppleMissed()
    {
        GameObject[] appleArray = GameObject.FindGameObjectsWithTag("Apple");
        foreach (GameObject tempGO in appleArray)
        {
            Destroy(tempGO);
        }

        GameObject[] treeBranchArray = GameObject.FindGameObjectsWithTag("TreeBranch");
        foreach (GameObject tempGO in treeBranchArray)
        {
            Destroy(tempGO);
        }

        roundCounter.round++;
        roundCounter.scoreBR = 0;
        scoreCounter.score = 0;

        appleTree.speed = 1f;
        appleTree.appleDropDelay = 1f;
        appleTree.treeBranchChance = 0f;

        int basketIndex = basketList.Count - 1;
        GameObject basketGO = basketList[basketIndex];
        basketList.RemoveAt(basketIndex);
        Destroy(basketGO);


        if (basketList.Count == 0)
        {
            SceneManager.LoadScene("GameOver");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
