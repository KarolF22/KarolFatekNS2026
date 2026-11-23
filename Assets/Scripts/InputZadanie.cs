using UnityEngine;

public class InputZadanie : MonoBehaviour
{
    private float speed = 20;
    private bool follow;
    private bool rotate;
    
    private void FixedUpdate()
    {
        Movement();
        Rotation();

    }

    private void Movement()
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

    private void Rotation()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            rotate = !rotate;
        }

        if (rotate)
        {
            Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(
                new Vector3(Input.mousePosition.x, Input.mousePosition.y, -Camera.main.transform.position.z)
            );

            Vector3 direction = mouseWorld - transform.position;
            float lookAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 90;
            transform.eulerAngles = new Vector3(0, 0, lookAngle);
        }
    }
}
