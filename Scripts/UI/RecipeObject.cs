using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class RecipeObject : MonoBehaviour
{
    public int index;

    public void SetRecipe(Item item, int i)
    {
        transform.GetChild(0).GetComponent<Image>().sprite = item.itemImage;
        GetComponentInChildren<TextMeshProUGUI>().text = item.itemName;
        index = i;
    }

    public void OnRecipeClicked()
    {
        GameObject.FindGameObjectWithTag("MainCanvas").GetComponent<CreateUI>().LoadRecipe(index);
        SoundManager.Instance.AudioInEvent("UI_Click");
    }
}
