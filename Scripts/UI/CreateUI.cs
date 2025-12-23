using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using AYellowpaper.SerializedCollections;

public class CreateUI : MonoBehaviour, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }

    public void OnUpdate()
    {
        if (!(UIManager.Instance.activeEsc || UIManager.Instance.activeSetting))
        {
            if (Input.GetKeyDown(KeySetting.keys[KeyAction.CREATE_UI]))
            {
                if (!PlayerInfo.Instance.questController.isTalking) CreateControl();
            }
            if (PlayerInfo.Instance.questController.isTalking)
            {
                UIManager.Instance.activeCreate = false;
                createUIObject.SetActive(false);
                Cursor.lockState = CursorLockMode.None;
                PlayerInfo.Instance.freeLookCam.m_XAxis.m_MaxSpeed = PlayerInfo.Instance.sensitivity;
                PlayerInfo.Instance.freeLookCam.m_YAxis.m_MaxSpeed = PlayerInfo.Instance.sensitivity / 150f;
                PlayerInfo.Instance.canAttack = false;
            }
        }
    }

    public GameObject createUIObject;

    public Transform holder;
    public Transform ingredientHolder;
    public TextMeshProUGUI resultName;
    public Image resultImage;
    public GameObject recipeObj;
    public GameObject ingredientObj;

    public int selectIndex;

    public List<string> resultItem;
    public List<int> resultAmount;
    public SerializedDictionary<int, string[]> recipeItem;
    public SerializedDictionary<int, int[]> recipeAmount;

    List<Item> results = new List<Item>();
    Dictionary<int, Item[]> recipes = new Dictionary<int, Item[]>();

    // Start is called before the first frame update
    void Start()
    {
        createUIObject.SetActive(false);
        InitializeRecipeUI();
    }

    public void InitializeRecipeUI()
    {
        for(int i = 0; i < resultItem.Count; i++)
        {
            if (ItemDatabase.Instance.GetItem(resultItem[i]).canCreate)
            {
                results.Add(ItemDatabase.Instance.GetItem(resultItem[i]));
                results[i].itemAmount = resultAmount[i];
                recipes.Add(i, new Item[recipeItem[i].Length]);
                for(int j = 0; j < recipes[i].Length; j++)
                {
                    Item nowItem = ItemDatabase.Instance.GetItem(recipeItem[i][j]);
                    nowItem.itemAmount = recipeAmount[i][j];

                    recipes[i][j] = nowItem;
                }
            }
            GameObject obj = Instantiate(recipeObj, holder);
            obj.GetComponent<RecipeObject>().SetRecipe(results[i], i);
        }
        LoadRecipe(0);
    }

    public void CreateControl()
    {
        UIManager.Instance.activeCreate = !UIManager.Instance.activeCreate;
        createUIObject.SetActive(UIManager.Instance.activeCreate);
        LoadRecipe(selectIndex);
    }

    public void LoadRecipe(int i) //클릭한 아이템의 번호를 받아서 조합법 불러오기
    {
        resultName.text = results[i].itemName + " [×" + results[i].itemAmount + "]";
        resultImage.sprite = results[i].itemImage;

        for(int a = 0; a < ingredientHolder.childCount; a++) //필요한 재료 초기화
        {
            Destroy(ingredientHolder.GetChild(a).gameObject);
        }

        for(int j = 0; j < recipes[i].Length; j++)  //필요한 재료 표시
        {
            recipes[i][j].itemAmount = recipeAmount[i][j];

            GameObject t_obj = Instantiate(ingredientObj, ingredientHolder);
            t_obj.transform.Find("ItemName").GetComponent<TextMeshProUGUI>().text = recipes[i][j].itemName;
            t_obj.GetComponentInChildren<Image>().sprite = recipes[i][j].itemImage;
            int nowAmount = 0;
            if(PlayerInfo.Instance.inventoryController.FindItem(recipes[i][j].itemName) != null)
                nowAmount = PlayerInfo.Instance.inventoryController.FindItem(recipes[i][j].itemName).itemAmount; //인벤토리에 저장된 아이템 검색
            int targetAmount = recipes[i][j].itemAmount;
            t_obj.transform.Find("ItemAmount").GetComponent<TextMeshProUGUI>().color = nowAmount >= targetAmount ? Color.green : Color.red;
            t_obj.transform.Find("ItemAmount").GetComponent<TextMeshProUGUI>().text = nowAmount + " / " + targetAmount;
        }
        selectIndex = i;
    }

    public void OnCreateButtonClicked()
    {
        bool canCreateItem = true;
        
        for(int j = 0; j < recipes[selectIndex].Length; j++)
        {
            if (PlayerInfo.Instance.inventoryController.FindItem(recipes[selectIndex][j].itemName) == null) return;

            if (PlayerInfo.Instance.inventoryController.FindItem(recipes[selectIndex][j].itemName).itemAmount < recipes[selectIndex][j].itemAmount)
                canCreateItem = false;
        }
        if (canCreateItem)
        {
            for (int j = 0; j < recipes[selectIndex].Length; j++)
            {
                PlayerInfo.Instance.inventoryController.SubtractItem(recipes[selectIndex][j].itemName, recipes[selectIndex][j].itemAmount);
            }
            PlayerInfo.Instance.inventoryController.AddItem(results[selectIndex]);
        }
        LoadRecipe(selectIndex);
    }
}
