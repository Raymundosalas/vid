using UnityEngine;

public class MaskController : MonoBehaviour
{
    public SpriteMask mask;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            mask.enabled = !mask.enabled;
        }
    }
}
