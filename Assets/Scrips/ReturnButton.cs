using UnityEngine;

public class ReturnButton : MonoBehaviour
{
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject channelHolder;

    public void Return()
    {
        Time.timeScale = 1;
        optionsPanel.SetActive(false);
        channelHolder.SetActive(false);
    }
}