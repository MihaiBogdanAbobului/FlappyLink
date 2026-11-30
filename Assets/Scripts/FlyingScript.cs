using UnityEngine;

public class FlyingScript : MonoBehaviour

{
    [SerializeField] private Rigidbody2D PhysiqueJoueur;
    [SerializeField] private float VitesseSautJoueur;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            PhysiqueJoueur.linearVelocityY = VitesseSautJoueur;
        }
    }
}
