using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class InteractionUI : MonoBehaviour
{
    [SerializeField] private TMP_Text promptIcon;
    [SerializeField] private TMP_Text actionText;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private RectTransform promptRoot;

    private Transform target;

    private void Awake()
    {
        promptRoot.gameObject.SetActive(true);
    }

    private void Update()
    {
        if (target == null)
            return;

        Vector3 screenPosition =
            playerCamera.WorldToScreenPoint(target.position);

        promptRoot.position = screenPosition;
    }

    public async void Show(string icon, string tableName, string key)
    {
        promptIcon.text = icon;

        var localizedString = new LocalizedString(tableName, key);

        actionText.text = await localizedString.GetLocalizedStringAsync().Task;

        promptRoot.gameObject.SetActive(true);
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;

        if (target == null)
        {
            Hide();
        }
        else
        {
            Show(
                "[E]",
                LocalizationKeys.Tables.Interaction,
                LocalizationKeys.Interaction.PickUp
            );
        }
    }

    public void Hide()
    {
        promptRoot.gameObject.SetActive(false);
    }
}