using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetectEnemy : MonoBehaviour
{
    public static DetectEnemy Instance {get; private set;}
    public Transform player;
    public float detectRadius;
    public float dangerRadius;
    public bool enableGimoz;

    private void Awake() {
        Instance = this; 
    }

    public Vector2 GetRandomEnemy()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(player.position, detectRadius);
    
        List<Collider2D> dangerEnemies = new List<Collider2D>();
        List<Collider2D> normalEnemies = new List<Collider2D>();

        foreach (Collider2D hit in colliders)
        {
            if (hit.CompareTag("Enemy"))
            {
                float distance = Vector3.Distance(player.position, hit.transform.position);

                if (distance <= dangerRadius)
                {
                    dangerEnemies.Add(hit);
                }
                else
                {
                    normalEnemies.Add(hit);
                }
            }
        }

        if (dangerEnemies.Count > 0)
        {
            int index = Random.Range(0, dangerEnemies.Count);
            return dangerEnemies[index].transform.position;
        }
        
        if (normalEnemies.Count > 0)
        {
            int index = Random.Range(0, normalEnemies.Count);
            return normalEnemies[index].transform.position;
        }

        return (Vector2)player.position + (Random.insideUnitCircle * detectRadius);
    }

    public List<Vector2> GetRandomEnemies(int count)
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(player.position, detectRadius);
        List<Vector2> targets = new List<Vector2>();
        
        HashSet<Transform> dangerSet = new HashSet<Transform>();
        HashSet<Transform> normalSet = new HashSet<Transform>();

        foreach (Collider2D hit in colliders)
        {
            if (hit.CompareTag("Enemy"))
            {
                float distance = Vector2.Distance(player.position, hit.transform.position);
                if (distance <= dangerRadius)
                    dangerSet.Add(hit.transform);
                else
                    normalSet.Add(hit.transform);
            }
        }

        List<Transform> dangerList = new List<Transform>(dangerSet);
        List<Transform> normalList = new List<Transform>(normalSet);

        ShuffleList(dangerList);
        ShuffleList(normalList);

        List<Transform> allUniqueEnemies = new List<Transform>();
        allUniqueEnemies.AddRange(dangerList);
        allUniqueEnemies.AddRange(normalList);

        int totalUniqueEnemies = allUniqueEnemies.Count;

        for (int i = 0; i < count; i++)
        {
            if (i < totalUniqueEnemies)
            {
                targets.Add(allUniqueEnemies[i].position);
            }
            else
            {
                Vector2 randomDir = Random.insideUnitCircle.normalized;
                targets.Add((Vector2)player.position + (randomDir * detectRadius));
            }
        }

        return targets;
    }
    
    private void ShuffleList<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            T temp = list[i];
            int randomIndex = Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    public float GetQuaternion(Vector2 a, Vector2 b)
    {
        Vector2 dir = b - a;
        return Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
    }

    bool InCamera(Vector3 viewportPos)
    {
        if (viewportPos.z > 0 && viewportPos.x > 0 && viewportPos.x < 1 && viewportPos.y > 0 && viewportPos.y < 1)
        {
            return true;
        }

        return false;
    }

    void OnDrawGizmosSelected()
    {
        if (!enableGimoz) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, detectRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, dangerRadius);
    }

    
}
