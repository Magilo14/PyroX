using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;

public class InteractionUI : MonoBehaviour
{
    [Header("Referências de câmara")]
    [SerializeField] private Canvas canvas;
    [SerializeField] private Camera playerCamera;

    // Só é necessário preencher se o Canvas NÃO for "Screen Space - Overlay"
    [SerializeField] private Camera uiCamera;

    [Header("UI")]
    [SerializeField] private RectTransform promptRoot;
    [SerializeField] private CanvasGroup canvasGroup;   // opcional, para fade suave
    [SerializeField] private TMP_Text keyText;           // badge, ex.: "E"
    [SerializeField] private TMP_Text actionText;        // label, ex.: "Pick up"

    [Header("Posicionamento")]
    [SerializeField] private Vector2 screenOffset = new Vector2(0f, 28f);

    [Header("Fade (0 = instantâneo, como antes)")]
    [SerializeField] private float fadeSpeed = 12f;

    private Transform target;
    private bool isVisible;
    private string currentKey;
    private string currentAction;
    private readonly LocalizedString localizedAction = new LocalizedString(LocalizationKeys.Tables.Interaction, "");

    private void Awake()
    {
        NormalizeRectTransform();

        if (canvasGroup != null)
            canvasGroup.alpha = 0f;

        Hide();
    }

    // A caixa aparecer "deslocada" do objeto é quase sempre Pivot/Anchors
    // mal configurados no prefab: promptRoot.position coloca o PIVOT no ponto
    // do ecrã, não o centro visual da caixa. Forçamos aqui para nunca
    // depender de configuração manual no Inspector.
    private void NormalizeRectTransform()
    {
        promptRoot.anchorMin = new Vector2(0.5f, 0.5f);
        promptRoot.anchorMax = new Vector2(0.5f, 0.5f);
        promptRoot.pivot = new Vector2(0.5f, 0.5f);
    }

    // IMPORTANTE: LateUpdate, não Update.
    // PlayerLook (rotação da câmara) e PlayerMovement (posição do jogador)
    // correm em Update(), em ordem não garantida. Se a UI também lesse a
    // câmara em Update(), ficava 1 frame atrasada em alguns frames -> tremor.
    // LateUpdate garante que a câmara já está na posição/rotação final deste frame.
    private void LateUpdate()
    {
        UpdateFade();

        if (target == null)
            return;

        Vector3 viewportPoint = playerCamera.WorldToViewportPoint(target.position);

        bool inFront = viewportPoint.z > 0f
            && viewportPoint.x > 0f && viewportPoint.x < 1f
            && viewportPoint.y > 0f && viewportPoint.y < 1f;

        SetVisible(inFront);

        if (!inFront)
            return;

        Vector3 screenPosition = playerCamera.WorldToScreenPoint(target.position);
        screenPosition.x += screenOffset.x;
        screenPosition.y += screenOffset.y;

        // Arredondar para pixels inteiros elimina o "tremeliche" fino nos
        // contornos do texto TMP que acontece quando a posição tem casas
        // decimais (sub-pixel), muito notório ao andar/correr.
        screenPosition.x = Mathf.Round(screenPosition.x);
        screenPosition.y = Mathf.Round(screenPosition.y);

        PositionPrompt(screenPosition);
    }

    private void UpdateFade()
    {
        if (canvasGroup == null)
            return;

        float targetAlpha = isVisible ? 1f : 0f;

        canvasGroup.alpha = fadeSpeed <= 0f
            ? targetAlpha
            : Mathf.MoveTowards(canvasGroup.alpha, targetAlpha, fadeSpeed * Time.unscaledDeltaTime);
    }

    private void PositionPrompt(Vector3 screenPosition)
    {
        // Screen Space - Overlay: RectTransform.position já corresponde
        // 1:1 a pixels de ecrã, atribuição direta funciona bem.
        if (canvas == null || canvas.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            promptRoot.position = screenPosition;
            return;
        }

        // Screen Space - Camera / World Space: é preciso converter,
        // senão a caixa "salta" ou distorce quando o CanvasScaler entra em ação.
        Camera cam = canvas.renderMode == RenderMode.ScreenSpaceCamera
            ? (canvas.worldCamera != null ? canvas.worldCamera : uiCamera)
            : uiCamera;

        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                canvas.transform as RectTransform,
                screenPosition,
                cam,
                out Vector3 worldPoint))
        {
            promptRoot.position = worldPoint;
        }
    }

    private void SetVisible(bool visible)
    {
        if (isVisible == visible)
            return;

        isVisible = visible;

        // Com CanvasGroup, quem desliga o GameObject é o fade (alpha chega a 0).
        // Sem CanvasGroup, mantém o comportamento instantâneo de antes.
        if (canvasGroup == null)
            promptRoot.gameObject.SetActive(visible);
        else if (visible)
            promptRoot.gameObject.SetActive(true);
    }

    public void Show(string key, string action, Transform interactionPoint)
    {
        // Nunca deixar o alvo cair para null silenciosamente por falta
        // de configuração no Inspector — isso fazia a caixa "desaparecer"
        // permanentemente para esse objeto.
        if (interactionPoint == null)
        {
            Debug.LogWarning(
                $"InteractionUI.Show recebeu interactionPoint nulo para a ação '{action}'. " +
                "Verifica se o Interaction Point está atribuído no Inspector do objeto."
            );
            return;
        }

        target = interactionPoint;

        bool changed = currentKey != key || currentAction != action;

        if (changed)
        {
            currentKey = key;
            currentAction = action;

            if (keyText != null)
                keyText.text = key;

            localizedAction.StringChanged -= OnLocalizedStringChanged;

            localizedAction.TableReference = LocalizationKeys.Tables.Interaction;
            localizedAction.TableEntryReference = action;

            localizedAction.StringChanged += OnLocalizedStringChanged;

            actionText.text = localizedAction.GetLocalizedString();

            // Se Background tiver Content Size Fitter / Layout Group, o novo
            // tamanho só seria aplicado no fim do frame por defeito. Forçamos
            // já, para a posição calculada a seguir (mesmo frame, em
            // LateUpdate) usar o tamanho correto e a caixa não "saltar".
            LayoutRebuilder.ForceRebuildLayoutImmediate(promptRoot);
        }

        SetVisible(true);
    }

    private void OnLocalizedStringChanged(string value)
    {
        actionText.text = value;
    }

    private void OnDestroy()
    {
        localizedAction.StringChanged -= OnLocalizedStringChanged;
    }

    public void Hide()
    {
        target = null;
        SetVisible(false);

        if (canvasGroup == null)
            promptRoot.gameObject.SetActive(false);
    }
}