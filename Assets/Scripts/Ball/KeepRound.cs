using UnityEngine;

public class KeepRound : MonoBehaviour
{
    void LateUpdate()
    {
        if (transform.localScale != Vector3.one)
            transform.localScale = Vector3.one;
    }
}