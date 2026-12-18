using System.Linq;
using UnityEngine;

public class Painter : MonoBehaviour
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

        this.Intersects(this.octreeGenerator.ot.root);
        
    }


    private void Intersects(OctreeNode nodeToCheck) // We check if this Sphere intersect with any Node. Recursive.
    {

        // End Case.
        if (nodeToCheck.IsLeaf)
        {

            Bounds boundsToCheck = nodeToCheck.bounds;

            // We calculate the pos of the Sphere Surface that is the closest to the Node.
            Vector3 heading = boundsToCheck.center - this.bounds.center;
            float distance = heading.magnitude;
            Vector3 sphereBoundClosestPos = this.bounds.center + (heading / distance) * this.bounds.extents.x;

            // We check if that pos is in any Node Bound.
            bool isAroundSphere = sphereBoundClosestPos.x >= boundsToCheck.min.x && sphereBoundClosestPos.x <= boundsToCheck.max.x && sphereBoundClosestPos.y >= boundsToCheck.min.y && sphereBoundClosestPos.y <= boundsToCheck.max.y && sphereBoundClosestPos.z >= boundsToCheck.min.z && sphereBoundClosestPos.z <= boundsToCheck.max.z;
            bool isInsideSphere = distance <= this.bounds.extents.x; // We check if any Node is located inside our Sphere.

            if (isAroundSphere || isInsideSphere) // If any intersection...
            {

                // We increment potential of the node.
                if (!(nodeToCheck.potential == 255))
                {

                    nodeToCheck.potential += this.power;

                    if (nodeToCheck.potential > 255)
                    {

                        nodeToCheck.potential = 255;

                    }

                }

                // If Potential Threshold is reached and no cube is already generated on the Node. We Generate a new Cube.
                if (nodeToCheck.potential >= OctreeGenerator.potentialThresholdStatic && nodeToCheck.cube == null)
                {

                    Debug.Log("I would create a cube there.");

                    nodeToCheck.cube = GameObject.CreatePrimitive(PrimitiveType.Cube);

                    nodeToCheck.cube.transform.position = nodeToCheck.bounds.center;
                    nodeToCheck.cube.transform.localScale = nodeToCheck.bounds.size;
                    nodeToCheck.cube.transform.SetParent(OctreeGenerator.cubeStorageStatic.transform);

                }

            }

        }
        else // Otherwhise, we try with every child of current node until leaves.
        {

            for (int i = 0; i < 8; i++)
            {

                this.Intersects(nodeToCheck.children[i]);
                
            }

        }

    }

}
