using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransfer : MonoBehaviour
{
    [SerializeField] private string TargetScene;
    [SerializeField] private string PlayerTag;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(PlayerTag))
        {
            SceneManager.LoadScene(TargetScene);
        }
    }
}
