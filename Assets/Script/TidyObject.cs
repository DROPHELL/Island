using UnityEngine;

public class TidyObject : MonoBehaviour
{
    public float removeTime = 3.0f;

    void Start()
    {
        Destroy(gameObject, removeTime);
    }

    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.name == "Terrain")
        {
            gameObject.name = "ground_coconut";
        }
    }
}
