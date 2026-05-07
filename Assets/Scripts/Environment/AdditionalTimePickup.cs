using UnityEngine;
using UnityEngine.Events;

public class AdditionalTimePickup : MonoBehaviour
{
    [SerializeField]
    private float timeAddition = 2.0f;

    private void OnTriggerEnter(Collider other){
        if (other.CompareTag("Player")){
            MainGameSceneController.AdditionalTimePickedUp?.Invoke(timeAddition);
            Destroy(gameObject);
        }
    }
}
