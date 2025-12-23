using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionController : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.transform.tag == "Portal")
        {
            Cursor.lockState = CursorLockMode.None;
            UIManager.Instance.activeInteraction = true;
            PlayerInfo.Instance.canAttack = false;

            string desc = "던전에 들어가시겠습니까?";
            InteractionUI interactionUI = PlayerInfo.Instance.statusController.canvas.GetComponent<InteractionUI>();

            interactionUI.blackScreenImage.color = new Color(0, 0, 0, 0);
            interactionUI.descriptionTxt.text = desc;
            interactionUI.InteractionObj.SetActive(true);
        }
        else if(collision.transform.tag == "Next")
        {
            StartCoroutine(PlayerInfo.Instance.statusController.canvas.GetComponent<InteractionUI>().FadeOutScreen());
            GameManager.Instance.floor++;
            PlayerPrefs.SetInt("FLOOR", GameManager.Instance.floor);
            PlayerInfo.Instance.canAttack = false;
            PlayerInfo.Instance.canMove = false;
            UIManager.Instance.activeInteraction = false;
        }
    }
}
