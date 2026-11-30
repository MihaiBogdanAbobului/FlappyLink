using UnityEngine;

public class PillarSpawnScript : MonoBehaviour
{
    private float timer = 0f;
    public GameObject pillar;
    [SerializeField] private float HauteurMin;
    [SerializeField] private float HauteurMax;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer > 2)
        {
            Debug.Log("temps depassé");
            SpawnPillar();
            timer = 0;
        }
    }

    private void SpawnPillar()
    {
        float randomHauteur = Random.Range(HauteurMin, HauteurMax);
        var PositionPilier = new Vector3(transform.position.x, randomHauteur, 0.0f);
        Instantiate(pillar, PositionPilier, transform.rotation);
    }
}
