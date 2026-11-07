using UnityEngine;

public class InputZadanie : MonoBehaviour
{
    private float speed = 20;
    private bool follow;
    
    private void FixedUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            follow = !follow;
        }

        if (follow)
        {
            Vector3 mousePos = Input.mousePosition;
            mousePos.z = -Camera.main.transform.position.z;
            Vector3 position =  Camera.main.ScreenToWorldPoint(mousePos);
            transform.position = position;

        }
		else
        {
            Vector3 oldPosition = transform.position;
        	float horizontal = Input.GetAxis("Horizontal");
        	transform.position = new Vector3(oldPosition.x + horizontal * speed * Time.deltaTime, oldPosition.y, oldPosition.z);
		}

    }
}
