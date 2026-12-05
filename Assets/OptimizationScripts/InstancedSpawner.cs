using UnityEngine;

// Draws N copies of a mesh with GPU instancing. No GameObjects are created.
public class InstancedSpawner : MonoBehaviour
{
    public Mesh mesh;
    public Material material;   // must have "Enable GPU Instancing" ticked
    public int count = 500;     // DrawMeshInstanced limit is 1023 per call
    public float radius = 20f;
    public int seed = 12345;    // same seed as NormalSpawner -> identical layout

    Matrix4x4[] matrices;

    void Start()
    {
        count = Mathf.Min(count, 1023);
        material.enableInstancing = true;
        matrices = new Matrix4x4[count];

        var prevState = Random.state;
        Random.InitState(seed);

        for (int i = 0; i < count; i++)
        {
            Vector3 pos = transform.position + Random.insideUnitSphere * radius;
            matrices[i] = Matrix4x4.TRS(pos, Random.rotation, Vector3.one);
        }

        Random.state = prevState;
    }

    void Update()
    {
        // One call draws every instance.
        Graphics.DrawMeshInstanced(mesh, 0, material, matrices, count);
    }

    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 300, 25),
            "GPU Instanced: " + count + "  |  " + (1f / Time.smoothDeltaTime).ToString("F0") + " FPS");
    }
}
