using UnityEngine;

public class FlyingScript : MonoBehaviour

{
    private Rigidbody2D PhysiqueJoueur;
    public float VitesseJoueur;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PhysiqueJoueur = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
