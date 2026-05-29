using UnityEngine;
using TMPro;

public class ClassSwitcher : MonoBehaviour
{
    public GameObject knight;
    public GameObject berserker;
    public GameObject viking;

    void Start()
    {
        ShowKnight();
    }

    public void ShowKnight()
    {
        knight.SetActive(true);
        berserker.SetActive(false);
        viking.SetActive(false);
    }

    public void ShowBerserker()
    {
        knight.SetActive(false);
        berserker.SetActive(true);
        viking.SetActive(false);
    }

    public void ShowViking()
    {
        knight.SetActive(false);
        berserker.SetActive(false);
        viking.SetActive(true);
    }
}