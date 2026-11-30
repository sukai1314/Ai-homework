using UnityEngine;
using System.IO;
public class SaveWp : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject[] gos = GameObject.FindGameObjectsWithTag("Node");

        StreamWriter sw = new StreamWriter("Assets/abc.txt", false);
        Debug.Log(sw);

        string s = "";
        for (int i = 0; i < gos.Length; i++)
        {
            s = "";
            s += gos[i].name;
            s += " ";
            WP wp = gos[i].GetComponent<WP>();
            s += wp.iFloor;
            s += " ";
            s += wp.bLink;
            s += " ";
            s += wp.m_Neibors.Count;
            s += " ";
            for (int j = 0; j < wp.m_Neibors.Count; j++)
            {
                s += wp.m_Neibors[j].name;
                s += " ";
            }

            sw.WriteLine(s);
        }
        sw.Close();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
