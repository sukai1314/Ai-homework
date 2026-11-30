using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
public class WP : MonoBehaviour
{
    public List<GameObject> m_Neibors;
    public bool bLink = false;
    public int iFloor = 0;

    private void OnDrawGizmos()
    {
        if(m_Neibors != null && m_Neibors.Count > 0)
        {
            foreach(GameObject g in m_Neibors)
            {
                Gizmos.color = Color.blue;
                Gizmos.DrawLine(this.transform.position, g.transform.position);
            }
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}
