using UnityEngine;

public class Eraser : MonoBehaviour
{

    public OctreeGenerator octreeGenerator;

    private Bounds bounds;

    [Range(0.1f, 5.0f)]
    public float power = 1.0f;


    private void Start()
    {

        this.bounds = this.gameObject.GetComponent<Collider>().bounds;

    }
    private void Update()
    {


        
    }

}
