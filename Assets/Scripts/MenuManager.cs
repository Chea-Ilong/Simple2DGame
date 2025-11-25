using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MenuManager : MonoBehaviour
{
    public Image playButton;
    
    void Start()
    {
        // Add click listener to play button
        AddClickListener(playButton);
    }
    
    void AddClickListener(Image image)
    {
        EventTrigger trigger = image.gameObject.GetComponent<EventTrigger>();
        if (trigger == null)
        {
            trigger = image.gameObject.AddComponent<EventTrigger>();
        }
        
        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = EventTriggerType.PointerClick;
        entry.callback.AddListener((data) => { PlayGame(); });
        trigger.triggers.Add(entry);
    }
    
    public void PlayGame()
    {
        SceneManager.LoadScene("Game");
    }
}
