using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CubeMoving : MonoBehaviour
{
    public bool _isGrounded = true;
    private Quaternion _targetRotate;
    private float _rotationSpeed = 5f;

    void Start()
    {
        Debug.Log("Hello World!!");
        _targetRotate = transform.rotation;
    }

    private void OnCollisionEnter(Collision other)
    {
        _isGrounded = true;
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.Space) && _isGrounded)
        {
            if (Input.GetKey(KeyCode.D))
            {
                _isGrounded = false;

                SetJump(50, 250, 0);
                RotationCude(0, 0, -90);
            }    

            else if (Input.GetKey(KeyCode.W))
            {
                _isGrounded = false;

                SetJump(0, 250, 50);
                RotationCude(-90, 0, 0);
            } 

            else if (Input.GetKey(KeyCode.S))
            {
                _isGrounded = false;

                SetJump(0, 250, -50);
                RotationCude(90, 0, 0);
            } 

            else if (Input.GetKey(KeyCode.A))
            {
                _isGrounded = false;

                SetJump(-50, 250, 0);
                RotationCude(0, 0, 90);
            } 
        }

        if (!_isGrounded)
            transform.rotation = Quaternion.Slerp(transform.rotation, _targetRotate, Time.deltaTime * _rotationSpeed);
    }

    private void SetJump(int x, int y, int z) => GetComponent<Rigidbody>().AddForce(new Vector3(x, y, z));

    private void RotationCude(int x, int y, int z) => transform.rotation = transform.rotation * Quaternion.Euler(x, y, -z);

}
