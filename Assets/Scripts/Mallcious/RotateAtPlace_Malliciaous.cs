using UnityEngine;

public class RotateAtPlace_Malliciaous : MonoBehaviour
{
    [SerializeField]
    private float rotationSpeed = 50.0f;

    private void Update(){
        transform.Rotate(transform.up, rotationSpeed * Time.deltaTime);
    }
}
