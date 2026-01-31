using UnityEngine;
using UnityEngine.SceneManagement;
public class CambiaScena : MonoBehaviour
{
    void Awake()
    {
        Debug.Log("S");
    }
    public void Bottone_Cambia_Scena()
    {
        SceneManager.LoadScene("1_Park");
        Debug.Log("AA");
    }

    public void GoScene(int index)
    {
        SceneManager.LoadScene(index);
    }
}
