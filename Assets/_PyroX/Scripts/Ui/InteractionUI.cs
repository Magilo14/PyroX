using TMPro;
using UnityEngine;

public class InteractionUI : MonoBehaviour
{
    [SerializeField] private RectTransform promptRoot;
    [SerializeField] private TMP_Text promptText;
    [SerializeField] private Camera playerCamera;

    private Transform target;

    private void Awake()
    {
        Hide();
    }

    private void Update()
    {
        if (target == null)
            return;

        Vector3 viewportPoint = playerCamera.WorldToViewportPoint(target.position);

        // Se estiver atrás da câmara, esconde o prompt
        if (viewportPoint.z <= 0f)
        {
            promptRoot.gameObject.SetActive(false);
            return;
        }

        // Se estiver à frente, garante que o prompt está visível
        if (!promptRoot.gameObject.activeSelf)
            promptRoot.gameObject.SetActive(true);

        Vector3 screenPosition =
            playerCamera.WorldToScreenPoint(target.position);

        screenPosition.y += 28f;

        promptRoot.position = screenPosition;
    }

    public void Show(string text, Transform interactionPoint)
    {
        promptText.text = text;
        target = interactionPoint;

        promptRoot.gameObject.SetActive(true);
    }

    public void Hide()
    {
        target = null;
        promptRoot.gameObject.SetActive(false);
    }
}