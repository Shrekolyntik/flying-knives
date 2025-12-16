using UnityEngine;

public class KnifeSpawner : MonoBehaviour
{
    public Knife KnifePrefab;

    private void Awake()
    {
        Knife.OnLogHitted += SpawnKnife;
    }

    private void SpawnKnife()
    {
        Instantiate(KnifePrefab, transform.position, Quaternion.identity);        
    }

    private void OnDestroy()
    {
        Knife.OnLogHitted -= SpawnKnife;
    }
}
