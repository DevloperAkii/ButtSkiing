using UnityEngine;
using UnityEngine.Splines;

public class SplineEnvironmentPlacer : MonoBehaviour
{
    [SerializeField]
    private SplineContainer splineContainer;

    [SerializeField]
    private GameObject environmentChunckPrefab;

    private void Start()
    {
           
    }

    [ContextMenu("Create Environment")]
    public void CreateEnvironment(){
        Spline spline = splineContainer.Splines[0];
        foreach(var sp in spline.Knots){
            Instantiate(environmentChunckPrefab, splineContainer.transform.position + (Vector3)sp.Position, sp.Rotation);
        }
    }
}
