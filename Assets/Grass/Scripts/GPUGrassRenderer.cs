using UnityEngine;
using System.Collections.Generic;

public class GPUGrassRenderer : MonoBehaviour {
    public Mesh grassBladeMesh;
    public Material grassMaterial;

    ComputeBuffer buffer;

    struct GrassData {
        public Vector3 position;
        public Vector3 normal;
        public float rotation;
        public float pad;
    }

    void Start()
    {
        GrassData[] data = new GrassData[100];

        for (int i = 0; i < data.Length; i++)
        {
            data[i].position = new Vector3(i * 0.5f, 0, 0);
            data[i].normal = Vector3.up;
            data[i].rotation = Random.value * Mathf.PI * 2f;
        }

        buffer = new ComputeBuffer(data.Length, 32);
        buffer.SetData(data);
    }

    void Update()
    {
        grassMaterial.SetBuffer("_GrassBuffer", buffer);

        Graphics.DrawMeshInstancedProcedural(
            grassBladeMesh,
            0,
            grassMaterial,
            new Bounds(Vector3.zero, Vector3.one * 1000f),
            100
        );
    }

    void OnDestroy()
    {
        buffer.Release();
    }
}
