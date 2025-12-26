using UnityEngine;

public class Car_Move : MonoBehaviour
{
    private float _speed = 0;
    public float speed = 5.0f;

    void Update()
    {
        transform.Translate(Vector3.right * (_speed * Time.deltaTime));
    }

    public void StartMoving()
    {
        _speed = speed;
    }
    
    public void StopMoving()
    {
        _speed = 0f;
    }
}