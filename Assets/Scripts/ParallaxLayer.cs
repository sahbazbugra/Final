using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    public Transform target;       // Player
    public float strength = 0.05f; // uzak katman kucuk, yakin katman buyuk

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void LateUpdate()
    {
        if (target == null) return;
        float offset = target.position.x * strength;
        transform.position = new Vector3(startPos.x - offset, startPos.y, startPos.z);
    }
}
