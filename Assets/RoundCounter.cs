using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RoundCounter : MonoBehaviour
{
    // Start is called before the first frame update
    private AppleTree appleTree;
    public int round = 1;
    public int roundMilestone = 2700;
    public int scoreBR = 0;
    private Text uiText;
    void Start()
    {
        uiText = GetComponent<Text>();
        GameObject treeGO = GameObject.Find("AppleTree");
        appleTree = treeGO.GetComponent<AppleTree>();
    }

    // Update is called once per frame
    void Update()
    {
        uiText.text = "Round " + round.ToString();
    }

    public void makeMeHarder()
    {
        round++;
        appleTree.appleDropDelay -= 0.25f;
        appleTree.speed *= 2.8f;
        appleTree.treeBranchChance += 0.025f;
        scoreBR = 0;
    }
}
