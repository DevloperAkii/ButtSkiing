using UnityEngine;
using UnityEngine.SceneManagement;

public class KillZone : MonoBehaviour
{

    //Can be trigger
    private void OnTriggerEnter(Collider other){
        if(other.CompareTag("Player")){
            MainGameSceneController.PlayerDied.Invoke();
        }
    }

    //Can be solid
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player")){
            MainGameSceneController.PlayerDied.Invoke();
        }
    }
}
