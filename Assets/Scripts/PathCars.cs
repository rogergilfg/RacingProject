
using System.Collections.Generic;
using UnityEngine;

public class PathCars : MonoBehaviour
{
    public List<Transform> nodes;

    [SerializeField] Color gizmosColor;

    private void OnDrawGizmos()
    {
        nodes = new List<Transform>();
        Transform[] tempNodes = GetComponentsInChildren<Transform>();
        Gizmos.color = gizmosColor;
        for (int i = 0; i < tempNodes.Length; i++)
        {
            if (tempNodes[i] != transform)
            {
                nodes.Add(tempNodes[i]);
                Gizmos.DrawWireSphere(tempNodes[i].position, 1);
            }
        }

        for (int i = 0; i < nodes.Count; i++)
        {
            if (i + 1 == nodes.Count)
            {
                Gizmos.DrawLine(nodes[i].position, nodes[0].position);
            }
            else
            {
                Gizmos.DrawLine(nodes[i].position, nodes[i + 1].position);
            }

        }
    }
}