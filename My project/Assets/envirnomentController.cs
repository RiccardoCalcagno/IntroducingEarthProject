using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public enum EnvironmnetType
{
    None,
    MoonSmall,
    MoonMedium,
    MoonLarge
}

public enum RobotDialoge
{
    None,
    Presentation,
    EyeSuggestion,
    BreathSuggestion,
    TopicRemember1,
    TopicRemember2,
    TopicRemember3
}

public enum WhiteboardText
{
    None,
    Topic1,
    Topic2
}


public class envirnomentController : MonoBehaviour
{
    public EnvironmnetType environmnetType = EnvironmnetType.None;
    private EnvironmnetType pastEnvironmnetType = EnvironmnetType.None;

    public RobotDialoge robotDialoge = RobotDialoge.None;
    private RobotDialoge pastRobotDialoge = RobotDialoge.None;

    public WhiteboardText whiteboardText = WhiteboardText.None;
    private WhiteboardText pastwhiteboardText = WhiteboardText.None;

    public int audienceSize = 0;
    private int pastaudienceSize = 0;

    private GameObject[] characterPrefabs;


    [Header("General Settings")]


    private Dictionary<RobotDialoge, string> robotDialogTexts = new Dictionary<RobotDialoge, string>()
    {
        { RobotDialoge.None,"" },
        { RobotDialoge.Presentation,"Hello Mirjam, happy to metting you ;), I'm Jonny, your personal robot buddy. Are you ready for this extraterrestrial experience?!!" },
        { RobotDialoge.EyeSuggestion, "Mirjam try to make eye contact with the person you are targeting your speech" },
        { RobotDialoge.BreathSuggestion, "Mirjam try to focus on your breath, visualize yourselef in this situation and the breath as an ancor to that" },
        { RobotDialoge.TopicRemember1,"...." },
        { RobotDialoge.TopicRemember2,"...." },
        { RobotDialoge.TopicRemember3,"...." }
    };


    private Dictionary<WhiteboardText, string> whiteboardTexts = new Dictionary<WhiteboardText, string>()
    {
        { WhiteboardText.None,"" },
        { WhiteboardText.Topic1, "What could be the purpose of a spring" },
        { WhiteboardText.Topic2, "Talk about differencs between pet races " }
    };




    public Transform posMoonSmall, posMoonMedium, posMoonLarge;
    public TMPro.TextMeshProUGUI textSmallCircleRobot, textMediumCircleRobot, textLargeCircleRobot;
    public TMPro.TextMeshProUGUI textSmallCircleWhiteboard, textMediumCircleWhiteboard, textLargeCircleWhiteboard;
    public GameObject moonSmallContainer, moonMediumContainer, moonLargeContainer;

    private Transform[] spawnsMoonMedium, spawnsMoonLarge;


    private void StartNewSituation()
    {
        robotDialoge = RobotDialoge.None;
        whiteboardText = WhiteboardText.None;

        switch (environmnetType)
        {
            case EnvironmnetType.MoonSmall:
                gameObject.transform.SetPositionAndRotation(posMoonSmall.position, posMoonSmall.rotation);
                break;
            case EnvironmnetType.MoonMedium:
                gameObject.transform.SetPositionAndRotation(posMoonMedium.position, posMoonMedium.rotation);
                break;
            case EnvironmnetType.MoonLarge:
                gameObject.transform.SetPositionAndRotation(posMoonLarge.position, posMoonLarge.rotation);
                break;
            default:
                break;
        }


        moonSmallContainer.SetActive(false);
        moonMediumContainer.SetActive(false);
        moonLargeContainer.SetActive(false);

        switch (environmnetType)
        {
            case EnvironmnetType.MoonSmall:
                moonSmallContainer.SetActive(true);

                audienceSize = 2;
                pastaudienceSize = 2;
                break;
            case EnvironmnetType.MoonMedium:
                moonMediumContainer.SetActive(true);
                break;
            case EnvironmnetType.MoonLarge:
                moonLargeContainer.SetActive(true);
                break;
            default:
                break;
        }
    }

    private void SetNewRobotDialog()
    {

        GameObject canvasP = null;
        switch (environmnetType)
        {
            case EnvironmnetType.MoonSmall:
                textSmallCircleRobot.text = robotDialogTexts[robotDialoge];
                canvasP = textSmallCircleRobot.transform.parent.gameObject;
                break;
            case EnvironmnetType.MoonMedium:
                textMediumCircleRobot.text = robotDialogTexts[robotDialoge];
                canvasP = textMediumCircleRobot.transform.parent.gameObject;
                break;
            case EnvironmnetType.MoonLarge:
                textLargeCircleRobot.text = robotDialogTexts[robotDialoge];
                canvasP = textLargeCircleRobot.transform.parent.gameObject;
                break;
            default:
                break;
        }

        canvasP?.SetActive(robotDialoge != RobotDialoge.None);
    }

    private void SetNewWhiteboarText()
    {
        switch (environmnetType)
        {
            case EnvironmnetType.MoonSmall:
                textSmallCircleWhiteboard.text = whiteboardTexts[whiteboardText];
                break;
            case EnvironmnetType.MoonMedium:
                textMediumCircleWhiteboard.text = whiteboardTexts[whiteboardText];
                break;
            case EnvironmnetType.MoonLarge:
                textLargeCircleWhiteboard.text = whiteboardTexts[whiteboardText];
                break;
            default:
                break;
        }
    }

    private void SetNewNumberOfPeople()
    {
        switch (environmnetType)
        {
            case EnvironmnetType.MoonSmall:
                audienceSize = 2;
                break;
            case EnvironmnetType.MoonMedium:
                if(audienceSize > spawnsMoonMedium.Length)
                {
                    audienceSize = spawnsMoonMedium.Length;
                }

                foreach(var spawn in spawnsMoonMedium)
                {
                    foreach(var oldPersonPart in spawn.gameObject.GetComponentsInChildren<Transform>(true).Where(t => t.gameObject.name.Substring(0,7)  == "resMale"))
                    {
                        GameObject.Destroy(oldPersonPart.gameObject);
                    }
                }

                if(audienceSize> 0)
                {
                    var indexesOfSeatsToFill = getNRandomNumberExclusively(audienceSize, spawnsMoonMedium.Length);

                    foreach(var index in indexesOfSeatsToFill)
                    {
                        var spawn = spawnsMoonMedium[index];

                        var newCharacter = Instantiate(characterPrefabs[new System.Random().Next(3)], spawn);

                        newCharacter.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                    }
                }


                break;
            case EnvironmnetType.MoonLarge:
                if (audienceSize > spawnsMoonLarge.Length)
                {
                    audienceSize = spawnsMoonLarge.Length;
                }

                foreach (var spawn in spawnsMoonLarge)
                {
                    foreach (var oldPersonPart in spawn.gameObject.GetComponentsInChildren<Transform>(true).Where(t => t.gameObject.name.Substring(0, 7) == "resMale"))
                    {
                        GameObject.Destroy(oldPersonPart.gameObject);
                    }
                }

                if (audienceSize > 0)
                {
                    var indexesOfSeatsToFill = getNRandomNumberExclusively(audienceSize, spawnsMoonLarge.Length);

                    foreach (var index in indexesOfSeatsToFill)
                    {
                        var spawn = spawnsMoonLarge[index];

                        var newCharacter = Instantiate(characterPrefabs[new System.Random().Next(3)], spawn);

                        newCharacter.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                    }
                }


                break;
            default:
                break;
        }
    }

    private void Awake()
    {
        characterPrefabs = new GameObject[3];
        characterPrefabs[0] = Resources.Load("resMaleAsianContainer", typeof(GameObject)) as GameObject;
        characterPrefabs[1] = Resources.Load("resMaleBlackContainer", typeof(GameObject)) as GameObject;
        characterPrefabs[2] = Resources.Load("resMaleCaucContainer", typeof(GameObject)) as GameObject;
    }

    // Start is called before the first frame update
    void Start()
    {
        environmnetType = EnvironmnetType.MoonSmall;

        spawnsMoonMedium = moonMediumContainer.GetComponentsInChildren<Transform>(true).Where(t => t.gameObject.tag == "AudienceSpawn").ToArray();
        spawnsMoonLarge = moonLargeContainer.GetComponentsInChildren<Transform>(true).Where(t => t.gameObject.tag == "AudienceSpawn").ToArray();
    }

    private int[] getNRandomNumberExclusively(int numb, int sizeOfSample)
    {
        var shufledRandomSampleOfIndexes = new int[sizeOfSample];
        for (int i = 0; i < sizeOfSample; i++)
        {
            shufledRandomSampleOfIndexes[i] = i;
        }

        var rnd = new System.Random();

        for (int i = 0; i < sizeOfSample; ++i)
        {
            int randomIndex = rnd.Next(sizeOfSample);
            int temp = shufledRandomSampleOfIndexes[randomIndex];
            shufledRandomSampleOfIndexes[randomIndex] = shufledRandomSampleOfIndexes[i];
            shufledRandomSampleOfIndexes[i] = temp;
        }


        return shufledRandomSampleOfIndexes.Take(numb).ToArray();
    }


    // Update is called once per frame
    void Update()
    {
        if(pastEnvironmnetType != environmnetType)
        {
            StartNewSituation();

            pastEnvironmnetType = environmnetType;
        }
        if (pastRobotDialoge != robotDialoge)
        {
            SetNewRobotDialog();

            pastRobotDialoge = robotDialoge;
        }
        if (pastwhiteboardText != whiteboardText)
        {
            SetNewWhiteboarText();

            pastwhiteboardText = whiteboardText;
        }

        if (pastaudienceSize != audienceSize)
        {
            SetNewNumberOfPeople();

            pastaudienceSize = audienceSize;
        }
    }
}
