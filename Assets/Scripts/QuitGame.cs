using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class QuitGame : MonoBehaviour
{
    public Image quitButton;
    
    void Start()
    {
        // Add click listener to quit button
        AddClickListener(quitButton);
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
        entry.callback.AddListener((data) => { Quit(); });
        trigger.triggers.Add(entry);
    }
    
    public void Quit()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
