using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScrollViewGenerator : MonoBehaviour
{
    [Header("Prefab Settings")]
    [SerializeField] private GameObject itemPrefab;

    [Header("Scroll View Content")]
    [SerializeField] private RectTransform content;

    [Header("生成する名前")]
    [SerializeField] private List<string> itemNames = new List<string>();

    public bool[] item_check;

    public static ScrollViewGenerator instance = null;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
            return;
        }
    }

        private void FindContent()
{
    GameObject contentObject =
    GameObject.FindGameObjectWithTag("ScrollViewContent");

    if (contentObject != null)
    {
        content = contentObject.GetComponent<RectTransform>();
    }
    else
    {
        content = null;
    }
}


    private void Start()
    {
        GenerateItems();
    }
    private void Update()
    {
        GenerateItems();
        FindContent();
    }

        private void GenerateItems()
    {
        if (content == null)
        {
            return;
        }

        if (itemPrefab == null || content == null)
        {
            return;
        }

        // 既存の子オブジェクトを削除
        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }

        // 名前の数だけPrefabを生成
        for (int i = 0; i < itemNames.Count; i++)
        {
            GameObject newItem = Instantiate(
                itemPrefab,
                content,
                false
            );

            // ItemVisibilityControllerに番号を設定
            ItemVisibilityController visibility =
                newItem.GetComponent<ItemVisibilityController>();

            if (visibility != null)
            {
                visibility.SetItemIndex(i);
            }

            // Prefab内のTextMeshProを取得
            TMP_Text itemText = newItem.GetComponentInChildren<TMP_Text>(true);

            if (itemText != null)
            {
                itemText.text = itemNames[i];
            }
            else
            {
                Debug.LogWarning("Prefab内にTextMeshProが見つかりません。");
            }
        }
    }

    public void item_checker()
    {
        
    }
}
