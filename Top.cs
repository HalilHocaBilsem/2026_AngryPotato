using UnityEngine;
using UnityEngine.InputSystem;

public class Top : MonoBehaviour
{
    public GameObject Namlu;
    public float NamluDonusHizi = 10;

    void Update()
    {

        if (Keyboard.current.downArrowKey.isPressed)
        {
            Namlu.transform.Rotate(0, 0, -1 * NamluDonusHizi * Time.deltaTime);
        }
        else if (Keyboard.current.upArrowKey.isPressed)
        {
            Namlu.transform.Rotate(0, 0, NamluDonusHizi * Time.deltaTime);          
        }

    }
}


