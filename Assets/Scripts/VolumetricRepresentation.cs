using UnityEngine;

public class VolumetricRepresentation : MonoBehaviour
{

    public int boxRadius = 10;
    [Range(1, 10000)]
    public int nbLeaves = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        this.gameObject.transform.localScale = new Vector3(this.boxRadius, this.boxRadius, this.boxRadius);
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
