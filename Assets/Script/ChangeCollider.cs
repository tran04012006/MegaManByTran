using UnityEngine;

public class ChangeCollider : MonoBehaviour
{
    private BoxCollider2D _boxCollider2D;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _boxCollider2D = GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void ColliderDown()
    {
        _boxCollider2D.offset = new Vector2(0, -1);
    }
    
    void ColliderUp()
    {
        _boxCollider2D.offset = new Vector2(0, 0);
    }
}
