using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
	public float Speed = 5f;

	void Awake()
	{
		rb = GetComponent<Rigidbody2D>();
	}

    void Update()
    {
        float moveHorizontal = Keyboard.current.aKey.isPressed ? -1 :
                     Keyboard.current.dKey.isPressed ? 1 : 0;

        float moveVertical = Keyboard.current.wKey.isPressed ? -1 :
             Keyboard.current.sKey.isPressed ? 1 : 0;


        transform.Translate(Vector3.right * moveHorizontal * Time.deltaTime * Speed);
        transform.Translate(Vector3.down * moveVertical * Time.deltaTime * Speed);
    }
}   