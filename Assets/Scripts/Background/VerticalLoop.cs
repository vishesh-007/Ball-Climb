using UnityEngine;

public class VerticalLoop : MonoBehaviour
{
    public Transform bg1;   
    public Transform bg2;   
    private float bgHeight;
    private Camera cam;

    void Start()
    {
        cam = Camera.main;
        bgHeight = bg1.GetComponent<SpriteRenderer>().bounds.size.y;
    }

    void Update()
    {
        float camY = cam.transform.position.y;

        if (bg1.position.y + bgHeight < camY)
            bg1.position = new Vector3(bg1.position.x, bg2.position.y + bgHeight, bg1.position.z);

        if (bg2.position.y + bgHeight < camY)
            bg2.position = new Vector3(bg2.position.x, bg1.position.y + bgHeight, bg2.position.z);
    }
}
