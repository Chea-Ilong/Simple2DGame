using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class GameManager : MonoBehaviour
{
    [Header("UI References")]
    public Image rockButton;
    public Image paperButton;
    public Image scissorButton;
    
    [Header("Display Images")]
    public Image playerChoiceImage;
    public Image computerChoiceImage;
    
    [Header("Choice Sprites")]
    public Sprite rockSprite;
    public Sprite paperSprite;
    public Sprite scissorSprite;
    public Sprite unknownSprite;
    
    [Header("Display Text")]
    public TextMeshProUGUI resultText;
    public TextMeshProUGUI playerScoreText;
    public TextMeshProUGUI computerScoreText;
    
    private int playerScore = 0;
    private int computerScore = 0;
    
    void Start()
    {
        // Add EventTrigger components for click detection
        AddClickListener(rockButton, Choice.Rock);
        AddClickListener(paperButton, Choice.Paper);
        AddClickListener(scissorButton, Choice.Scissor);
        
        UpdateScoreDisplay();
        ResetDisplay();
    }
    
    void AddClickListener(Image image, Choice choice)
    {
        EventTrigger trigger = image.gameObject.GetComponent<EventTrigger>();
        if (trigger == null)
        {
            trigger = image.gameObject.AddComponent<EventTrigger>();
        }
        
        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = EventTriggerType.PointerClick;
        entry.callback.AddListener((data) => { PlayerChoice(choice); });
        trigger.triggers.Add(entry);
    }
    
    void PlayerChoice(Choice choice)
    {
        // Get computer's random choice
        Choice computerChoice = GetRandomChoice();
        
        // Display choice images
        playerChoiceImage.sprite = GetSpriteForChoice(choice);
        computerChoiceImage.sprite = GetSpriteForChoice(computerChoice);
        
        // Show the images
        playerChoiceImage.enabled = true;
        computerChoiceImage.enabled = true;
        
        // Determine winner
        string result = DetermineWinner(choice, computerChoice);
        resultText.text = result;
        
        // Show result text
        resultText.gameObject.SetActive(true);
        
        // Update score display
        UpdateScoreDisplay();
    }
    
    Sprite GetSpriteForChoice(Choice choice)
    {
        switch (choice)
        {
            case Choice.Rock:
                return rockSprite;
            case Choice.Paper:
                return paperSprite;
            case Choice.Scissor:
                return scissorSprite;
            default:
                return unknownSprite;
        }
    }
    
    Choice GetRandomChoice()
    {
        int random = Random.Range(0, 3);
        return (Choice)random;
    }
    
    string DetermineWinner(Choice player, Choice computer)
    {
        if (player == computer)
        {
            return "It's a Tie!";
        }
        
        bool playerWins = false;
        
        if (player == Choice.Rock && computer == Choice.Scissor)
            playerWins = true;
        else if (player == Choice.Paper && computer == Choice.Rock)
            playerWins = true;
        else if (player == Choice.Scissor && computer == Choice.Paper)
            playerWins = true;
        
        if (playerWins)
        {
            playerScore++;
            return "You Win!";
        }
        else
        {
            computerScore++;
            return "Computer Wins!";
        }
    }
    
    void UpdateScoreDisplay()
    {
        playerScoreText.text = "" + playerScore;
        computerScoreText.text = "" + computerScore;
    }
    
    void ResetDisplay()
    {
        playerChoiceImage.sprite = unknownSprite;
        computerChoiceImage.sprite = unknownSprite;
        playerChoiceImage.enabled = true;
        computerChoiceImage.enabled = true;
        
        // Hide result text at start
        resultText.gameObject.SetActive(false);
    }
    
    public void ResetGame()
    {
        playerScore = 0;
        computerScore = 0;
        UpdateScoreDisplay();
        ResetDisplay();
    }
}
