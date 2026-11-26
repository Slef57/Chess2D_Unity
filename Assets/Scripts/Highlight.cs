using UnityEngine;

public class Highlight : MonoBehaviour
{
    [SerializeField]
    private int posX;

    [SerializeField]
    private int posY;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        posX = (int)this.gameObject.transform.position.x;
        posY = (int)this.gameObject.transform.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnMouseDown()
    {
        GameManager manager = FindAnyObjectByType<GameManager>();
        manager.MovePiece(new Vector2Int(posX, posY));
        
    }
}
