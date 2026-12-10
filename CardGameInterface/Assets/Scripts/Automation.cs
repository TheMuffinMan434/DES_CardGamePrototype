using UnityEngine;
using System.Collections.Generic;

public class Automation : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyUp(KeyCode.A))
        {
            GetComponent<Main>().ToggleAutomatedPlayer();
        }

        if(Input.GetKeyUp(KeyCode.T))
        {
            GetComponent<Main>().ToggleTestAutomation();
            GetComponent<PauseMenu>().ToggleTestAutomation();
        }  
    }


    public void ActivateMenuTest()
    {
        GetComponent<PauseMenu>().SetPaused();
    }

    public bool SelectRandomButton(List<GameObject> menuButtons)
    {
        //Debug.Log("Testing the Menu");
        ButtonScript button = menuButtons[Random.Range(0, menuButtons.Count)].GetComponent<ButtonScript>();
        if(button && !button.GetDisabled() && button.GetText() != "Quit")
        {
            button.ActivateCallback();
            return false;
        }
        return true;
    }
}
