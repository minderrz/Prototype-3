using UnityEngine;

public class RepeatBackground : MonoBehaviour
{
        private Vector3 startPos;
    private float repeatWidth;

    void Start()
    {
        startPos = transform.position;
        repeatWidth = GetComponent<BoxCollider>().size.x / 2;
    }

    void Update()
    {
        if (transform.position.x < startPos.x - repeatWidth)
        {
            transform.position = startPos;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created

}
