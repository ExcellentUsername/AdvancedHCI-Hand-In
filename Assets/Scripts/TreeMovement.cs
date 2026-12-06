using UnityEngine;

public class TreeMovement : MonoBehaviour
{
    public StressManager stressManager;
    public Material terrainShader; 
    
    public Transform[] blocks;      // pivot at each block's centre, along +Z
    public Transform player;
    public float blockLength = 10f;
    private float distance;

    void Awake()
    {
        // This object's direct children, in Hierarchy order
        blocks = new Transform[transform.childCount];
        for (int i = 0; i < blocks.Length; i++)
            blocks[i] = transform.GetChild(i);
    }

    void Update()
    {
        float step = stressManager.speed * Time.deltaTime;
        distance += step;
        terrainShader.SetFloat("_Distance", distance);
        foreach (var b in blocks)
        {
            b.position += Vector3.back * step;
            if (b.position.z < player.position.z - blockLength)
                b.position += Vector3.forward * blockLength * blocks.Length;
        }
}
}