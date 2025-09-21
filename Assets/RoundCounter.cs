using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RoundCounter : MonoBehaviour
{
    // Start is called before the first frame update
    private AppleTree appleTree;
    public int round = 1;
    public int scoreMileStone = 900;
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
        appleTree.appleDropDelay = (appleTree.appleDropDelay >= 0.15f) ? (appleTree.appleDropDelay - 0.05f) : appleTree.appleDropDelay;
        appleTree.speed = (Mathf.Abs(appleTree.speed) < 15f) ? (appleTree.speed * 1.35f) : appleTree.speed;
        appleTree.treeBranchChance = (appleTree.treeBranchChance <= 0.20f) ? (appleTree.treeBranchChance + 0.02f) : appleTree.treeBranchChance;
        scoreBR = 0;
    }
}
