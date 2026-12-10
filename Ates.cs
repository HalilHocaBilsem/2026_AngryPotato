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
            Rigidbody2D rb = Patates.GetComponent<Rigidbody2D>();
            Patates.transform.position = this.transform.position;
            rb.angularVelocity = 0;
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(this.transform.right * FirlatmaGucu, ForceMode2D.Impulse);
        }
    }
}
