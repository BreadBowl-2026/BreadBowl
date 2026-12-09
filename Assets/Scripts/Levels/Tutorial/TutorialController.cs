using BreadBowl;
using BreadBowl.Dough;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TutorialController : MonoBehaviour
{
    [SerializeField] private TMP_Text dialogueTextBox;
    [SerializeField] private GameObject dialogueBox;
    [SerializeField] private Transform kneadViewPoint;
    [SerializeField] private KneadStage kneadStage;
    [SerializeField] private ShapeStage shapeStage;
    [SerializeField] private BreadBaker breadBaker;
    [SerializeField] private GameObject chef;
    [SerializeField] private Transform chefBakingPosition;
    [SerializeField] private Transform chefShapingPosition;
    [SerializeField] private Transform chefBowlingPosition;
    [SerializeField] private Button bakeButton;
    [SerializeField] private Button bowlButton;
    [SerializeField] private int currentStageInd = 0;
    [SerializeField] private string currentStage = "Kneading";
    [SerializeField] private GameObject keyboardLetters;
    [SerializeField] private List<string> dialogue = new()
    {
        "Hello Chef! I am your Head Chef. Today is your first day at Upper Crust Academy! We have very high standards here, and we want to start you rolling down the right path. Today's lesson starts with some simple breadmaking. In front of you lies your dough. Bask in its beauty.",
        "The keys are what you'll be using for the kneading. Hold space bar, and gently roll you hands over the keys.",
        "To spin your dough, use the left and right shift keys.",
        "To fold your dough, reach forward and press 3 number keys together.",
        "Now that you've gotten a feel for kneading, I'll let you in on a little trick on telling how kneaded your dough is. Select \"BakerVision\" at the top left, and you'll see your dough turn beautiful colours. Underknead your dough, and it'll stay red and won't rise. Overknead your dough, and it'll turn purple and rise unpredictably.",
        "Find your own sweet spot! When you feel ready, hit Finish Kneading.",
        "Next, you can choose to shape your bread into a traditional ball shape, or go for the long and lean baguette!",
        "Using our SuperOven9000, bake your bread and watch it rise! Take it out too early and you'll end up with a sticky flat loaf. Take it out too late, and you'll end up with a smooth crusty dusty loaf. Better keep an eye on it!",
        "Your bread turned out terribly! No one will want to eat this disgusting lump of gluten. Use WASD to inspect your sad loaf. The only thing it would be good for is throwing it out!",
        "Use the arrows on the left or A/D to move your bread ball left and right. Use the diagonal arrows or Q/E to change the launch angle. Use the arrows on the right or your arrow keys to rotate your bread ball. Press Launch or SPACE to send your bread flying!",
    };
    [SerializeField]
    private Dictionary<string, List<int>> dialogueSections = new Dictionary<string, List<int>>()
    {
        ["Kneading"] = new List<int> { 0, 1, 2, 3, 4, 5 },
        ["Shaping"] = new List<int> { 6 },
        ["Baking"] = new List<int> { 7 },
        ["BakingResult"] = new List<int> { 8 },
        ["Bowling"] = new List<int> { 9 },
    };

    private bool isKeyboardOverlayVisible = true;    
    private void Awake()
    {
        bowlButton.onClick.AddListener(() => HandleBowling());

    }

    private void OnEnable()
    {
        kneadStage.Finished += HandleKneadFinished;
        shapeStage.Finished += HandleShapeFinished;
        breadBaker.Finished += HandleBakerFinished;

    }

    private void OnDisable()
    {
        kneadStage.Finished -= HandleKneadFinished;
        shapeStage.Finished -= HandleShapeFinished;
        breadBaker.Finished -= HandleBakerFinished;


    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dialogueTextBox.text = dialogue[currentStageInd];
    }

    // Update is called once per frame
    void Update()
    {
        // overrides interactable in LaneUI script
        bakeButton.interactable = false;
    }

    private void HandleKneadFinished(KneadResult result)
    {
        currentStage = "Shaping";
        currentStageInd = 0;
        ChangeDialogueBox();
        chef.transform.SetPositionAndRotation(chefShapingPosition.transform.position, chefShapingPosition.transform.rotation);
    }

    private void HandleShapeFinished(BreadShape shape)
    {
        currentStage = "Baking";
        currentStageInd = 0;
        ChangeDialogueBox();
        chef.transform.SetPositionAndRotation(chefBakingPosition.transform.position, chefBakingPosition.transform.rotation);
    }

    private void HandleBakerFinished()
    {
        currentStage = "BakingResult";
        currentStageInd = 0;
        ChangeDialogueBox();
    }

    private void HandleBowling()
    {
        currentStage = "Bowling";
        currentStageInd = 0;
        ChangeDialogueBox();
        chef.transform.SetPositionAndRotation(chefBowlingPosition.transform.position, chefBowlingPosition.transform.rotation);

        keyboardLetters.SetActive(false);
    }

    private void ChangeDialogueBox()
    {
        List<int> dialogueOptions = dialogueSections[currentStage];
        if (currentStageInd >= dialogueOptions.Count)
        {
            dialogueBox.gameObject.SetActive(false);
        } else if (currentStageInd >= 0)
        {
            dialogueBox.gameObject.SetActive(true);
            dialogueTextBox.text = dialogue[dialogueSections[currentStage][currentStageInd]];
        }

    }

    public void ContinueButtonClicked()
    {
        currentStageInd++;
        ChangeDialogueBox();
    }

    public void BackButtonClicked()
    {
        currentStageInd--;
        if (currentStageInd < 0)
        {
            currentStageInd = 0;
        }
        ChangeDialogueBox();
    }

    public void KeyboardOverlayVisibilityToggle()
    {
        isKeyboardOverlayVisible = !isKeyboardOverlayVisible;
        keyboardLetters.gameObject.SetActive(isKeyboardOverlayVisible);
    }
}
