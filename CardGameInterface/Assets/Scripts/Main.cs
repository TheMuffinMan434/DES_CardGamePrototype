using System.Collections.Generic;
using System.IO;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Main : MonoBehaviour
{
    public float curveRadius = 10.0f;
    public float playerDist = 5.0f;

    //===================================
    //Enums
    //===================================
    public enum Deck
    {
        dMAIN,
        dPLAYER_HAND,
        dPLAYER_DISC,
        dONE_HAND,
        dONE_DISC,
        dTWO_HAND,
        dTWO_DISC,
        dTHREE_HAND,
        dTHREE_DISC,
        dFOUR_HAND,
        dFOUR_DISC,
        dKITTY
    }

    public enum Players
    {
        NONE = -1,
        PLAYER,
        NPC1,
        NPC2,
        NPC3,
        NPC4
    }

    //===============================================
    //QuickMod arrays
    //===============================================
    private float[] cardAngle = { 90.0f, 0.0f, 270.0f, 180.0f, 0.0f };
    private float[] posAngle = { 270.0f, 180.0f, 90.0f, 0.0f, 0.0f };

    //==============================================
    //Structs
    //==============================================
    public struct PlayingCard
    {
        public GameObject card;
        public Deck deck;
        public string name;
        public int ID;
    }

    private struct PlayerData
    {
        public List<PlayingCard> hand;
        public List<PlayingCard> discard;
        public int tricksTaken;
        public int cardsPlayed;
        public int shotTheMoon;
        public int score;
        public TextMeshProUGUI scoreDisplay;
        public Players player;
        public TextMeshProUGUI nameTag;
        public string name;
    }

    private ActionList Action_List;
    private float speedMult;
    private int deckSize;
    private int numPlayers;
    private int numRounds;
    private bool paused;
    private bool automatePlayer;
    private bool testAutomation;
    private GameObject clickTo;

    private PlayingCard[] cardDeck = new PlayingCard[52];
    private GameObject[] cards = new GameObject[52];
    private GameObject existingCard = null;
    private Dictionary<string, int> cardNames;


    //Players
    private PlayerData[] players = new PlayerData[5];

    //Game data
    private bool firstTrick;
    private Players winner;
    private List<PlayingCard> trick;
    private List<PlayingCard> kitty;
    private int suit;                   //Suit is given by card ID / 13
    private bool brokenHearts;
    private int previousPoppedCard;
    private int playerOrder;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Action_List = new ActionList();
        speedMult = 1.0f;
        deckSize = 52;
        numPlayers = 4;
        numRounds = 0;
        paused = false;
        automatePlayer = false;
        testAutomation = false;


        if (SceneManager.GetActiveScene().name == "MovingCards")
        {
            GameObject[] prefabs = Resources.LoadAll<GameObject>("Prefabs");
            int index = 0;
            foreach (GameObject pref in prefabs)
            {
                cards[index] = Instantiate(pref, new Vector3(Random.Range(-11.0f, 11.0f), Random.Range(-5.0f, 5.0f), ZValFromIndex(index)), Quaternion.identity);
                AssignRandomAction(cards[index]);
                ++index;
            }
        }
        else
        {
            LoadCards();
            clickTo = GameObject.Find("ClickTo");
            GrowAndShrink(clickTo);
            Action_List.AddAction(new CallbackActionUntilParam<System.Action>(0.0f, ClickToCallback, NewHand));
            for (int i = 0; i < cardDeck.Length; ++i)
            {
                cardDeck[i].card.transform.position = new Vector3(0.0f + i / 500.0f, 0.0f + i / 250.0f, cardDeck[i].card.transform.position.z);
            }
            players[(int)Players.PLAYER] = new PlayerData();
            players[(int)Players.PLAYER].hand = new List<PlayingCard>();
            players[(int)Players.PLAYER].discard = new List<PlayingCard>();
            players[(int)Players.PLAYER].player = Players.PLAYER;
            players[(int)Players.PLAYER].scoreDisplay = GameObject.Find("Player").GetComponent<TextMeshProUGUI>();
            players[(int)Players.PLAYER].scoreDisplay.text = "Player: 0";
            players[(int)Players.PLAYER].scoreDisplay.alpha = 0.0f;
            players[(int)Players.PLAYER].nameTag = GameObject.Find("PlayerTag").GetComponent<TextMeshProUGUI>();
            players[(int)Players.PLAYER].nameTag.alpha = 0.0f;
            players[(int)Players.PLAYER].name = "Player";

            players[(int)Players.NPC1] = new PlayerData();
            players[(int)Players.NPC1].hand = new List<PlayingCard>();
            players[(int)Players.NPC1].discard = new List<PlayingCard>();
            players[(int)Players.NPC1].player = Players.NPC1;
            players[(int)Players.NPC1].scoreDisplay = GameObject.Find("NPC1").GetComponent<TextMeshProUGUI>();
            players[(int)Players.NPC1].scoreDisplay.text = "Jeff: 0";
            players[(int)Players.NPC1].scoreDisplay.alpha = 0.0f;
            players[(int)Players.NPC1].nameTag = GameObject.Find("1Tag").GetComponent<TextMeshProUGUI>();
            players[(int)Players.NPC1].nameTag.alpha = 0.0f;
            players[(int)Players.NPC1].name = "Jeff";

            players[(int)Players.NPC2] = new PlayerData();
            players[(int)Players.NPC2].hand = new List<PlayingCard>();
            players[(int)Players.NPC2].discard = new List<PlayingCard>();
            players[(int)Players.NPC2].player = Players.NPC2;
            players[(int)Players.NPC2].scoreDisplay = GameObject.Find("NPC2").GetComponent<TextMeshProUGUI>();
            players[(int)Players.NPC2].scoreDisplay.text = "Beth: 0";
            players[(int)Players.NPC2].scoreDisplay.alpha = 0.0f;
            players[(int)Players.NPC2].nameTag = GameObject.Find("2Tag").GetComponent<TextMeshProUGUI>();
            players[(int)Players.NPC2].nameTag.alpha = 0.0f;
            players[(int)Players.NPC2].name = "Beth";

            players[(int)Players.NPC3] = new PlayerData();
            players[(int)Players.NPC3].hand = new List<PlayingCard>();
            players[(int)Players.NPC3].discard = new List<PlayingCard>();
            players[(int)Players.NPC3].player = Players.NPC3;
            players[(int)Players.NPC3].scoreDisplay = GameObject.Find("NPC3").GetComponent<TextMeshProUGUI>();
            players[(int)Players.NPC3].scoreDisplay.text = "Myra: 0";
            players[(int)Players.NPC3].scoreDisplay.alpha = 0.0f;
            players[(int)Players.NPC3].nameTag = GameObject.Find("3Tag").GetComponent<TextMeshProUGUI>();
            players[(int)Players.NPC3].nameTag.alpha = 0.0f;
            players[(int)Players.NPC3].name = "Myra";

            players[(int)Players.NPC4] = new PlayerData();
            players[(int)Players.NPC4].hand = new List<PlayingCard>();
            players[(int)Players.NPC4].discard = new List<PlayingCard>();
            players[(int)Players.NPC4].player = Players.NPC4;
            players[(int)Players.NPC4].scoreDisplay = GameObject.Find("NPC4").GetComponent<TextMeshProUGUI>();
            players[(int)Players.NPC4].scoreDisplay.text = "Luke: 0";
            players[(int)Players.NPC4].scoreDisplay.alpha = 0.0f;
            players[(int)Players.NPC4].nameTag = GameObject.Find("4Tag").GetComponent<TextMeshProUGUI>();
            players[(int)Players.NPC4].nameTag.alpha = 0.0f;
            players[(int)Players.NPC4].name = "Luke";

            firstTrick = true;
            winner = Players.NONE;
            trick = new List<PlayingCard>();
            kitty = new List<PlayingCard>();
            suit = 4; //Impossible
            brokenHearts = false;
            previousPoppedCard = -1;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(paused) { return; }

        if(Input.GetKeyUp(KeyCode.D))
        {
            Action_List.ToggleDebug();
        }

        Action_List.UpdateList(Time.deltaTime * speedMult);
    }

    private void OnApplicationQuit()
    {
        EndGame();
    }

    public Players FindStarter(int cardID)
    {
        foreach(PlayingCard card in cardDeck)
        {
            if(card.ID == cardID)
            {
                switch(card.deck)
                {
                    case Deck.dPLAYER_HAND:
                        return Players.PLAYER;
                    case Deck.dONE_HAND:
                        return Players.NPC1;
                    case Deck.dTWO_HAND:
                        return Players.NPC2;
                    case Deck.dTHREE_HAND:
                        return Players.NPC3;
                    case Deck.dFOUR_HAND:
                        return Players.NPC4;
                    case Deck.dKITTY:
                        return FindStarter(cardID + 1);
                    default:
                        break;
                }
            }
        }
        return Players.NONE;
    }


    public void Score()
    {
        ++numRounds;
        float delay = 0.0f;
        for(int i = 0; i < numPlayers; ++i)
        {
            Action_List.AddAction(new FadeComponentsAction(delay, 0.2f, 1.0f, players[i].scoreDisplay.gameObject));
            int cardI = 0;
            int roundScore = 0;
            foreach(PlayingCard card in players[i].discard)
            {
                if(card.name.StartsWith("Red") || card.name == "PurpleQueen")
                {
                    roundScore += card.name == "PurpleQueen" ? 13 : 1;
                    //Move the target card forward
                    float angleMod = (players[i].discard.Count * 2) - (cardI * 4.0f) - 2.0f;
                    float angle = cardAngle[i] + angleMod;
                    Action_List.AddAction(new MoveAction(delay, 0.2f,
                                                         new Vector3((Mathf.Cos(angle * Mathf.Deg2Rad) * curveRadius) + ((playerDist + curveRadius - 1) * Mathf.Cos(posAngle[i] * Mathf.Deg2Rad)),
                                                                     (Mathf.Sin(angle * Mathf.Deg2Rad) * curveRadius) + ((playerDist + curveRadius - 1) * Mathf.Sin(posAngle[i] * Mathf.Deg2Rad)),
                                                                     card.card.transform.position.z),
                                                         card.card));
                    //Spawn the scoring text
                    GameObject scoreText = TextScript.SpawnText(card.name == "PurpleQueen"?"+13":"+1", Color.red, card.card.transform.position + new Vector3(0.0f, 0.0f, 2.0f), Quaternion.identity);
                    //Move and fade the score text
                    Action_List.AddAction(new MoveAction(delay, 2.0f, card.card.transform.position + new Vector3(-Mathf.Cos(posAngle[i] * Mathf.Deg2Rad) * 10.0f, -Mathf.Sin(posAngle[i] * Mathf.Deg2Rad) * 10.0f, 0.0f), scoreText));
                    Action_List.AddAction(new FadeComponentsAction(delay + 1.0f, 1.0f, 0.0f, scoreText, Action.Ease.Ease_Out));
                    Action_List.AddAction(new CallbackActionParam<GameObject, string>(delay, TextScript.SetText, players[i].scoreDisplay.gameObject, players[i].name + ": " + (players[i].score + roundScore)));
                    Action_List.AddAction(new CallbackActionParam<GameObject>(delay + 2.0f, Destroy, scoreText, false));
                    delay += 1.0f;
                }
                ++cardI;
            }
            //Shoot for the moon (adjust all payer scores)
            if (roundScore == 26)
            {
                ++players[i].shotTheMoon;
                for (int j = 0; j < numPlayers; ++j)
                {
                    if (j != i)
                    {
                        players[j].score += 26;
                    }
                    Action_List.AddAction(new CallbackActionParam<GameObject, string>(delay, TextScript.SetText, players[j].scoreDisplay.gameObject, players[j].name + ": " + (players[j].score)));
                }
            }
            else
            {
                players[i].score += roundScore;
            }
            Action_List.AddAction(new FadeComponentsAction(delay, 0.2f, 0.4f, players[i].scoreDisplay.gameObject));
        }

        Action_List.AddAction(new FadeComponentsAction(delay, 0.0001f, 0.0f, clickTo));
        Action_List.AddAction(new CallbackActionParam<GameObject, string>(delay, TextScript.SetText, clickTo, "Click To Continue"));
        Action_List.AddAction(new CallbackActionParam<bool>(delay + 0.2f, clickTo.SetActive, true));
        Action_List.AddAction(new CallbackActionParam<GameObject>(delay + 0.2f, GrowAndShrink, clickTo));
        Action_List.AddAction(new FadeComponentsAction(delay + 0.2f, 0.1f, 1.0f, clickTo));
        //Start next round
        Action_List.AddAction(new CallbackActionUntilParam<System.Action>(delay + 0.3f, ClickToCallback, NewHandWithRecall));
    }


    public void PlayGame()
    {
        Players startingPlayer = winner;
        if(firstTrick)
        {
            startingPlayer = FindStarter(0);
        }

        ActionListAction playTrick = new ActionListAction(0.0f, true);
        for(int i = 0; i < numPlayers; ++i)
        {
            int pIndex = ((int)startingPlayer + i) % numPlayers;
            playTrick.AddAction(new FadeComponentsAction(0.0f, 0.25f, 1.0f, players[pIndex].nameTag.gameObject));
            if ((Players)pIndex == Players.PLAYER && !(automatePlayer || testAutomation))
            {
                playerOrder = i;
                ActionListAction playerAction = new ActionListAction(0.0f, true);
                playTrick.AddAction(playerAction);
                playerAction.AddAction(new CallbackActionParam<ActionListAction>(0.0f, StartPlayerTurn, playerAction));
            }
            else
            {
                ActionListAction NPCAction = new ActionListAction(0.0f, true);
                playTrick.AddAction(NPCAction);
                NPCAction.AddAction(new CallbackActionParam<ActionListAction, List<PlayingCard>, int, bool>(0.0f, NPCPlayCard, NPCAction, players[pIndex].hand, (int)players[pIndex].player, i == 0 ? true : false));
            }
            playTrick.AddAction(new FadeComponentsAction(0.0f, 0.25f, 0.4f, players[pIndex].nameTag.gameObject));
        }
        Action_List.AddAction(playTrick);
        Action_List.Callback(0.0f, DiscardTrick);
    }

    public void DiscardTrick()
    {
        //Determine the winner of the trick
        firstTrick = false;
        int biggest = -1;
        int index = -1;
        for (int i = 0; i < trick.Count; ++i)
        {
            if (trick[i].deck != Deck.dKITTY && trick[i].ID / 13 == suit && trick[i].ID > biggest)
            {
                biggest = trick[i].ID;
                index = i;
            }
        }
        //Move the cards to the winners discard
        ActionListAction discard = new ActionListAction(0.75f, true);
        winner = (Players)((int)trick[index].deck / 2);
        ++players[(int)winner].tricksTaken;
        for (int i = 0; i < trick.Count; ++i)
        {
            players[(int)winner].discard.Add(trick[i]);
            discard.AddAction(new MoveAction(0.0f, 0.25f, new Vector3(Mathf.Cos(posAngle[(int)winner] * Mathf.Deg2Rad) * (playerDist + 1), Mathf.Sin(posAngle[(int)winner] * Mathf.Deg2Rad) * (playerDist + 1), ZValFromIndex(0)), trick[i].card, Action.Ease.Ease_Out));
            discard.AddAction(new RotateAction(0.0f, 0.25f, Quaternion.Euler(0.0f, 180.0f, cardAngle[(int)winner] - (cardAngle[(int)winner] % 90.0f == 0.0f ? 90.0f : 0.0f)), trick[i].card, Action.Ease.Ease_Out));
            trick.RemoveAt(i);
            --i;
        }
        Action_List.AddAction(discard);
        if (players[0].hand.Count > 0 || players[1].hand.Count > 0 || players[2].hand.Count > 0 || players[3].hand.Count > 0 || players[4].hand.Count > 0)
        {
            if(testAutomation)
            {
                Action_List.Callback(0.25f, GetComponent<Automation>().ActivateMenuTest, true);
            }
            Action_List.Callback(0.75f, PlayGame);
        }
        else
        {
            ActionListAction displayCards = new ActionListAction(0.75f, true);
            for(int i = 0; i < numPlayers; ++i)
            {
                displayCards.AddAction(OrganizeHand(players[i].discard, i, 0.0f, false, 0.075f, 1.0f, 0.0f));
            }
            Action_List.AddAction(displayCards);
            Action_List.Callback(0.75f, Score);
        }
    }

    public void StartPlayerTurn(ActionListAction playerTurn)
    {
        if(playerOrder == 0 && firstTrick) //Only move the blue two up
        {
            float angleMod = (players[0].hand.Count * 2) - ((players[0].hand.Count - 1) * 4.0f) - 2.0f;
            float angle = 90.0f + angleMod;
            playerTurn.AddAction(new MoveAction(0.0f, 0.2f,
                                                new Vector3((Mathf.Cos(angle * Mathf.Deg2Rad) * curveRadius) + ((playerDist + curveRadius - 1) * Mathf.Cos(posAngle[0] * Mathf.Deg2Rad)),
                                                            (Mathf.Sin(angle * Mathf.Deg2Rad) * curveRadius) + ((playerDist + curveRadius - 1) * Mathf.Sin(posAngle[0] * Mathf.Deg2Rad)),
                                                            players[0].hand[players[0].hand.Count - 1].card.transform.position.z),
                                                players[0].hand[players[0].hand.Count - 1].card, Action.Ease.Ease_Out));
        }
        else if(playerOrder == 0) //Player going first
        {
            int validCards = 0;
            if(!brokenHearts)
            {
                for (int i = 0; i < players[0].hand.Count; ++i)
                {
                    if (!players[0].hand[i].name.StartsWith("Red"))
                    {
                        ++validCards;
                        float angleMod = (players[0].hand.Count * 2) - ((i) * 4.0f) - 2.0f;
                        float angle = 90.0f + angleMod;
                        playerTurn.AddAction(new MoveAction(0.0f, 0.2f,
                                                            new Vector3((Mathf.Cos(angle * Mathf.Deg2Rad) * curveRadius) + ((playerDist + curveRadius - 1) * Mathf.Cos(posAngle[0] * Mathf.Deg2Rad)),
                                                                        (Mathf.Sin(angle * Mathf.Deg2Rad) * curveRadius) + ((playerDist + curveRadius - 1) * Mathf.Sin(posAngle[0] * Mathf.Deg2Rad)),
                                                                        players[0].hand[i].card.transform.position.z),
                                                            players[0].hand[i].card, Action.Ease.Ease_Out));
                    }
                }
            }
            if(validCards == 0)
            {
                for (int i = 0; i < players[0].hand.Count; ++i)
                {
                    float angleMod = (players[0].hand.Count * 2) - ((i) * 4.0f) - 2.0f;
                    float angle = 90.0f + angleMod;
                    playerTurn.AddAction(new MoveAction(0.0f, 0.2f,
                                                        new Vector3((Mathf.Cos(angle * Mathf.Deg2Rad) * curveRadius) + ((playerDist + curveRadius - 1) * Mathf.Cos(posAngle[0] * Mathf.Deg2Rad)),
                                                                    (Mathf.Sin(angle * Mathf.Deg2Rad) * curveRadius) + ((playerDist + curveRadius - 1) * Mathf.Sin(posAngle[0] * Mathf.Deg2Rad)),
                                                                    players[0].hand[i].card.transform.position.z),
                                                        players[0].hand[i].card, Action.Ease.Ease_Out));
                }
            }
        }
        else
        {
            int validCards = 0;
            for(int i = 0; i < players[0].hand.Count; ++i)
            {
                if (players[0].hand[i].ID / 13 == suit)
                {
                    ++validCards;
                    float angleMod = (players[0].hand.Count * 2) - ((i) * 4.0f) - 2.0f;
                    float angle = 90.0f + angleMod;
                    playerTurn.AddAction(new MoveAction(0.0f, 0.2f,
                                                        new Vector3((Mathf.Cos(angle * Mathf.Deg2Rad) * curveRadius) + ((playerDist + curveRadius - 1) * Mathf.Cos(posAngle[0] * Mathf.Deg2Rad)),
                                                                    (Mathf.Sin(angle * Mathf.Deg2Rad) * curveRadius) + ((playerDist + curveRadius - 1) * Mathf.Sin(posAngle[0] * Mathf.Deg2Rad)),
                                                                    players[0].hand[i].card.transform.position.z),
                                                        players[0].hand[i].card, Action.Ease.Ease_Out));
                }
            }
            if(validCards == 0)
            {
                for (int i = 0; i < players[0].hand.Count; ++i)
                {
                    if (players[0].hand[i].ID / 13 != suit)
                    {
                        float angleMod = (players[0].hand.Count * 2) - ((i) * 4.0f) - 2.0f;
                        float angle = 90.0f + angleMod;
                        playerTurn.AddAction(new MoveAction(0.0f, 0.2f, 
                                                            new Vector3((Mathf.Cos(angle * Mathf.Deg2Rad) * curveRadius) + ((playerDist + curveRadius - 1) * Mathf.Cos(posAngle[0] * Mathf.Deg2Rad)),
                                                                        (Mathf.Sin(angle * Mathf.Deg2Rad) * curveRadius) + ((playerDist + curveRadius - 1) * Mathf.Sin(posAngle[0] * Mathf.Deg2Rad)), 
                                                                        players[0].hand[i].card.transform.position.z), 
                                                            players[0].hand[i].card, Action.Ease.Ease_Out));
                    }
                }
            }
        }
        playerTurn.AddAction(new WaitAction(0.0f, 0.2f));
        playerTurn.AddAction(new CallbackActionUntilParam<ActionListAction>(0.0f, PlayerPlaying, playerTurn));
    }

    public bool PlayerPlaying(ActionListAction playerTurn)
    {
        //Pop the cards as the player hovers over them
        if(automatePlayer || testAutomation)
        {
            NPCPlayCard(playerTurn, players[0].hand, 0, playerOrder == 0);
            return false;
        }
        Ray ray;
        RaycastHit hit;
        ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if(Physics.Raycast(ray, out hit))
        {
            bool hitCardInHand = false;
            for(int i = 0; i < players[0].hand.Count; ++i)
            {
                if (hit.collider.name.StartsWith(players[0].hand[i].name) && IsValidPlay(i))
                {
                    hitCardInHand = true;
                    if (i != previousPoppedCard)
                    {
                        //If previous card was valid, move previous card back
                        if(previousPoppedCard != -1)
                        {
                            float angleMod = (players[0].hand.Count * 2) - ((previousPoppedCard) * 4.0f) - 2.0f;
                            float angle = 90.0f + angleMod;
                            playerTurn.AddAction(new MoveAction(0.0f, 0.2f, new Vector3((Mathf.Cos(angle * Mathf.Deg2Rad) * curveRadius) + ((playerDist + curveRadius - 1) * Mathf.Cos(posAngle[0] * Mathf.Deg2Rad)),
                                                                                        (Mathf.Sin(angle * Mathf.Deg2Rad) * curveRadius) + ((playerDist + curveRadius - 1) * Mathf.Sin(posAngle[0] * Mathf.Deg2Rad)), 
                                                                                        players[0].hand[previousPoppedCard].card.transform.position.z), 
                                                                players[0].hand[previousPoppedCard].card, Action.Ease.Ease_Out));
                        }
                        float popAngleMod = (players[0].hand.Count * 2) - ((i) * 4.0f) - 2.0f;
                        float popAngle = 90.0f + popAngleMod;
                        playerTurn.AddAction(new MoveAction(0.0f, 0.2f, new Vector3((Mathf.Cos(popAngle * Mathf.Deg2Rad) * curveRadius) + ((playerDist + curveRadius - 1.75f) * Mathf.Cos(posAngle[0] * Mathf.Deg2Rad)),
                                                                                    (Mathf.Sin(popAngle * Mathf.Deg2Rad) * curveRadius) + ((playerDist + curveRadius - 1.75f) * Mathf.Sin(posAngle[0] * Mathf.Deg2Rad)), 
                                                                                    players[0].hand[i].card.transform.position.z), 
                                                            players[0].hand[i].card, Action.Ease.Ease_Out));
                        previousPoppedCard = i;
                    }
                    break;
                }
            }
            if(!hitCardInHand)
            {
                //If previous card was valid, move previous card back
                if (previousPoppedCard != -1)
                {
                    float angleMod = (players[0].hand.Count * 2) - ((previousPoppedCard) * 4.0f) - 2.0f;
                    float angle = 90.0f + angleMod;
                    playerTurn.AddAction(new MoveAction(0.0f, 0.2f, 
                                                        new Vector3((Mathf.Cos(angle * Mathf.Deg2Rad) * curveRadius) + ((playerDist + curveRadius - 1) * Mathf.Cos(posAngle[0] * Mathf.Deg2Rad)),
                                                                    (Mathf.Sin(angle * Mathf.Deg2Rad) * curveRadius) + ((playerDist + curveRadius - 1) * Mathf.Sin(posAngle[0] * Mathf.Deg2Rad)), 
                                                                    players[0].hand[previousPoppedCard].card.transform.position.z), 
                                                       players[0].hand[previousPoppedCard].card, Action.Ease.Ease_Out));
                }
                previousPoppedCard = -1;
            }
        }
        else 
        {
            //If previous card was valid, move previous card back
            if (previousPoppedCard != -1)
            {
                float angleMod = (players[0].hand.Count * 2) - ((previousPoppedCard) * 4.0f) - 2.0f;
                float angle = 90.0f + angleMod;
                playerTurn.AddAction(new MoveAction(0.0f, 0.2f, new Vector3((Mathf.Cos(angle * Mathf.Deg2Rad) * curveRadius) + ((playerDist + curveRadius - 1) * Mathf.Cos(posAngle[0] * Mathf.Deg2Rad)),
                                                                            (Mathf.Sin(angle * Mathf.Deg2Rad) * curveRadius) + ((playerDist + curveRadius - 1) * Mathf.Sin(posAngle[0] * Mathf.Deg2Rad)), 
                                                                            players[0].hand[previousPoppedCard].card.transform.position.z), 
                                                    players[0].hand[previousPoppedCard].card, Action.Ease.Ease_Out));
            }
            previousPoppedCard = -1;
        }


        //Check for mouse input (previous popped card is now the current poped card
        if(Input.GetKeyUp(KeyCode.Mouse0) && previousPoppedCard != -1)
        {
            if(playerOrder == 0)
            {
                suit = players[0].hand[previousPoppedCard].ID / 13;
            }
            trick.Add(players[0].hand[previousPoppedCard]);
            if (!brokenHearts && players[0].hand[previousPoppedCard].name.StartsWith("Red"))
            {
                foreach (PlayingCard card in kitty)
                {
                    trick.Add(card);
                }
                kitty.Clear();
                brokenHearts = true;
            }
            ++players[0].cardsPlayed;
            playerTurn.AddAction(new ScaleAction(0.0f, 0.1f, new Vector3(1.0f, 1.0f, 1.0f), players[0].hand[previousPoppedCard].card, Action.Ease.Ease_Out));
            playerTurn.AddAction(new MoveAction(0.0f, 0.3f, new Vector3(0.0f + Random.Range(-0.5f, 0.5f), 0.0f + Random.Range(-0.5f, 0.5f), ZValFromIndex(trick.Count - 1)), players[0].hand[previousPoppedCard].card, Action.Ease.Ease_Out));
            playerTurn.AddAction(new RotateAction(0.0f, 0.3f, Quaternion.Euler(0.0f, 0.0f, Random.Range(0.0f, 270.0f)), players[0].hand[previousPoppedCard].card, Action.Ease.Ease_Out));
            players[0].hand.RemoveAt(previousPoppedCard);
            playerTurn.AddAction(OrganizeHand(players[0].hand, (int)Players.PLAYER, 0.3f, true, 0.0f, 0.2f, 0.0f));
            playerTurn.AddAction(new WaitAction(0.3f, 0.3f));
            previousPoppedCard = -1;
            return false;
        }
        return true;
    }

    private bool IsValidPlay(int index)
    {
        if(playerOrder == 0)
        {
            if(firstTrick)
            {
                if (index == players[0].hand.Count - 1)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            if(!brokenHearts && players[0].hand[index].name.StartsWith("Red"))
            {
                bool onlyRed = true;
                for(int i = 0; i < players[0].hand.Count; ++i)
                {
                    if (!players[0].hand[i].name.StartsWith("Red"))
                    {
                        onlyRed = false;
                        break;
                    }
                }
                if(!onlyRed)
                {
                    return false;
                }
            }
            return true;
        }

        if (players[0].hand[index].ID / 13 == suit)
        {
            return true;
        }
        else
        {
            //check to see if there are any cards of the matching suit
            for (int i = 0; i < players[0].hand.Count; ++i)
            {
                if (players[0].hand[i].ID / 13 == suit)
                {
                    return false; //There is a matching suit and this ain't it
                }
            }
            return true; //No matching suit so it's fine to play this one
        }
    }


    private void NPCPlayCard(ActionListAction playCard, List<PlayingCard> hand, int loc, bool starting)
    {
        //ActionListAction playCard = new ActionListAction(0.0f, true);
        int playIndex = 0;
        //Easy, Play the blue two if first
        if (firstTrick && starting)
        {
            suit = 0;
            playIndex = hand.Count - 1;
        }
        else if (starting)
        {
            if(!brokenHearts && hand[0].name.StartsWith("Red"))
            {
                //Find first non red card
                for(int i = 0; i < hand.Count; ++i)
                {
                    if (!hand[i].name.StartsWith("Red"))
                    {
                        suit = hand[i].ID / 13;
                        playIndex = i;
                        break;
                    }
                }
            }
            else
                suit = hand[0].ID / 13;
        }
        else
        {
            bool found = false;
            //Check for a card of the same suit (just play it idgaf)
            for (int j = 0; j < hand.Count; ++j)
            {
                if (hand[j].ID / 13 == suit)
                {
                    found = true;
                    playIndex = j;
                    break;
                }
            }
            //Didn't find one so look for Gertrude
            if (!found)
            {
                for (int j = 0; j < hand.Count; ++j)
                {
                    if (hand[j].name == "PurpleQueen")
                    {
                        found = true;
                        playIndex = j;
                        break;
                    }
                }
            }
            //Ok now look for a heart
            if(!found)
            {
                for (int j = 0; j < hand.Count; ++j)
                {
                    if (hand[j].name.StartsWith("Red"))
                    {
                        if(!brokenHearts)
                        {
                            foreach(PlayingCard card in kitty)
                            {
                                trick.Add(card);
                            }
                            kitty.Clear();
                            brokenHearts = true;
                        }
                        found = true;
                        playIndex = j;
                        break;
                    }
                }
            }
            if(!found)
            {
                int biggestIndex = 0;
                int biggestInSuit = 0;
                for(int i = 0; i < hand.Count; ++i)
                {
                    if (hand[i].ID % 13 > biggestInSuit)
                    {
                        biggestInSuit = hand[i].ID % 13;
                        biggestIndex = i;
                    }
                }
                playIndex = biggestIndex;
            }
        }
        //Play the card (if nothing interesting was found plays the first card)
        ++players[loc].cardsPlayed;
        trick.Add(hand[playIndex]);
        playCard.AddAction(new MoveAction(0.0f, 0.3f, new Vector3(0.0f + Random.Range(-0.5f, 0.5f), 0.0f + Random.Range(-0.5f, 0.5f), ZValFromIndex(trick.Count - 1)), hand[playIndex].card, Action.Ease.Ease_Out));
        playCard.AddAction(new RotateAction(0.0f, 0.3f, Quaternion.Euler(0.0f, 0.0f, Random.Range(0.0f, 270.0f)), hand[playIndex].card, Action.Ease.Ease_Out));
        hand.RemoveAt(playIndex);
        //Add organize action
        playCard.AddAction(OrganizeHand(hand, loc, 0.2f, false, 0.075f, 0.1f, (loc == (int)Players.PLAYER) ? 0.0f : 180.0f));
        playCard.AddAction(new WaitAction(0.3f, 0.3f)); //Add a small wait between plays
        //return playCard;
    }

    public void ShuffleVerOne()
    {
        for (int i = 0; i < cardDeck.Length; ++i)
        {
            int newIndex = Random.Range(0, 52);
            PlayingCard card = cardDeck[i];
            cardDeck[i] = cardDeck[newIndex];
            cardDeck[newIndex] = card;
        }

        ActionListAction divide = new ActionListAction(0.0f, true);
        ActionListAction moveIn = new ActionListAction(0.0f, true);
        for (int i = 0; i < cardDeck.Length; ++i)
        {
            int halfDeck = cardDeck.Length / 2;
            int subI = i / 2;
            int multiplier = (i % 2 == 0) ? -1 : 1;
            divide.AddAction(new MoveAction(0.0f, 0.1f, new Vector3(3.0f * multiplier + (subI / 250.0f), subI / 125.0f, ZValFromIndex(subI)), cardDeck[i].card, Action.Ease.Ease_Out));

            Vector3 targetPos = new Vector3((cardDeck.Length - 1 - i) / 500.0f, (cardDeck.Length - 1 - i) / 250.0f, ZValFromIndex(cardDeck.Length - 1 - i));
            moveIn.AddAction(new MoveAction(0.1f + 0.05f * (cardDeck.Length - 1 - i), 0.5f, new Vector3((cardDeck.Length - 1 - i) / 500.0f, (cardDeck.Length - 1 - i) / 250.0f, ZValFromIndex(cardDeck.Length - 1 - i)), cardDeck[i].card));
            moveIn.AddAction(new RotateAction(0.1f + 0.05f * (cardDeck.Length - 1 - i), 0.25f, Quaternion.Euler(0.0f, 180.0f + 55.0f, 0.0f), cardDeck[i].card));
            moveIn.AddAction(new RotateAction(0.35f + 0.05f * (cardDeck.Length - 1 - i), 0.25f, Quaternion.Euler(0.0f, 180.0f, 0.0f), cardDeck[i].card));
        }
        Action_List.AddAction(divide);
        Action_List.AddAction(moveIn);
    }

    private void Deal()
    {
        ActionListAction deal = new ActionListAction(0.0f, true);

        int rounds = deckSize / numPlayers;
        for(int i = 0; i < rounds; ++i)
        {
            for(int j = 0; j < numPlayers; ++j)
            {
                int index = (numPlayers * i) + j;
                deal.AddAction(new MoveAction(0.15f * index, 0.175f, 
                                              new Vector3((Mathf.Cos(posAngle[j] * Mathf.Deg2Rad) * playerDist) + Random.Range(-0.5f, 0.5f),
                                                          (Mathf.Sin(posAngle[j] * Mathf.Deg2Rad) * playerDist) + Random.Range(-0.5f, 0.5f),
                                                          ZValFromIndex(index)),
                                              cardDeck[index].card, Action.Ease.Ease_Out));
                deal.AddAction(new RotateAction(0.15f * index, 0.175f, Quaternion.Euler(0.0f, 180.0f, Random.Range(0, 360)), cardDeck[index].card, Action.Ease.Ease_Out));
                cardDeck[index].deck = (Deck)((j * 2) + 1);
                switch(cardDeck[index].deck)
                {
                    case Deck.dPLAYER_HAND:
                        players[0].hand.Add(cardDeck[index]);
                        break;
                    case Deck.dONE_HAND:
                        players[1].hand.Add(cardDeck[index]);
                        break;
                    case Deck.dTWO_HAND:
                        players[2].hand.Add(cardDeck[index]);
                        break;
                    case Deck.dTHREE_HAND:
                        players[3].hand.Add(cardDeck[index]);
                        break;
                    case Deck.dFOUR_HAND:
                        players[4].hand.Add(cardDeck[index]);
                        break;
                }
            }
        }
        //Add all other cards to the kitty 
        for(int i = 0; i < 52 - (rounds * numPlayers); ++i)
        {
            int index = (rounds * numPlayers) + i;
            deal.AddAction(new MoveAction((0.15f * (rounds * numPlayers)) + 0.175f, 0.175f, new Vector3(-14.0f, 3.0f, ZValFromIndex(0)), cardDeck[index].card, Action.Ease.Ease_Out));
            cardDeck[index].deck = Deck.dKITTY;
            kitty.Add(cardDeck[index]);
        }
        Action_List.AddAction(deal);
    }

    public void SortHands()
    {
        ActionListAction sort = new ActionListAction(0.0f, true);
        //Player
        ActionListAction playerSort = new ActionListAction(0.0f, false);
        playerSort.AddAction(OrganizeHand(players[0].hand, (int)Players.PLAYER, 0.0f, false, 0.1f, 0.15f, 0.0f));
        playerSort.AddAction(new MoveAction(0.0f, 0.0001f, new Vector3(Mathf.Cos(posAngle[0] * Mathf.Deg2Rad) * (playerDist + 2), Mathf.Sin(posAngle[0] * Mathf.Deg2Rad) * (playerDist + 2), 0.0f), players[0].nameTag.gameObject));
        playerSort.AddAction(new FadeComponentsAction(0.0f, 0.1f * (players[0].hand.Count + 1), 1.0f, players[0].nameTag.gameObject));
        playerSort.AddAction(new FadeComponentsAction(0.0f, 0.1f * (players[0].hand.Count + 1), 1.0f, players[0].scoreDisplay.gameObject));
        playerSort.AddAction(new WaitAction(0.0f, 0.1f * (players[0].hand.Count + 1)));
        for(int i = players[0].hand.Count - 1; i >= 0; --i)
        {
            for(int j = players[0].hand.Count - 1; j > players[0].hand.Count - 1 - i; --j)
            {
                if (players[0].hand[j].ID > players[0].hand[j - 1].ID)
                {
                    PlayingCard temp = players[0].hand[j];
                    players[0].hand[j] = players[0].hand[j - 1];
                    players[0].hand[j - 1] = temp;
                }
            }
            float angleMod = (players[0].hand.Count * 2) - ((players[0].hand.Count - 1 - i) * 4.0f) - 2.0f;
            float angle = 90.0f + angleMod;
            playerSort.AddAction(new MoveAction(0.05f * (players[0].hand.Count - 1 - i), 0.1f, 
                                                new Vector3((Mathf.Cos(angle * Mathf.Deg2Rad) * curveRadius) + (Mathf.Cos(posAngle[0] * Mathf.Deg2Rad) * (playerDist + curveRadius)) + Random.Range(-0.15f, 0.15f), 
                                                            (Mathf.Sin(angle * Mathf.Deg2Rad) * curveRadius) + (Mathf.Sin(posAngle[0] * Mathf.Deg2Rad) * (playerDist + curveRadius)) + Random.Range(-0.15f, 0.15f), 
                                                            ZValFromIndex(players[0].hand.Count - 1 - i)),
                                                players[0].hand[players[0].hand.Count - 1 - i].card, Action.Ease.Ease_Out));
            playerSort.AddAction(new RotateAction(0.05f * (players[0].hand.Count - 1 - i), 0.1f, Quaternion.Euler(0.0f, 0.0f, angleMod), players[0].hand[players[0].hand.Count - 1 - i].card, Action.Ease.Ease_Out));
        }
        sort.AddAction(playerSort);

        //Sort all the NPC hands
        for(int p = 1; p < numPlayers; ++p)
        {
            for (int i = players[p].hand.Count - 1; i >= 0; --i)
            {
                for (int j = players[p].hand.Count - 1; j > players[p].hand.Count - 1 - i; --j)
                {
                    if (players[p].hand[j].ID > players[p].hand[j - 1].ID)
                    {
                        PlayingCard temp = players[p].hand[j];
                        players[p].hand[j] = players[p].hand[j - 1];
                        players[p].hand[j - 1] = temp;
                    }
                }
            }
            sort.AddAction(OrganizeHand(players[p].hand, (int)players[p].player, 0.0f, false, 0.1f, 0.15f));
            sort.AddAction(new MoveAction(0.0f, 0.0001f, new Vector3(Mathf.Cos(posAngle[p] * Mathf.Deg2Rad) * (playerDist + 2), Mathf.Sin(posAngle[p] * Mathf.Deg2Rad) * (playerDist + 2), 0.0f), players[p].nameTag.gameObject));
            sort.AddAction(new FadeComponentsAction(0.0f, 0.1f * (players[p].hand.Count + 1), 1.0f, players[p].nameTag.gameObject));
            sort.AddAction(new FadeComponentsAction(0.0f, 0.1f * (players[p].hand.Count + 1), 1.0f, players[p].scoreDisplay.gameObject));
        }
        Action_List.AddAction(sort);
    }

    public ActionListAction OrganizeHand(List<PlayingCard> hand, int loc, float ALAdelay, bool ALAblocking, float delayMult, float duration, float facing = 180.0f)
    {
        ActionListAction organize = new ActionListAction(ALAdelay, ALAblocking);
        for (int i = 0; i < hand.Count; ++i)
        {
            float angleMod = (hand.Count * 2) - (i * 4.0f) - 2.0f;
            float angle = cardAngle[loc] + angleMod;
            organize.AddAction(new MoveAction(delayMult * i, duration, 
                new Vector3((Mathf.Cos(angle * Mathf.Deg2Rad) * curveRadius) + ((playerDist + curveRadius) * Mathf.Cos(posAngle[loc] * Mathf.Deg2Rad)) + Random.Range(-0.15f, 0.15f), 
                            (Mathf.Sin(angle * Mathf.Deg2Rad) * curveRadius) + ((playerDist + curveRadius) * Mathf.Sin(posAngle[loc] * Mathf.Deg2Rad)) + Random.Range(-0.15f, 0.15f), 
                            ZValFromIndex(i) - 1.0f),
                hand[i].card, Action.Ease.Ease_Out));
            organize.AddAction(new RotateAction(delayMult * i, duration, Quaternion.Euler(0.0f, facing, (cardAngle[loc] - (cardAngle[loc] % 90.0f == 0.0f? 90.0f: 0.0f)) - (facing == 0.0f? - angleMod: angleMod)), hand[i].card, Action.Ease.Ease_Out));
            organize.AddAction(new ScaleAction(delayMult * i, duration, new Vector3(1.0f, 1.0f, 1.0f), hand[i].card, Action.Ease.Ease_Out));
        }
        return organize;
    }

    public void NewGame()
    {
        bool gameInProgress = !clickTo.activeSelf || clickTo.GetComponent<TextMeshProUGUI>().text != "Click To Start";
        if(gameInProgress)
        {
            EndGame();
            numRounds = 0;
            //Reset all ui (Click To Continue, player name tags, player score cards, and score floating text)
            ActionListAction resetUI = new ActionListAction(0.0f);
            //Don't allow input while game is reseting
            clickTo.SetActive(false);
            resetUI.AddAction(new FadeComponentsAction(0.0f, 0.5f, 0.0f, clickTo));
            resetUI.AddAction(new CallbackActionParam<GameObject, string>(0.5f, TextScript.SetText, clickTo, "Click To Start"));
            //Destroy any score text
            GameObject[] texts = GameObject.FindGameObjectsWithTag("FadingText");
            foreach(GameObject text in texts)
            {
                Destroy(text);
            }
            //clear all Player UI
            for(int i = 0; i < players.Length; ++i)
            {
                players[i].score = 0;
                players[i].tricksTaken = 0;
                players[i].cardsPlayed = 0;
                players[i].shotTheMoon = 0;
                resetUI.AddAction(new FadeComponentsAction(0.0f, 0.5f, 0.0f, players[i].nameTag.gameObject));
                resetUI.AddAction(new FadeComponentsAction(0.0f, 0.5f, 0.0f, players[i].scoreDisplay.gameObject));
                resetUI.AddAction(new CallbackActionParam<GameObject, string>(0.5f, TextScript.SetText, players[i].scoreDisplay.gameObject, players[i].name + ": 0"));
            }
            Action_List.AddAction(resetUI);
            RetreiveCards();
            Action_List.AddAction(new FadeComponentsAction(0.0f, 0.5f, 1.0f, clickTo));
            Action_List.AddAction(new CallbackActionParam<bool>(0.0f, clickTo.SetActive, true));
        }
        Action_List.AddAction(new CallbackActionParam<GameObject>(0.0f, GrowAndShrink, clickTo));
        Action_List.AddAction(new CallbackActionUntilParam<System.Action>(0.0f, ClickToCallback, NewHand));
    }

    public void NewHandWithRecall()
    {
        RetreiveCards();
        NewHand();
    }

    public void NewHand()
    {
        firstTrick = true;
        brokenHearts = false;
        Action_List.AddAction(new WaitAction(0.0f, 0.2f));
        ShuffleVerOne();
        Action_List.AddAction(new WaitAction(0.0f, 0.2f));
        Deal();
        SortHands();
        for(int i = 0; i < numPlayers; ++i)
        {
            Action_List.AddAction(new FadeComponentsAction(0.0f, 0.25f, 0.4f, players[i].nameTag.gameObject));
            Action_List.AddAction(new FadeComponentsAction(0.0f, 0.25f, 0.4f, players[i].scoreDisplay.gameObject));
            //players[i].tricksTaken = 0;
        }    
        Action_List.Callback(0.75f, PlayGame);
    }

    public void RetreiveCards()
    {
        foreach (PlayerData player in players)
        {
            player.hand.Clear();
            player.discard.Clear();
        }
        trick.Clear();
        kitty.Clear();
        ActionListAction retreival = new ActionListAction(0.0f, true);
        for (int i = 0; i < cardDeck.Length; ++i)
        {
            cardDeck[i].deck = Deck.dMAIN;
            retreival.AddAction(new MoveAction(0.0f, 2.0f, new Vector3(0.0f + i / 500.0f, 0.0f + i / 250.0f, ZValFromIndex(i)), cardDeck[i].card, Action.Ease.Ease_In));
            retreival.AddAction(new RotateAction(0.0f, 2.0f, Quaternion.Euler(0.0f, 180.0f, 0.0f), cardDeck[i].card, Action.Ease.Ease_In));
            retreival.AddAction(new ScaleAction(0.0f, 2.0f, new Vector3(1.0f, 1.0f, 1.0f), cardDeck[i].card, Action.Ease.Ease_In));
        }
        Action_List.AddAction(retreival);
    }

    public void EndGame()
    {
        StreamWriter writer = new StreamWriter("GameData.csv", true);
        writer.Write("NUM PLAYERS, DECK SIZE, ROUNDS PLAYED\n");
        writer.Write(numPlayers + "," + deckSize + "," + numRounds + "\n");
        writer.Write("PLAYER, SCORE, TRICKS TAKEN, CARDS PLAYED, STM \n");
        for(int i = 0; i < numPlayers; ++i)
        {
            writer.Write(players[i].name + "," + players[i].score + "," + players[i].tricksTaken + "," + players[i].cardsPlayed + "," + players[i].shotTheMoon + "\n");
        }
        writer.Close();
    }

    public bool ClickToCallback(System.Action callback)
    {
        //If text gets deativated stop waiting for input
        if(!clickTo.activeSelf) { return false; }
        if(Input.GetKey(KeyCode.Mouse0) || automatePlayer || testAutomation)
        {
            clickTo.SetActive(false);
            callback();
            return false;
        }
        return true;
    }

    public void GrowAndShrink(GameObject target)
    {
        if(target.IsDestroyed() || !target.activeSelf) { return; }
        Action_List.ScaleTo(0.0f, 1.0f, new Vector3(1.25f, 1.25f, 1.0f), target, Action.Ease.Linear);
        Action_List.ScaleTo(1.0f, 1.0f, new Vector3(1.0f, 1.0f, 1.0f), target, Action.Ease.Linear);
        Action_List.CallbackEntity(2.0f, GrowAndShrink, target);
    }

    public void ToggleAutomatedPlayer()
    {
        automatePlayer = !automatePlayer;
    }

    public void ToggleTestAutomation()
    {
        testAutomation = !testAutomation;
    }

    public void SetPaused(bool pausedToggle)
    {
        paused = pausedToggle;
    }

    public void SetSpeedMult(float newMult)
    {
        speedMult = newMult;
    }

    public float GetSpeedMult()
    {
        return speedMult;
    }

    public void SetDeckSize(int newSize)
    {
        Action_List.NukeTheList();
        NewGame();
        deckSize = newSize;
    }

    public int GetDeckSize()
    {
        return deckSize;
    }

    public void SetNumPlayers(int newPlayers)
    {
        Action_List.NukeTheList();
        NewGame();
        numPlayers = newPlayers;
        switch(newPlayers)
        {
            case 3:
                posAngle[0] = 270.0f; posAngle[1] = 135.0f; posAngle[2] = 45.0f;
                cardAngle[0] = 90.0f; cardAngle[1] = 315.0f; cardAngle[2] = 225.0f;
                playerDist = 5;
                break;
            case 4:
                posAngle[0] = 270.0f; posAngle[1] = 180.0f; posAngle[2] = 90.0f; posAngle[3] = 0.0f;
                cardAngle[0] = 90.0f; cardAngle[1] = 0.0f; cardAngle[2] = 270.0f; cardAngle[3] = 180.0f;
                playerDist = 5;
                break;
            case 5:
                posAngle[0] = 270.0f; posAngle[1] = 180.0f; posAngle[2] = 120.0f; posAngle[3] = 60.0f; posAngle[4] = 0.0f;
                cardAngle[0] = 90.0f; cardAngle[1] = 0.0f; cardAngle[2] = 300.0f; cardAngle[3] = 240.0f; cardAngle[4] = 180.0f;
                playerDist = 6;
                break;
            default:
                Debug.Log("Invalid Player Number");
                break;
        }
    }

    public int GetNumPlayers()
    {
        return numPlayers;
    }

    private float ZValFromIndex(int index)
    {
        return (((float)index + 1.0f) / 100.0f) * -1.0f;
    }

    private void LoadCards()
    {
        cardNames = new Dictionary<string, int>();

        //Blue cards
        cards[0]  = Instantiate(Resources.Load<GameObject>("Prefabs/BlueTwo"),     new Vector3(-7.0f, 3.0f, -0.01f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("BlueTwo", 0);
        cardDeck[0].card = cards[0];
        cardDeck[0].deck = Deck.dMAIN;
        cardDeck[0].name = "BlueTwo";
        cardDeck[0].ID = 0;
        cards[1]  = Instantiate(Resources.Load<GameObject>("Prefabs/BlueThree"),   new Vector3(-7.0f, 3.0f, -0.02f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("BlueThree", 1);
        cardDeck[1].card = cards[1];
        cardDeck[1].deck = Deck.dMAIN;
        cardDeck[1].name = "BlueThree";
        cardDeck[1].ID = 1;
        cards[2]  = Instantiate(Resources.Load<GameObject>("Prefabs/BlueFour"),    new Vector3(-7.0f, 3.0f, -0.03f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("BlueFour", 2);
        cardDeck[2].card = cards[2];
        cardDeck[2].deck = Deck.dMAIN;
        cardDeck[2].name = "BlueFour";
        cardDeck[2].ID = 2;
        cards[3]  = Instantiate(Resources.Load<GameObject>("Prefabs/BlueFive"),    new Vector3(-7.0f, 3.0f, -0.04f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("BlueFive", 3);
        cardDeck[3].card = cards[3];
        cardDeck[3].deck = Deck.dMAIN;
        cardDeck[3].name = "BlueFive";
        cardDeck[3].ID = 3;
        cards[4]  = Instantiate(Resources.Load<GameObject>("Prefabs/BlueSix"),     new Vector3(-7.0f, 3.0f, -0.05f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("BlueSix", 4);
        cardDeck[4].card = cards[4];
        cardDeck[4].deck = Deck.dMAIN;
        cardDeck[4].name = "BlueSix";
        cardDeck[4].ID = 4;
        cards[5]  = Instantiate(Resources.Load<GameObject>("Prefabs/BlueSeven"),   new Vector3(-7.0f, 3.0f, -0.06f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("BlueSeven", 5);
        cardDeck[5].card = cards[5];
        cardDeck[5].deck = Deck.dMAIN;
        cardDeck[5].name = "BlueSeven";
        cardDeck[5].ID = 5;
        cards[6]  = Instantiate(Resources.Load<GameObject>("Prefabs/BlueEight"),   new Vector3(-7.0f, 3.0f, -0.07f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("BlueEight", 6);
        cardDeck[6].card = cards[6];
        cardDeck[6].deck = Deck.dMAIN;
        cardDeck[6].name = "BlueEight";
        cardDeck[6].ID = 6;
        cards[7]  = Instantiate(Resources.Load<GameObject>("Prefabs/BlueNine"),    new Vector3(-7.0f, 3.0f, -0.08f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("BlueNine", 7);
        cardDeck[7].card = cards[7];
        cardDeck[7].deck = Deck.dMAIN;
        cardDeck[7].name = "BlueNine";
        cardDeck[7].ID = 7;
        cards[8]  = Instantiate(Resources.Load<GameObject>("Prefabs/BlueTen"),     new Vector3(-7.0f, 3.0f, -0.09f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("BlueTen", 8);
        cardDeck[8].card = cards[8];
        cardDeck[8].deck = Deck.dMAIN;
        cardDeck[8].name = "BlueTen";
        cardDeck[8].ID = 8;
        cards[9] = Instantiate(Resources.Load<GameObject>("Prefabs/BlueJack"),     new Vector3(-7.0f, 3.0f, -0.10f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("BlueJack", 9);
        cardDeck[9].card = cards[9];
        cardDeck[9].deck = Deck.dMAIN;
        cardDeck[9].name = "BlueJack";
        cardDeck[9].ID = 9;
        cards[10] = Instantiate(Resources.Load<GameObject>("Prefabs/BlueQueen"),   new Vector3(-7.0f, 3.0f, -0.11f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("BlueQueen", 10);
        cardDeck[10].card = cards[10];
        cardDeck[10].deck = Deck.dMAIN;
        cardDeck[10].name = "BlueQueen";
        cardDeck[10].ID = 10;
        cards[11] = Instantiate(Resources.Load<GameObject>("Prefabs/BlueKing"),    new Vector3(-7.0f, 3.0f, -0.12f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("BlueKing", 11);
        cardDeck[11].card = cards[11];
        cardDeck[11].deck = Deck.dMAIN;
        cardDeck[11].name = "BlueKing";
        cardDeck[11].ID = 11;
        cards[12] = Instantiate(Resources.Load<GameObject>("Prefabs/BlueAce"),     new Vector3(-7.0f, 3.0f, -0.13f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("BlueAce", 12);
        cardDeck[12].card = cards[12];
        cardDeck[12].deck = Deck.dMAIN;
        cardDeck[12].name = "BlueAce";
        cardDeck[12].ID = 12;

        //Purple cards
        cards[13] = Instantiate(Resources.Load<GameObject>("Prefabs/PurpleTwo"),   new Vector3(-7.0f, 3.0f, -0.14f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("PurpleTwo", 13);
        cardDeck[13].card = cards[13];
        cardDeck[13].deck = Deck.dMAIN;
        cardDeck[13].name = "PurpleTwo";
        cardDeck[13].ID = 13;
        cards[14] = Instantiate(Resources.Load<GameObject>("Prefabs/PurpleThree"), new Vector3(-7.0f, 3.0f, -0.15f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("PurpleThree", 14);
        cardDeck[14].card = cards[14];
        cardDeck[14].deck = Deck.dMAIN;
        cardDeck[14].name = "PurpleThree";
        cardDeck[14].ID = 14;
        cards[15] = Instantiate(Resources.Load<GameObject>("Prefabs/PurpleFour"),  new Vector3(-7.0f, 3.0f, -0.16f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("PurpleFour", 15);
        cardDeck[15].card = cards[15];
        cardDeck[15].deck = Deck.dMAIN;
        cardDeck[15].name = "PurpleFour";
        cardDeck[15].ID = 15;
        cards[16] = Instantiate(Resources.Load<GameObject>("Prefabs/PurpleFive"),  new Vector3(-7.0f, 3.0f, -0.17f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("PurpleFive", 16);
        cardDeck[16].card = cards[16];
        cardDeck[16].deck = Deck.dMAIN;
        cardDeck[16].name = "PurpleFive";
        cardDeck[16].ID = 16;
        cards[17] = Instantiate(Resources.Load<GameObject>("Prefabs/PurpleSix"),   new Vector3(-7.0f, 3.0f, -0.18f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("PurpleSix", 17);
        cardDeck[17].card = cards[17];
        cardDeck[17].deck = Deck.dMAIN;
        cardDeck[17].name = "PurpleSix";
        cardDeck[17].ID = 17;
        cards[18] = Instantiate(Resources.Load<GameObject>("Prefabs/PurpleSeven"), new Vector3(-7.0f, 3.0f, -0.19f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("PurpleSeven", 18);
        cardDeck[18].card = cards[18];
        cardDeck[18].deck = Deck.dMAIN;
        cardDeck[18].name = "PurpleSeven";
        cardDeck[18].ID = 18;
        cards[19] = Instantiate(Resources.Load<GameObject>("Prefabs/PurpleEight"), new Vector3(-7.0f, 3.0f, -0.20f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("PurpleEight", 19);
        cardDeck[19].card = cards[19];
        cardDeck[19].deck = Deck.dMAIN;
        cardDeck[19].name = "PurpleEight";
        cardDeck[19].ID = 19;
        cards[20] = Instantiate(Resources.Load<GameObject>("Prefabs/PurpleNine"),  new Vector3(-7.0f, 3.0f, -0.21f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("PurpleNine", 20);
        cardDeck[20].card = cards[20];
        cardDeck[20].deck = Deck.dMAIN;
        cardDeck[20].name = "PurpleNine";
        cardDeck[20].ID = 20;
        cards[21] = Instantiate(Resources.Load<GameObject>("Prefabs/PurpleTen"),   new Vector3(-7.0f, 3.0f, -0.22f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("PurpleTen", 21);
        cardDeck[21].card = cards[21];
        cardDeck[21].deck = Deck.dMAIN;
        cardDeck[21].name = "PurpleTen";
        cardDeck[21].ID = 21;
        cards[22] = Instantiate(Resources.Load<GameObject>("Prefabs/PurpleJack"),  new Vector3(-7.0f, 3.0f, -0.23f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("PurpleJack", 22);
        cardDeck[22].card = cards[22];
        cardDeck[22].deck = Deck.dMAIN;
        cardDeck[22].name = "PurpleJack";
        cardDeck[22].ID = 22;
        cards[23] = Instantiate(Resources.Load<GameObject>("Prefabs/PurpleQueen"), new Vector3(-7.0f, 3.0f, -0.24f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("PurpleQueen", 23);
        cardDeck[23].card = cards[23];
        cardDeck[23].deck = Deck.dMAIN;
        cardDeck[23].name = "PurpleQueen";
        cardDeck[23].ID = 23;
        cards[24] = Instantiate(Resources.Load<GameObject>("Prefabs/PurpleKing"),  new Vector3(-7.0f, 3.0f, -0.25f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("PurpleKing", 24);
        cardDeck[24].card = cards[24];
        cardDeck[24].deck = Deck.dMAIN;
        cardDeck[24].name = "PurpleKing";
        cardDeck[24].ID = 24;
        cards[25] = Instantiate(Resources.Load<GameObject>("Prefabs/PurpleAce"), new Vector3(-7.0f, 3.0f, -0.26f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("PurpleAce", 25);
        cardDeck[25].card = cards[25];
        cardDeck[25].deck = Deck.dMAIN;
        cardDeck[25].name = "PurpleAce";
        cardDeck[25].ID = 25;

        //Red cards
        cards[26] = Instantiate(Resources.Load<GameObject>("Prefabs/RedTwo"),      new Vector3(-7.0f, 3.0f, -0.27f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("RedTwo", 26);
        cardDeck[26].card = cards[26];
        cardDeck[26].deck = Deck.dMAIN;
        cardDeck[26].name = "RedTwo";
        cardDeck[26].ID = 26;
        cards[27] = Instantiate(Resources.Load<GameObject>("Prefabs/RedThree"),    new Vector3(-7.0f, 3.0f, -0.28f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("RedThree", 27);
        cardDeck[27].card = cards[27];
        cardDeck[27].deck = Deck.dMAIN;
        cardDeck[27].name = "RedThree";
        cardDeck[27].ID = 27;
        cards[28] = Instantiate(Resources.Load<GameObject>("Prefabs/RedFour"),     new Vector3(-7.0f, 3.0f, -0.29f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("RedFour", 28);
        cardDeck[28].card = cards[28];
        cardDeck[28].deck = Deck.dMAIN;
        cardDeck[28].name = "RedFour";
        cardDeck[28].ID = 28;
        cards[29] = Instantiate(Resources.Load<GameObject>("Prefabs/RedFive"),     new Vector3(-7.0f, 3.0f, -0.30f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("RedFive", 29);
        cardDeck[29].card = cards[29];
        cardDeck[29].deck = Deck.dMAIN;
        cardDeck[29].name = "RedFive";
        cardDeck[29].ID = 29;
        cards[30] = Instantiate(Resources.Load<GameObject>("Prefabs/RedSix"),      new Vector3(-7.0f, 3.0f, -0.31f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("RedSix", 30);
        cardDeck[30].card = cards[30];
        cardDeck[30].deck = Deck.dMAIN;
        cardDeck[30].name = "RedSix";
        cardDeck[30].ID = 30;
        cards[31] = Instantiate(Resources.Load<GameObject>("Prefabs/RedSeven"),    new Vector3(-7.0f, 3.0f, -0.32f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("RedSeven", 31);
        cardDeck[31].card = cards[31];
        cardDeck[31].deck = Deck.dMAIN;
        cardDeck[31].name = "RedSeven";
        cardDeck[31].ID = 31;
        cards[32] = Instantiate(Resources.Load<GameObject>("Prefabs/RedEight"),    new Vector3(- 7.0f, 3.0f, -0.33f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("RedEight", 32);
        cardDeck[32].card = cards[32];
        cardDeck[32].deck = Deck.dMAIN;
        cardDeck[32].name = "RedEight";
        cardDeck[32].ID = 32;
        cards[33] = Instantiate(Resources.Load<GameObject>("Prefabs/RedNine"),     new Vector3(-7.0f, 3.0f, -0.34f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("RedNine", 33);
        cardDeck[33].card = cards[33];
        cardDeck[33].deck = Deck.dMAIN;
        cardDeck[33].name = "RedNine";
        cardDeck[33].ID = 33;
        cards[34] = Instantiate(Resources.Load<GameObject>("Prefabs/RedTen"),      new Vector3(-7.0f, 3.0f, -0.35f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("RedTen", 34);
        cardDeck[34].card = cards[34];
        cardDeck[34].deck = Deck.dMAIN;
        cardDeck[34].name = "RedTen";
        cardDeck[34].ID = 34;
        cards[35] = Instantiate(Resources.Load<GameObject>("Prefabs/RedJack"),     new Vector3(-7.0f, 3.0f, -0.36f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("RedJack", 35);
        cardDeck[35].card = cards[35];
        cardDeck[35].deck = Deck.dMAIN;
        cardDeck[35].name = "RedJack";
        cardDeck[35].ID = 35;
        cards[36] = Instantiate(Resources.Load<GameObject>("Prefabs/RedQueen"),    new Vector3(-7.0f, 3.0f, -0.37f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("RedQueen", 36);
        cardDeck[36].card = cards[36];
        cardDeck[36].deck = Deck.dMAIN;
        cardDeck[36].name = "RedQueen";
        cardDeck[36].ID = 36;
        cards[37] = Instantiate(Resources.Load<GameObject>("Prefabs/RedKing"),     new Vector3(-7.0f, 3.0f, -0.38f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("RedKing", 37);
        cardDeck[37].card = cards[37];
        cardDeck[37].deck = Deck.dMAIN;
        cardDeck[37].name = "RedKing";
        cardDeck[37].ID = 37;
        cards[38] = Instantiate(Resources.Load<GameObject>("Prefabs/RedAce"),      new Vector3(-7.0f, 3.0f, -0.39f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("RedAce", 38);
        cardDeck[38].card = cards[38];
        cardDeck[38].deck = Deck.dMAIN;
        cardDeck[38].name = "RedAce";
        cardDeck[38].ID = 38;

        //Yellow cards
        cards[39] = Instantiate(Resources.Load<GameObject>("Prefabs/YellowTwo"),   new Vector3(-7.0f, 3.0f, -0.40f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("YellowTwo", 39);
        cardDeck[39].card = cards[39];
        cardDeck[39].deck = Deck.dMAIN;
        cardDeck[39].name = "YellowTwo";
        cardDeck[39].ID = 39;
        cards[40] = Instantiate(Resources.Load<GameObject>("Prefabs/YellowThree"), new Vector3(-7.0f, 3.0f, -0.41f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("YellowThree", 40);
        cardDeck[40].card = cards[40];
        cardDeck[40].deck = Deck.dMAIN;
        cardDeck[40].name = "YellowThree";
        cardDeck[40].ID = 40;
        cards[41] = Instantiate(Resources.Load<GameObject>("Prefabs/YellowFour"),  new Vector3(-7.0f, 3.0f, -0.42f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("YellowFour", 41);
        cardDeck[41].card = cards[41];
        cardDeck[41].deck = Deck.dMAIN;
        cardDeck[41].name = "YellowFour";
        cardDeck[41].ID = 41;
        cards[42] = Instantiate(Resources.Load<GameObject>("Prefabs/YellowFive"),  new Vector3(-7.0f, 3.0f, -0.43f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("YellowFive", 42);
        cardDeck[42].card = cards[42];
        cardDeck[42].deck = Deck.dMAIN;
        cardDeck[42].name = "YellowFive";
        cardDeck[42].ID = 42;
        cards[43] = Instantiate(Resources.Load<GameObject>("Prefabs/YellowSix"),   new Vector3(-7.0f, 3.0f, -0.44f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("YellowSix", 43);
        cardDeck[43].card = cards[43];
        cardDeck[43].deck = Deck.dMAIN;
        cardDeck[43].name = "YellowSix";
        cardDeck[43].ID = 43;
        cards[44] = Instantiate(Resources.Load<GameObject>("Prefabs/YellowSeven"), new Vector3(-7.0f, 3.0f, -0.45f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("YellowSeven", 44);
        cardDeck[44].card = cards[44];
        cardDeck[44].deck = Deck.dMAIN;
        cardDeck[44].name = "YellowSeven";
        cardDeck[44].ID = 44;
        cards[45] = Instantiate(Resources.Load<GameObject>("Prefabs/YellowEight"), new Vector3(-7.0f, 3.0f, -0.46f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("YellowEight", 45);
        cardDeck[45].card = cards[45];
        cardDeck[45].deck = Deck.dMAIN;
        cardDeck[45].name = "YellowEight";
        cardDeck[45].ID = 45;
        cards[46] = Instantiate(Resources.Load<GameObject>("Prefabs/YellowNine"),  new Vector3(-7.0f, 3.0f, -0.47f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("YellowNine", 46);
        cardDeck[46].card = cards[46];
        cardDeck[46].deck = Deck.dMAIN;
        cardDeck[46].name = "YellowNine";
        cardDeck[46].ID = 46;
        cards[47] = Instantiate(Resources.Load<GameObject>("Prefabs/YellowTen"),   new Vector3(-7.0f, 3.0f, -0.48f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("YellowTen", 47);
        cardDeck[47].card = cards[47];
        cardDeck[47].deck = Deck.dMAIN;
        cardDeck[47].name = "YellowTen";
        cardDeck[47].ID = 47;
        cards[48] = Instantiate(Resources.Load<GameObject>("Prefabs/YellowJack"),  new Vector3(-7.0f, 3.0f, -0.49f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("YellowJack", 48);
        cardDeck[48].card = cards[48];
        cardDeck[48].deck = Deck.dMAIN;
        cardDeck[48].name = "YellowJack";
        cardDeck[48].ID = 48;
        cards[49] = Instantiate(Resources.Load<GameObject>("Prefabs/YellowQueen"), new Vector3(-7.0f, 3.0f, -0.50f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("YellowQueen", 49);
        cardDeck[49].card = cards[49];
        cardDeck[49].deck = Deck.dMAIN;
        cardDeck[49].name = "YellowQueen";
        cardDeck[49].ID = 49;
        cards[50] = Instantiate(Resources.Load<GameObject>("Prefabs/YellowKing"),  new Vector3(-7.0f, 3.0f, -0.51f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("YellowKing", 50);
        cardDeck[50].card = cards[50];
        cardDeck[50].deck = Deck.dMAIN;
        cardDeck[50].name = "YellowKing";
        cardDeck[50].ID = 50;
        cards[51] = Instantiate(Resources.Load<GameObject>("Prefabs/YellowAce"),   new Vector3(-7.0f, 3.0f, -0.52f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
        cardNames.Add("YellowAce", 51);
        cardDeck[51].card = cards[51];
        cardDeck[51].deck = Deck.dMAIN;
        cardDeck[51].name = "YellowAce";
        cardDeck[51].ID = 51;
    }

    public void AssignRandomAction(GameObject entity)
    {
        float delayTime = Random.Range(0.0f, 5.0f);
        float actionTime = Random.Range(1.0f, 6.0f);
        int action = Random.Range(0, 6);
        switch (action)
        {
            case 0:
                Action_List.MoveTo(delayTime, actionTime, new Vector3(Random.Range(-11.0f, 11.0f), Random.Range(-5.0f, 5.0f), entity.transform.position.z), entity);
                break;
            case 1:
                Action_List.RotateTo(delayTime, actionTime, Quaternion.Euler(entity.transform.rotation.eulerAngles.x, entity.transform.rotation.eulerAngles.y, Random.Range(0.0f, 360.0f)), entity);
                break;
            case 2:
                Action_List.Flip(delayTime, actionTime, entity);
                break;
            case 3:
                Action_List.ScaleTo(delayTime, actionTime, new Vector3(Random.Range(0.5f, 2.0f), Random.Range(0.5f, 2.0f), 1.0f), entity);
                break;
            case 4:
                Action_List.FadeComponentsIn(delayTime, actionTime, entity);
                break;
            case 5:
                Action_List.FadeComponentsOut(delayTime, actionTime, entity);
                break;
        }
        Action_List.CallbackEntity(delayTime + actionTime, AssignRandomAction, entity);
    }

    public void Draw(string card)
    {

        if (cardNames.ContainsKey(card))
        {
            if (existingCard)
            {
                Action_List.Flip(0.0f, 0.5f, existingCard);
                Action_List.MoveTo(0.4f, 2.0f, existingCard.transform.position - new Vector3(7.0f, -3.0f, 0.0f), existingCard);
            }

            GameObject yourCard = cards[cardNames[card]];
            Action_List.MoveTo(0.0f, 2.0f, yourCard.transform.position + new Vector3(7.0f, -3.0f, 0.0f), yourCard);
            Action_List.Flip(1.9f, 0.5f, yourCard);
            Action_List.FadeComponentsOut(2.5f, 0.5f, yourCard);
            Action_List.FadeComponentsIn(3.0f, 0.25f, yourCard);
            existingCard = yourCard;
            //Move the card to center using actions (also rotate it for funsies)
            //oh and make sure you flip it over so its face up (they all should start face down)
            //oh oh also but the previous card back (if there was one)
        }
        else
        {
            Debug.Log(card + " is not the name of a card in the deck");
        }
    }
}
