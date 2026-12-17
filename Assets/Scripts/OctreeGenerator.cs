using UnityEngine;

public class OctreeGenerator : MonoBehaviour
{

    public GameObject[] objects;
    [Range(1, 10)]
    public int octreeRadius = 10;
    [Range(1, 10)]
    public float minNodeSize = 1.0f;
    [Range(0, 10)]
    public int nbDivision = 5;

    public bool intersectionMode = false;
    public static bool intersectionModeStatic = false;

    private Octree ot;


    private void Awake()
    {

        OctreeGenerator.intersectionModeStatic = this.intersectionMode;

        this.ot = new Octree(this.objects, this.minNodeSize, this.octreeRadius, this.nbDivision);
        
    }
    private void Update()
    {

        OctreeGenerator.intersectionModeStatic = this.intersectionMode;

        this.ot = new Octree(this.objects, this.minNodeSize, this.octreeRadius, this.nbDivision);

    }


    private void OnDrawGizmos()
    {

        if (!Application.isPlaying)
        {

            return;
            
        }

        Gizmos.color = Color.green;

        Gizmos.DrawWireCube(this.ot.bounds.center, this.ot.bounds.size);

        this.ot.root.DrawNode();

    }

}