using UnityEngine;

public class OctreeGenerator : MonoBehaviour
{

    public GameObject[] objects; // Scene Objects we want to represent in Volume.
    [Range(1, 20)]
    public int octreeRadius = 20; // Size of the bounding box.
    [Range(1, 10)]
    public float minNodeSize = 1.0f; // Minimal Size of a lef.
    [Range(0, 10)]
    public int nbDivision = 10; // Number of division we want to apply on our Octree. (Can be caped before max depending if the minNodeSize was already reached)

    public bool intersectionMode = false; // Activating the Insection Operator from the Inspector.
    public static bool intersectionModeStatic = false; // Accessing it from everywhere.

    public bool displayGrid = false; // Choosing to display every leaf from the Inspector.
    public static bool displayGridStatic = false; // Accessing it from everywhere.

    public GameObject cubeStorage; // Will store our cubes in the hierarchy. (Able to move them all at once and making the hierarchy cleaner)
    public static GameObject cubeStorageStatic; // Accessing it from everywhere.

    public Octree ot; // Our Octree.

    [Range(0, 255)]
    public int potentialThreshold = 128;
    public static int potentialThresholdStatic = 128;


    private void Awake()
    {

        OctreeGenerator.intersectionModeStatic = this.intersectionMode;
        OctreeGenerator.displayGridStatic = this.displayGrid;
        OctreeGenerator.cubeStorageStatic = this.cubeStorage;

        OctreeGenerator.potentialThresholdStatic = this.potentialThreshold;

        this.ot = new Octree(this.objects, this.minNodeSize, this.octreeRadius, this.nbDivision);
        
    }
    private void Update()
    {

        // Keeping our static parameters updated.
        OctreeGenerator.intersectionModeStatic = this.intersectionMode;
        OctreeGenerator.displayGridStatic = this.displayGrid;
        OctreeGenerator.cubeStorageStatic = this.cubeStorage;

        OctreeGenerator.potentialThresholdStatic = this.potentialThreshold;

        // Uncommentate it if you need to see how it goes with gizmos and in real time.
        //this.ot = new Octree(this.objects, this.minNodeSize, this.octreeRadius, this.nbDivision);

    }


    private void OnDrawGizmos()
    {

        if (!Application.isPlaying)
        {

            return;
            
        }

        Gizmos.color = Color.green;

        Gizmos.DrawWireCube(this.ot.bounds.center, this.ot.bounds.size); // Displaying the bounding box.

        this.ot.root.DrawNode(); // Will generate cubes for every children that might be a leaf. Recursive.

    }

}