using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPosByCamera : MonoBehaviour
{
    public static SpawnPosByCamera Instance { get; private set; }

    [SerializeField] private bool enableDrawGimoz;
    public float OffSet;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public Vector2 GetSpawnPosByCameraEdge(float offset)
    {
        OffSet = offset;
        Camera cam = Camera.main;
        if (cam == null) return Vector2.zero;

        Vector2 c = cam.transform.position;
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;

        float top = c.y + halfH + offset;
        float bottom = c.y - halfH - offset;
        float left = c.x - halfW - offset;
        float right = c.x + halfW + offset;

        float widthEdgeLength = right - left;
        float heightEdgeLength = top - bottom;
        float totalPerimeter = (widthEdgeLength * 2) + (heightEdgeLength * 2);

        float randomPoint = Random.Range(0, totalPerimeter);

        if (randomPoint < widthEdgeLength)
        {
            return new Vector2(left + randomPoint, top);
        }
        randomPoint -= widthEdgeLength;

        if (randomPoint < heightEdgeLength)
        {
            return new Vector2(right, top - randomPoint);
        }
        randomPoint -= heightEdgeLength;

        if (randomPoint < widthEdgeLength)
        {
            return new Vector2(right - randomPoint, bottom);
        }
        randomPoint -= widthEdgeLength;

        return new Vector2(left, bottom + randomPoint);
    }

    public Vector2 GetPointOnEdge(EdgeType edgeType)
    {
        Camera cam = Camera.main;
        if (cam == null) return Vector2.zero;

        Vector2 c = cam.transform.position;
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;

        float top = c.y + halfH + OffSet;
        float bottom = c.y - halfH - OffSet;
        float left = c.x - halfW - OffSet;
        float right = c.x + halfW + OffSet;

        switch (edgeType)
        {
            case EdgeType.Top:
                return new Vector2(Random.Range(left, right), top);
            case EdgeType.Bottom:
                return new Vector2(Random.Range(left, right), bottom);
            case EdgeType.Right:
                return new Vector2(right, Random.Range(bottom, top));
            case EdgeType.Left:
                return new Vector2(left, Random.Range(bottom, top));
            default:
                return Vector2.zero;
        }
    }

    public Vector2 GetCornerPosition(CornerType cornerType)
    {
        Camera cam = Camera.main;
        if (cam == null) return Vector2.zero;

        Vector2 c = cam.transform.position;
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;

        float top = c.y + halfH + OffSet;
        float bottom = c.y - halfH - OffSet;
        float left = c.x - halfW - OffSet;
        float right = c.x + halfW + OffSet;

        switch (cornerType)
        {
            case CornerType.TopLeft:
                return new Vector2(left, top);

            case CornerType.TopRight:
                return new Vector2(right, top);

            case CornerType.BottomRight:
                return new Vector2(right, bottom);

            case CornerType.BottomLeft:
                return new Vector2(left, bottom);

            default:
                return Vector2.zero;
        }
    }


    public EdgeType GetRandomEdge()
    {
        EdgeType[] edge = {EdgeType.Top, EdgeType.Bottom, EdgeType.Right, EdgeType.Left};
        int randomIndex = Random.Range(0, edge.Length);
        return edge[randomIndex];
    }

    void OnDrawGizmos()
    {
        if (!enableDrawGimoz) return;

        Camera cam = Camera.main;
        if (cam == null) return;

        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;
        Vector2 c = cam.transform.position;

        float offset = OffSet; 

        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(c, new Vector3(halfW * 2, halfH * 2, 0));

        Gizmos.color = Color.green;
        Vector3 size = new Vector3((halfW * 2) + (offset * 2), (halfH * 2) + (offset * 2), 0);
        Gizmos.DrawWireCube(c, size);
    }
}