using System.Collections.Generic;
using UnityEngine;

public class tomove : MonoBehaviour
{
    public List<PathNodes> pathNodes = new List<PathNodes>();

    [Header("鄰居距離")]
    public float nodeDis = 5.5f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ConvertToNoses();
        NodesNeighborConnect();
        Debug.Log($"將{pathNodes}");
    }
    void ConvertToNoses()
    {
        GameObject[] tagObj = GameObject.FindGameObjectsWithTag("Node");
        pathNodes.Clear();

        foreach (GameObject obj in tagObj)
        {
            PathNodes node = new PathNodes(obj);
            pathNodes.Add(node);
        }
        Debug.Log($"將{pathNodes.Count}轉");
    }
    void NodesNeighborConnect()
    {
        foreach (var nodeA in pathNodes)
        {
            foreach(var nodeB in pathNodes)
            {
                //if (nodeA == nodeB)continue ;
                //float distance=Vector3.Distance(nodeA.position, nodeB.position);
                //if (distance <= nodeDis)
                //{
                //    if(!nodeA.neighbors.Contains(nodeB))
                //    {
                //        nodeA.neighbors.Add(nodeB);
                //    }
                //}
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
public class PathNodes
    {
    public GameObject gameObject;//節點物件
    public Vector3 position;//世界座標
    public List<PathNode> neighbors;//可通行相鄰點

    //A*需要變數
    public float gCost;
    public float hCost;
    public float fCost => gCost + hCost;
    public PathNode parent;//回朔

    public PathNodes(GameObject obj)
    {
        gameObject = obj;
        position = obj.transform.position;
        neighbors = new List<PathNode>();
    }

    }
