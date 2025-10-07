using UnityEngine;

public class OptionsButton : MonoBehaviour
{
    [SerializeField] private GameObject optionsPanel;   
    [SerializeField] private GameObject channelHolder;    
    [SerializeField] private bool isPause = false;

    public void SetPause()
    {
        if (isPause)
        {
            Time.timeScale = 0;
            optionsPanel.SetActive(true);
            channelHolder.SetActive(true); 
        }
        else
        {
            Time.timeScale = 1;
            optionsPanel.SetActive(false);
            channelHolder.SetActive(false);
        }
    }
}