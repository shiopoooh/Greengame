using UnityEngine;

public class ItemVisibilityController : MonoBehaviour
{
    [SerializeField] private GameObject targetImage;
    private int itemIndex;

    public void SetItemIndex(int index)
    {
        itemIndex = index;
        RefreshDisplay();
    }

    public void RefreshDisplay()
    {
        if (ScrollViewGenerator.instance == null
            || ScrollViewGenerator.instance.item_check == null
            || itemIndex >= ScrollViewGenerator.instance.item_check.Length)
        {
            return;
        }

        bool isChecked = ScrollViewGenerator.instance.item_check[itemIndex];

        if (targetImage != null)
        {
            targetImage.SetActive(!isChecked);
        }
    }
}