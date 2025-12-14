using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed =2f ;
    [SerializeField] private float distance = 5f;
    Vector3 startPos;
    bool isMovingRight;

    // Start is called before the first frame update
    void Start()
    {
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float rightBound = startPos.x + distance;
        float leftBound = startPos.x - distance;
        if (isMovingRight) 
        {
            transform.Translate(Vector2.right * speed * Time.deltaTime);
            if(transform.position.x >= rightBound)
            {
                isMovingRight = false;
                Flip();
            }
        
        }else 
        {
            transform.Translate(Vector2.left * speed * Time.deltaTime);
            if(transform.position.x <= leftBound)
            {
                isMovingRight = true;
                Flip();
            }
        }

    }
    private void Flip()
    {
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }


}
