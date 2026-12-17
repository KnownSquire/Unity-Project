
using UnityEngine;

public class FlowerCollectible : MonoBehaviour
{
    [SerializeField] private int value = 1;

    public int Value
    {
        get { return value; }
        set { this.value = value; }
    }
}
