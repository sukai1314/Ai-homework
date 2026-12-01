using System.Collections.Generic;
using UnityEngine;

public class c_main : MonoBehaviour
{
    public GameObject m_Control;
    private NPC m_Npc;
    private bool m_bAstar=false;
    private WayPointTerrain m_wayPoints;

    public LineRenderer m_LineRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        WayPointTerrain wpt = new WayPointTerrain();
        wpt.Init();

        AStar astar = new AStar();
        astar.Init(wpt);
        m_Npc = m_Control.GetComponent<NPC>();

        if (m_LineRenderer == null)
        {
            m_LineRenderer = GetComponent<LineRenderer>();
        }

        if (m_LineRenderer != null)
        {
            m_LineRenderer.positionCount = 0;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("偵測到滑鼠左鍵點擊");
            Ray r = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit rh;
            if (Physics.Raycast(r, out rh, 1000.0f))
            {
                Debug.Log("打到: " + rh.collider.gameObject.name + " / Layer: " + LayerMask.LayerToName(rh.collider.gameObject.layer));
            }
            if (Physics.Raycast(r, out rh, 1000.0f, 1 << LayerMask.NameToLayer("terrain")))
            {
                m_bAstar = AStar.m_Instance.PerformAStar(m_Control.transform.position, rh.point);
                m_Npc.m_iCurrentPathPt = 0;
                Debug.Log(m_bAstar);
            }

        }
        if (m_bAstar)
        {
            List<Vector3> path = AStar.m_Instance.GetPath();
            int iFinal = path.Count - 1;
            int i;
            for (i = iFinal; i >= m_Npc.m_iCurrentPathPt; i--)
            {
                Vector3 sPos = path[i];
                Vector3 cPos = m_Control.transform.position;
                if (Physics.Linecast(cPos, sPos, 1 << LayerMask.NameToLayer("Wall")))
                {
                    continue;
                }
                m_Npc.m_iCurrentPathPt = i;
                m_Npc.SetTarget(sPos);
                break;
            }
        }
    }
    private void UpdatePathLine()
    {
        if (m_LineRenderer == null) return;

        if (!m_bAstar)
        {
            m_LineRenderer.positionCount = 0;
            return;
        }

        List<Vector3> path = AStar.m_Instance.GetPath();
        m_LineRenderer.positionCount = path.Count;
        for (int i = 0; i < path.Count; i++)
        {
            Vector3 pt = path[i];
            pt.y += 0.5f; // 稍微墊高 0.5 單位，避免線條與地面重疊閃爍
            m_LineRenderer.SetPosition(i, pt);
        }
    }
    private void OnDrawGizmos()
    {
        if (m_bAstar)
        {
            List<Vector3> path = AStar.m_Instance.GetPath();
            Gizmos.color = Color.blue;
            int iCount = path.Count - 1;
            int i;
            for (i = 0; i < iCount; i++)
            {
                Vector3 sPos = path[i];
                sPos.y += 1.0f;
                Vector3 ePos = path[i + 1];
                ePos.y += 1.0f;
                Gizmos.DrawLine(sPos, ePos);

            }

        }
    }

}
