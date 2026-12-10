using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    private bool testAutomation;
    private bool scenePaused;
    private bool inSubMenu;
    private string menuName;
    private ActionList Pause_List;
    private Main main;
    private GameObject buttonPref;
    private GameObject background;
    private List<GameObject> buttons;

    //Telemetry values
    private bool quitButton = false;
    private int resumeCount = 0;
    private int[] menusOpened = new int[4]; //Paused, Speed, Size, Players
    private int[] speedSub = new int[4];
    private int[] sizeSub = new int[5];
    private int[] playersSub = new int[5];
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        testAutomation = false;
        scenePaused = false;
        inSubMenu = false;
        Pause_List = new ActionList();
        main = GetComponent<Main>();
        buttonPref = Resources.Load<GameObject>("Prefabs/MenuButton");
        background = GameObject.Find("PauseSceneBackground");
        buttons = new List<GameObject>();
    }

    // Update is called once per frame
    void Update()
    {
        if(!scenePaused && Input.GetKey(KeyCode.Escape))
        {
            SetPaused();
        }

        Pause_List.UpdateList(Time.deltaTime * main.GetSpeedMult());
    }

    private void OnApplicationQuit()
    {
        StreamWriter writer = new StreamWriter("MenuData.csv");
        writer.Write("MENU, BUTTONS\n");
        writer.Write("PAUSED, RESUME, PLAY SPEED, DECK SIZE, PLAYERS, QUIT\n");
        writer.Write(menusOpened[0] + "," + resumeCount + "," + menusOpened[1] + "," + menusOpened[2] + "," + menusOpened[3] + "," + (quitButton? 1 : 0) + "\n");
        writer.Write("PLAY SPEED, 1X, 2X, 4X, RETURN\n");
        writer.Write(menusOpened[1] + "," + speedSub[0] + "," + speedSub[1] + "," + speedSub[2] + "," + speedSub[3] + "\n");
        writer.Write("DECK SIZE, 52, 48, 44, RETURN, APPLY\n");
        writer.Write(menusOpened[2] + "," + sizeSub[0] + "," + sizeSub[1] + "," + sizeSub[2] + "," + sizeSub[3] + "," + sizeSub[4] + "\n");
        writer.Write("PLAYERS, 3, 4, 5, RETURN, APPLY\n");
        writer.Write(menusOpened[3] + "," + playersSub[0] + "," + playersSub[1] + "," + playersSub[2] + "," + playersSub[3] + "," + playersSub[4] + "\n");
        writer.Close();
    }

    public void ToggleTestAutomation()
    {
        testAutomation = !testAutomation;
    }

    public void SetPaused()
    {
        ++menusOpened[0];
        menuName = "Main";
        scenePaused = true;
        inSubMenu = false;
        main.SetPaused(true);
        Pause_List.AddAction(new FadeComponentsAction(0.0f, 1.0f, 0.5f, background));
        LoadMainMenu();
    }

    public void SetUnpaused()
    {
        scenePaused = false;
        inSubMenu = false;
        main.SetPaused(false);
        Pause_List.NukeTheList();
    }

    public bool IsPsued() { return scenePaused; }

    public void ClearCurrentMenu()
    {
        for(int i = 0; i < buttons.Count; ++i)
        {
            int index = buttons.Count - 1 - i;
            Pause_List.MoveTo(0.25f * i, 0.75f, new Vector3(25.0f, buttons[index].transform.position.y, buttons[index].transform.position.z), buttons[index], Action.Ease.Ease_In);
            Pause_List.CallbackEntity((0.25f * i) + 0.75f, Destroy, buttons[index]);
        }
        buttons.Clear();
    }

    public void ResumeGame()
    {
        ++resumeCount;
        float waitMult = buttons.Count - 1;
        Pause_List.AddAction(new FadeComponentsAction(0.0f, 1.5f, 0.0f, background));
        ClearCurrentMenu();
        Pause_List.Callback((0.25f * waitMult) + 0.75f, SetUnpaused);
    }

    public void ReturnToMenu()
    {
        switch(menuName)
        {
            case "Speed":
                ++speedSub[3];
                break;
            case "Deck":
                ++sizeSub[3];
                break;
            case "Players":
                ++playersSub[3];
                break;
            default:
                Debug.Log("Returned to menu from unidentified menu");
                break;
        }
        float waitMult = buttons.Count - 1;
        ClearCurrentMenu();
        Pause_List.Callback((0.25f * waitMult) + 0.75f, LoadMainMenu);
    }

    public void QuitGame()
    {
        quitButton = true;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }

    private GameObject previousButtonHover;
    public bool CheckButtonClick()
    {
        if(testAutomation)
        {
            return GetComponent<Automation>().SelectRandomButton(buttons);
        }
        Ray ray;
        RaycastHit hit;
        ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out hit))
        {
            ButtonScript buttonInfo = hit.collider.gameObject.GetComponent<ButtonScript>();
            if (buttonInfo != null && !buttonInfo.GetDisabled())
            {
                if(hit.collider.gameObject != previousButtonHover)
                {
                    buttonInfo.EnterHover();
                    if(previousButtonHover)
                    {
                        previousButtonHover.GetComponent<ButtonScript>().ExitHover();
                    }
                    previousButtonHover = hit.collider.gameObject;
                }

                if(Input.GetMouseButtonUp(0))
                {
                    previousButtonHover = null;
                    buttonInfo.ActivateCallback();
                    return false;
                }
            }
        }
        else if(previousButtonHover)
        {
            previousButtonHover.GetComponent<ButtonScript>().ExitHover();
            previousButtonHover = null;
        }
        return true;
    }

    public void LoadMainMenu()
    {
        inSubMenu = false;
        menuName = "Main";
        for(int i = 0; i < 5; ++i)
        {
            buttons.Add(Instantiate(buttonPref, new Vector3(0.0f, 20.0f, -3.6f), Quaternion.identity));
        }

        //Resume Button
        buttons[0].GetComponent<ButtonScript>().SetText("Resume");
        buttons[0].GetComponent<ButtonScript>().SetCallback(ResumeGame);
        Pause_List.MoveTo(0.0f, 0.75f, new Vector3(25.0f, 4.0f, buttons[0].transform.position.z), new Vector3(0.0f, 4.0f, buttons[0].transform.position.z), buttons[0], Action.Ease.Ease_Out);

        //Speed Button
        buttons[1].GetComponent<ButtonScript>().SetText("Play Speed");
        buttons[1].GetComponent<ButtonScript>().SetCallback(LoadSpeedMenu);
        Pause_List.MoveTo(0.25f, 0.75f, new Vector3(25.0f, 2.0f, buttons[1].transform.position.z), new Vector3(0.0f, 2.0f, buttons[1].transform.position.z), buttons[1], Action.Ease.Ease_Out);

        //Deck Size Button
        buttons[2].GetComponent<ButtonScript>().SetText("Deck Size");
        buttons[2].GetComponent<ButtonScript>().SetCallback(LoadDeckMenu);
        Pause_List.MoveTo(0.5f, 0.75f, new Vector3(25.0f, 0.0f, buttons[2].transform.position.z), new Vector3(0.0f, 0.0f, buttons[2].transform.position.z), buttons[2], Action.Ease.Ease_Out);

        //Num Players Button
        buttons[3].GetComponent<ButtonScript>().SetText("Players");
        buttons[3].GetComponent<ButtonScript>().SetCallback(LoadPlayersMenu);
        Pause_List.MoveTo(0.75f, 0.75f, new Vector3(25.0f, -2.0f, buttons[3].transform.position.z), new Vector3(0.0f, -2.0f, buttons[3].transform.position.z), buttons[3], Action.Ease.Ease_Out);

        //Quit Button
        buttons[4].GetComponent<ButtonScript>().SetText("Quit");
        buttons[4].GetComponent<ButtonScript>().SetCallback(QuitGame);
        Pause_List.MoveTo(1.0f, 0.75f, new Vector3(25.0f, -4.0f, buttons[4].transform.position.z), new Vector3(0.0f, -4.0f, buttons[4].transform.position.z), buttons[4], Action.Ease.Ease_Out);


        //Wait for player input
        Pause_List.AddAction(new CallbackActionUntil(1.75f, CheckButtonClick));
        if(!testAutomation)
        {
            Pause_List.AddAction(new CallbackActionUntil(1.75f, EscPauseScene));
        }
    }

    public void LoadSpeedMenu()
    {
        //Clear the previous scene
        float waitMult = buttons.Count - 1;
        ClearCurrentMenu();
        Pause_List.AddAction(new WaitAction(0.0f, (0.25f *  waitMult) + 0.75f));
        inSubMenu = true;
        menuName = "Speed";
        ++menusOpened[1];
        //Add all the new buttons
        for (int i = 0; i < 4; ++i)
        {
            buttons.Add(Instantiate(buttonPref, new Vector3(0.0f, 20.0f, -3.6f), Quaternion.identity));
        }

        //1X button
        buttons[0].GetComponent<ButtonScript>().SetText("1x Speed");
        buttons[0].GetComponent<ButtonScript>().SetCallback(SetSpeed1);
        if(main.GetSpeedMult() == 1.0f)
        {
            buttons[0].GetComponent<ButtonScript>().SetDisabled();
        }
        Pause_List.MoveTo(0.0f, 0.75f, new Vector3(25.0f, 4.0f, buttons[0].transform.position.z), new Vector3(0.0f, 4.0f, buttons[0].transform.position.z), buttons[0], Action.Ease.Ease_Out);

        //2X button
        buttons[1].GetComponent<ButtonScript>().SetText("2x Speed");
        buttons[1].GetComponent<ButtonScript>().SetCallback(SetSpeed2);
        if(main.GetSpeedMult() == 2.0f)
        {
            buttons[1].GetComponent<ButtonScript>().SetDisabled();
        }
        Pause_List.MoveTo(0.25f, 0.75f, new Vector3(25.0f, 2.0f, buttons[1].transform.position.z), new Vector3(0.0f, 2.0f, buttons[1].transform.position.z), buttons[1], Action.Ease.Ease_Out);

        //4X button
        buttons[2].GetComponent<ButtonScript>().SetText("4x Speed");
        buttons[2].GetComponent<ButtonScript>().SetCallback(SetSpeed4);
        if(main.GetSpeedMult() == 4.0f)
        {
            buttons[2].GetComponent<ButtonScript>().SetDisabled();
        }
        Pause_List.MoveTo(0.5f, 0.75f, new Vector3(25.0f, 0.0f, buttons[2].transform.position.z), new Vector3(0.0f, 0.0f, buttons[2].transform.position.z), buttons[2], Action.Ease.Ease_Out);

        //Return button
        buttons[3].GetComponent<ButtonScript>().SetText("Return");
        buttons[3].GetComponent<ButtonScript>().SetCallback(ReturnToMenu);
        Pause_List.MoveTo(0.75f, 0.75f, new Vector3(25.0f, -2.0f, buttons[3].transform.position.z), new Vector3(0.0f, -2.0f, buttons[3].transform.position.z), buttons[3], Action.Ease.Ease_Out);

        //Pause_List.AddAction(new CallbackActionUntil(1.5f, EscSubMenu));
        Pause_List.AddAction(new CallbackActionUntil(1.5f, CheckButtonClick));
    }
    

    public void LoadDeckMenu()
    {
        //Clear the previous scene
        float waitMult = buttons.Count - 1;
        ClearCurrentMenu();
        Pause_List.AddAction(new WaitAction(0.0f, (0.25f * waitMult) + 0.75f));
        inSubMenu = true;
        menuName = "Deck";
        ++menusOpened[2];
        //Add all the new buttons
        for (int i = 0; i < 5; ++i)
        {
            buttons.Add(Instantiate(buttonPref, new Vector3(0.0f, 20.0f, -3.6f), Quaternion.identity));
        }

        //52 button
        buttons[0].GetComponent<ButtonScript>().SetText("52 Cards");
        buttons[0].GetComponent<ButtonScript>().SetCallback(SelectSize52);
        if (main.GetDeckSize() == 52)
        {
            buttons[0].GetComponent<ButtonScript>().SetDisabled();
        }
        Pause_List.MoveTo(0.0f, 0.75f, new Vector3(25.0f, 4.0f, buttons[0].transform.position.z), new Vector3(0.0f, 4.0f, buttons[0].transform.position.z), buttons[0], Action.Ease.Ease_Out);

        //48 button
        buttons[1].GetComponent<ButtonScript>().SetText("48 Cards");
        buttons[1].GetComponent<ButtonScript>().SetCallback(SelectSize48);
        if (main.GetDeckSize() == 48)
        {
            buttons[1].GetComponent<ButtonScript>().SetDisabled();
        }
        Pause_List.MoveTo(0.25f, 0.75f, new Vector3(25.0f, 2.0f, buttons[1].transform.position.z), new Vector3(0.0f, 2.0f, buttons[1].transform.position.z), buttons[1], Action.Ease.Ease_Out);

        //44 button
        buttons[2].GetComponent<ButtonScript>().SetText("44 Cards");
        buttons[2].GetComponent<ButtonScript>().SetCallback(SelectSize44);
        if (main.GetDeckSize() == 44)
        {
            buttons[2].GetComponent<ButtonScript>().SetDisabled();
        }
        Pause_List.MoveTo(0.5f, 0.75f, new Vector3(25.0f, 0.0f, buttons[2].transform.position.z), new Vector3(0.0f, 0.0f, buttons[2].transform.position.z), buttons[2], Action.Ease.Ease_Out);

        //Return button
        buttons[3].GetComponent<ButtonScript>().SetText("Return");
        buttons[3].GetComponent<ButtonScript>().SetCallback(ReturnToMenu);
        Pause_List.MoveTo(0.75f, 0.75f, new Vector3(25.0f, -2.0f, buttons[3].transform.position.z), new Vector3(-2.5f, -2.0f, buttons[3].transform.position.z), buttons[3], Action.Ease.Ease_Out);

        //Apply change buutton
        buttons[4].GetComponent<ButtonScript>().SetText("Apply");
        Pause_List.MoveTo(1.0f, 0.75f, new Vector3(25.0f, -2.0f, buttons[4].transform.position.z), new Vector3(2.5f, -2.0f, buttons[4].transform.position.z), buttons[4], Action.Ease.Ease_Out);


        Pause_List.AddAction(new CallbackActionUntil(1.75f, CheckButtonClick));
        //Pause_List.AddAction(new CallbackActionUntil(1.75f, EscSubMenu));
    }

    public void LoadPlayersMenu()
    {
        //Clear the previous scene
        float waitMult = buttons.Count - 1;
        ClearCurrentMenu();
        Pause_List.AddAction(new WaitAction(0.0f, (0.25f * waitMult) + 0.75f));
        inSubMenu = true;
        menuName = "Players";
        ++menusOpened[3];
        //Add all the new buttons
        for (int i = 0; i < 5; ++i)
        {
            buttons.Add(Instantiate(buttonPref, new Vector3(0.0f, 20.0f, -3.6f), Quaternion.identity));
        }

        //3 Players button
        buttons[0].GetComponent<ButtonScript>().SetText("3 Players");
        buttons[0].GetComponent<ButtonScript>().SetCallback(Select3Players);
        if (main.GetNumPlayers() == 3)
        {
            buttons[0].GetComponent<ButtonScript>().SetDisabled();
        }
        Pause_List.MoveTo(0.0f, 0.75f, new Vector3(25.0f, 4.0f, buttons[0].transform.position.z), new Vector3(0.0f, 4.0f, buttons[0].transform.position.z), buttons[0], Action.Ease.Ease_Out);

        //4 Players button
        buttons[1].GetComponent<ButtonScript>().SetText("4 Players");
        buttons[1].GetComponent<ButtonScript>().SetCallback(Select4Players);
        if (main.GetNumPlayers() == 4)
        {
            buttons[1].GetComponent<ButtonScript>().SetDisabled();
        }
        Pause_List.MoveTo(0.25f, 0.75f, new Vector3(25.0f, 2.0f, buttons[1].transform.position.z), new Vector3(0.0f, 2.0f, buttons[1].transform.position.z), buttons[1], Action.Ease.Ease_Out);

        //5 Players button
        buttons[2].GetComponent<ButtonScript>().SetText("5 Players");
        buttons[2].GetComponent<ButtonScript>().SetCallback(Select5Players);
        if (main.GetNumPlayers() == 5)
        {
            buttons[2].GetComponent<ButtonScript>().SetDisabled();
        }
        Pause_List.MoveTo(0.5f, 0.75f, new Vector3(25.0f, 0.0f, buttons[2].transform.position.z), new Vector3(0.0f, 0.0f, buttons[2].transform.position.z), buttons[2], Action.Ease.Ease_Out);

        //Return button
        buttons[3].GetComponent<ButtonScript>().SetText("Return");
        buttons[3].GetComponent<ButtonScript>().SetCallback(ReturnToMenu);
        Pause_List.MoveTo(0.75f, 0.75f, new Vector3(25.0f, -2.0f, buttons[3].transform.position.z), new Vector3(-2.5f, -2.0f, buttons[3].transform.position.z), buttons[3], Action.Ease.Ease_Out);

        //Apply button
        buttons[4].GetComponent<ButtonScript>().SetText("Apply");
        Pause_List.MoveTo(1.0f, 0.75f, new Vector3(25.0f, -2.0f, buttons[4].transform.position.z), new Vector3(2.5f, -2.0f, buttons[4].transform.position.z), buttons[4], Action.Ease.Ease_Out);

        Pause_List.AddAction(new CallbackActionUntil(1.75f, CheckButtonClick));
        //Pause_List.AddAction(new CallbackActionUntil(1.75f, EscSubMenu));
    }

    public bool EscPauseScene()
    {
        if (inSubMenu || !scenePaused) return false;
        if(Input.GetKeyUp(KeyCode.Escape))
        {
            ResumeGame();
            return false;
        }
        return true;
    }

    public bool EscSubMenu()
    {
        if(!inSubMenu) return false;
        if(Input.GetKeyUp(KeyCode.Escape))
        {
            ReturnToMenu();
            return false;
        }
        return true;
    }


    public void SetSpeed1()
    {
        ++speedSub[0];
        main.SetSpeedMult(1.0f);
        buttons[0].GetComponent<ButtonScript>().SetDisabled();
        buttons[1].GetComponent<ButtonScript>().SetEnabled();
        buttons[2].GetComponent<ButtonScript>().SetEnabled();
        Pause_List.AddAction(new CallbackActionUntil(0.1f, CheckButtonClick));
    }

    public void SetSpeed2()
    {
        ++speedSub[1];
        main.SetSpeedMult(2.0f);
        buttons[0].GetComponent<ButtonScript>().SetEnabled();
        buttons[1].GetComponent<ButtonScript>().SetDisabled();
        buttons[2].GetComponent<ButtonScript>().SetEnabled();
        Pause_List.AddAction(new CallbackActionUntil(0.1f, CheckButtonClick));
    }

    public void SetSpeed4()
    {
        ++speedSub[2];
        main.SetSpeedMult(4.0f);
        buttons[0].GetComponent<ButtonScript>().SetEnabled();
        buttons[1].GetComponent<ButtonScript>().SetEnabled();
        buttons[2].GetComponent<ButtonScript>().SetDisabled();
        Pause_List.AddAction(new CallbackActionUntil(0.1f, CheckButtonClick));
    }


    public void SelectSize52()
    {
        ++sizeSub[0];
        buttons[0].GetComponent<ButtonScript>().SetCallback(DeselectSize52);
        buttons[1].GetComponent<ButtonScript>().SetDisabled();
        buttons[2].GetComponent<ButtonScript>().SetDisabled();
        buttons[4].GetComponent<ButtonScript>().SetCallback(ApplySize52);
        Pause_List.AddAction(new CallbackActionUntil(0.1f, CheckButtonClick));
    }

    public void DeselectSize52()
    {
        ++sizeSub[0];
        buttons[0].GetComponent<ButtonScript>().SetCallback(SelectSize52);
        if(main.GetDeckSize() != 48)
        {
            buttons[1].GetComponent<ButtonScript>().SetEnabled();
        }
        if(main.GetDeckSize() != 44)
        {
            buttons[2].GetComponent<ButtonScript>().SetEnabled();
        }
        buttons[4].GetComponent<ButtonScript>().SetDisabled();
        Pause_List.AddAction(new CallbackActionUntil(0.1f, CheckButtonClick));
    }

    public void ApplySize52()
    {
        //Debug.Log("Applying size 52");
        ++sizeSub[4];
        main.SetDeckSize(52);
        ResumeGame();
    }

    public void SelectSize48()
    {
        ++sizeSub[1];
        buttons[0].GetComponent<ButtonScript>().SetDisabled();
        buttons[1].GetComponent<ButtonScript>().SetCallback(DeselectSize48);
        buttons[2].GetComponent<ButtonScript>().SetDisabled();
        buttons[4].GetComponent<ButtonScript>().SetCallback(ApplySize48);
        Pause_List.AddAction(new CallbackActionUntil(0.1f, CheckButtonClick));
    }

    public void DeselectSize48()
    {
        ++sizeSub[1];
        if(main.GetDeckSize() != 52)
        {
            buttons[0].GetComponent<ButtonScript>().SetEnabled();
        }
        buttons[1].GetComponent<ButtonScript>().SetCallback(SelectSize48);
        if(main.GetDeckSize() != 44)
        {
            buttons[2].GetComponent<ButtonScript>().SetEnabled();
        }
        buttons[4].GetComponent<ButtonScript>().SetDisabled();
        Pause_List.AddAction(new CallbackActionUntil(0.1f, CheckButtonClick));
    }

    public void ApplySize48()
    {
        //Debug.Log("Applying size 48");
        ++sizeSub[4];
        main.SetDeckSize(48);
        ResumeGame();
    }

    public void SelectSize44()
    {
        ++sizeSub[2];
        buttons[0].GetComponent<ButtonScript>().SetDisabled();
        buttons[1].GetComponent<ButtonScript>().SetDisabled();
        buttons[2].GetComponent<ButtonScript>().SetCallback(DeselectSize44);
        buttons[4].GetComponent<ButtonScript>().SetCallback(ApplySize44);
        Pause_List.AddAction(new CallbackActionUntil(0.1f, CheckButtonClick));
    }

    public void DeselectSize44()
    {
        ++sizeSub[2];
        if(main.GetDeckSize() != 52)
        {
            buttons[0].GetComponent<ButtonScript>().SetEnabled();
        }
        if(main.GetDeckSize() != 48)
        {
            buttons[1].GetComponent<ButtonScript>().SetEnabled();
        }
        buttons[2].GetComponent<ButtonScript>().SetCallback(SelectSize44);
        buttons[4].GetComponent<ButtonScript>().SetDisabled();
        Pause_List.AddAction(new CallbackActionUntil(0.1f, CheckButtonClick));
    }

    public void ApplySize44()
    {
        //Debug.Log("Applying Size 44");
        ++sizeSub[4];
        main.SetDeckSize(44);
        ResumeGame();
    }



    public void Select3Players()
    {
        ++playersSub[0];
        buttons[0].GetComponent<ButtonScript>().SetCallback(Deselect3Players);
        buttons[1].GetComponent<ButtonScript>().SetDisabled();
        buttons[2].GetComponent<ButtonScript>().SetDisabled();
        buttons[4].GetComponent<ButtonScript>().SetCallback(Apply3Players);
        Pause_List.AddAction(new CallbackActionUntil(0.1f, CheckButtonClick));
    }

    public void Deselect3Players()
    {
        ++playersSub[0];
        buttons[0].GetComponent<ButtonScript>().SetCallback(Select3Players);
        if (main.GetNumPlayers() != 4)
        {
            buttons[1].GetComponent<ButtonScript>().SetEnabled();
        }
        if (main.GetNumPlayers() != 5)
        {
            buttons[2].GetComponent<ButtonScript>().SetEnabled();
        }
        buttons[4].GetComponent<ButtonScript>().SetDisabled();
        Pause_List.AddAction(new CallbackActionUntil(0.1f, CheckButtonClick));
    }

    public void Apply3Players()
    {
        //Debug.Log("Applying 3 Players");
        ++playersSub[4];
        main.SetNumPlayers(3);
        ResumeGame();
    }

    public void Select4Players()
    {
        ++playersSub[1];
        buttons[0].GetComponent<ButtonScript>().SetDisabled();
        buttons[1].GetComponent<ButtonScript>().SetCallback(Deselect4Players);
        buttons[2].GetComponent<ButtonScript>().SetDisabled();
        buttons[4].GetComponent<ButtonScript>().SetCallback(Apply4Players);
        Pause_List.AddAction(new CallbackActionUntil(0.1f, CheckButtonClick));
    }

    public void Deselect4Players()
    {
        ++playersSub[1];
        if (main.GetNumPlayers() != 3)
        {
            buttons[0].GetComponent<ButtonScript>().SetEnabled();
        }
        buttons[1].GetComponent<ButtonScript>().SetCallback(Select4Players);
        if (main.GetNumPlayers() != 5)
        {
            buttons[2].GetComponent<ButtonScript>().SetEnabled();
        }
        buttons[4].GetComponent<ButtonScript>().SetDisabled();
        Pause_List.AddAction(new CallbackActionUntil(0.1f, CheckButtonClick));
    }

    public void Apply4Players()
    {
        //Debug.Log("Applying 4 players");
        ++playersSub[4];
        main.SetNumPlayers(4);
        ResumeGame();
    }

    public void Select5Players()
    {
        ++playersSub[2];
        buttons[0].GetComponent<ButtonScript>().SetDisabled();
        buttons[1].GetComponent<ButtonScript>().SetDisabled();
        buttons[2].GetComponent<ButtonScript>().SetCallback(Deselect5Players);
        buttons[4].GetComponent<ButtonScript>().SetCallback(Apply5Players);
        Pause_List.AddAction(new CallbackActionUntil(0.1f, CheckButtonClick));
    }

    public void Deselect5Players()
    {
        ++playersSub[2];
        if (main.GetNumPlayers() != 3)
        {
            buttons[0].GetComponent<ButtonScript>().SetEnabled();
        }
        if (main.GetNumPlayers() != 4)
        {
            buttons[1].GetComponent<ButtonScript>().SetEnabled();
        }
        buttons[2].GetComponent<ButtonScript>().SetCallback(Select5Players);
        buttons[4].GetComponent<ButtonScript>().SetDisabled();
        Pause_List.AddAction(new CallbackActionUntil(0.1f, CheckButtonClick));
    }

    public void Apply5Players()
    {
        //Debug.Log("Applying 5 Players");
        ++playersSub[4];
        main.SetNumPlayers(5);
        ResumeGame();
    }
}
