using UnityEngine;
using UnityEngine.SceneManagement;

public class RetryButton : MonoBehaviour
{
    public void OnRetryClick()
    {
        Debug.Log("---retry---");
        SceneManager.LoadScene(0); 
    }
}
