using UnityEngine;
using UnityEngine.InputSystem;

public class Ates : MonoBehaviour
{

    public GameObject Patates;
    public float FirlatmaGucu;

  

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            var yeniPate=Instantiate(Patates);

            Rigidbody2D rb = yeniPate.GetComponent<Rigidbody2D>();
            yeniPate.transform.position = this.transform.position;
            rb.angularVelocity = 0;
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(this.transform.right * FirlatmaGucu, ForceMode2D.Impulse);             
            
        }

        
    }
}
