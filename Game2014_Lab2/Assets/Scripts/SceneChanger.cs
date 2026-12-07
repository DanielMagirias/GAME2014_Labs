using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public void StartButtonClicked()
    {
        SceneManager.LoadScene(1);
    }

    public void TutorialButtonClicked()
    {
        SceneManager.LoadScene(2);
    }

    public void MenuButtonClicked()
    {
        SceneManager.LoadScene(0);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        SceneManager.LoadScene(0);
    }
}
