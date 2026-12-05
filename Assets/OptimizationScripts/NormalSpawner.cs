using UnityEngine;

// Spawns N regular GameObjects, each with its own MeshFilter + MeshRenderer.
public class NormalSpawner : MonoBehaviour
{
    public Mesh mesh;
    public Material material;
    public int count = 500;
    public float radius = 20f;
    public int seed = 12345;   // same seed as InstancedSpawner -> identical layout

    void Start()
    {
        // Use a copy of the material with instancing OFF, so this really is the
        // "normal" path. (With instancing on, Unity would batch these anyway.)
        var mat = new Material(material);
        mat.enableInstancing = false;

        var prevState = Random.state;
        Random.InitState(seed);

        for (int i = 0; i < count; i++)
        {
            var go = new GameObject("Object " + i);
            go.transform.SetParent(transform);
            go.transform.position = transform.position + Random.insideUnitSphere * radius;
            go.transform.rotation = Random.rotation;

            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
        }

        Random.state = prevState;
    }

    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 300, 25),
            "Normal GameObjects: " + count + "  |  " + (1f / Time.smoothDeltaTime).ToString("F0") + " FPS");
    }
}
