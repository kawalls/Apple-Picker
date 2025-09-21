using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AppleTree : MonoBehaviour
{

    [Header("Inscribed")]
    public GameObject applePrefab;
    public GameObject treeBranchPrefab;
    public float speed = 1f;
    public float leftAndRightEdge = 24f;
    public float changeDirChance = 0.0052f;
    public float appleDropDelay = 1f;
    public float treeBranchChance = 0f;


    // Start is called before the first frame update
    void Start()
    {
        Invoke("DropApple", 2f);
    }

    void DropApple()
    {
        if ((treeBranchChance != 0f) && (Random.value < treeBranchChance))
        {
            Invoke("DropTreeBranch", appleDropDelay);
        }
        else
        {
            GameObject apple = Instantiate<GameObject>(applePrefab);
            apple.transform.position = transform.position;
            Invoke("DropApple", appleDropDelay);
        }
    }

    void DropTreeBranch()
    {
        GameObject treeBranch = Instantiate<GameObject>(treeBranchPrefab);
        treeBranch.transform.position = transform.position;     
        Invoke("DropApple", appleDropDelay); 
    }

    // Update is called once per frame
    void Update()
    {
        // Basic Movement
        Vector3 pos = transform.position;
        pos.x += speed * Time.deltaTime;
        transform.position = pos;

        if (pos.x < -leftAndRightEdge)
        {
            speed = Mathf.Abs(speed);
        }
        else if (pos.x > leftAndRightEdge)
        {
            speed = -Mathf.Abs(speed);
        }

    }

    void FixedUpdate()
    {
       if (Random.value < changeDirChance)
        {
            speed *= -1;
        } 
    }
}
