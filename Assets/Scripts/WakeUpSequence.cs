using System.Collections;
using TMPro;
using UnityEngine;

public class WakeUpSequence : MonoBehaviour
{
    [Header("Kıyafetler")]
    [SerializeField] private GameObject pijamaOutfit;
    [SerializeField] private GameObject footballOutfit;

    [Header("Efekt, Animasyon ve UI")]
    [SerializeField] private Animator animator;
    [SerializeField] private ParticleSystem transformVfx;
    [SerializeField] private GameObject wakeUpButton;
    [SerializeField] private GameObject takilButton;
    [SerializeField] private GameObject navBar;
    [SerializeField] private GameObject speechBubble;
    [SerializeField] private CVSectionManager sectionManager;
    [SerializeField] private Vector3 takilWorldOffset = new Vector3(0f, 2.35f, 0f);
    [SerializeField] private Vector2 takilScreenOffset = new Vector2(-74f, 18f);
    [SerializeField] private float jumpDuration = 0.85f;
    [SerializeField] private float jumpHeight = 1.6f;

    private static readonly Vector3 WakeLandingPos = new Vector3(-0.95f, 0.0f, 1.45f);
    private static readonly Vector3 BallDefaultPos = new Vector3(1.4f, 0.22f, -0.8f);
    private static readonly Vector3 GoalTargetPos = new Vector3(-2.65f, 0.22f, -2.0f);

    private bool hasWokenUp = false;
    private bool isFreeRoaming = false;
    private bool isSeated = false;
    private int wakeClickCount = 0;

    private RectTransform wakeRect;
    private RectTransform takilRect;
    private RectTransform canvasRect;
    private UnityEngine.UI.Button takilBtnComp;
    private CanvasGroup takilCanvasGroup;

    private bool chairRestCached = false;
    private Vector3 chairRestPos;
    private Quaternion chairRestRot;

    public bool HasWokenUp => hasWokenUp;
    public bool IsFreeRoaming => isFreeRoaming;

    private void Awake()
    {
        CacheTakilReferences();
    }

    private void Start()
    {
        CacheTakilReferences();
        if (sectionManager == null)
            sectionManager = FindFirstObjectByType<CVSectionManager>();

        // Uyanmadan önce "Takıl" butonu kesinlikle gizli başlar.
        if (takilButton != null)
            takilButton.SetActive(false);

        if (navBar != null)
            navBar.SetActive(false);
    }

    private void CacheTakilReferences()
    {
        if (wakeUpButton != null)
        {
            wakeRect = wakeUpButton.GetComponent<RectTransform>();
            if (canvasRect == null)
            {
                var wc = wakeUpButton.GetComponentInParent<Canvas>();
                if (wc != null) canvasRect = wc.GetComponent<RectTransform>();
            }
        }

        if (takilButton == null) return;

        takilRect = takilButton.GetComponent<RectTransform>();
        takilBtnComp = takilButton.GetComponent<UnityEngine.UI.Button>();
        takilCanvasGroup = takilButton.GetComponent<CanvasGroup>();

        var parentCanvas = takilButton.GetComponentInParent<Canvas>();
        if (parentCanvas != null)
            canvasRect = parentCanvas.GetComponent<RectTransform>();
    }

    private void LateUpdate()
    {
        bool inRoomOverview = (sectionManager == null || sectionManager.CurrentSection == 0);

        if (!hasWokenUp)
        {
            if (wakeUpButton != null && wakeUpButton.activeSelf != inRoomOverview)
                wakeUpButton.SetActive(inRoomOverview);
            if (wakeClickCount == 1 && speechBubble != null && speechBubble.activeSelf != inRoomOverview)
                speechBubble.SetActive(inRoomOverview);
            if (inRoomOverview)
                UpdateWakePosition();
            return;
        }

        if (takilButton == null) return;

        if (takilButton.activeSelf != inRoomOverview)
            takilButton.SetActive(inRoomOverview);

        if (!inRoomOverview) return;

        UpdateTakilPosition();
    }

    private void UpdateWakePosition()
    {
        var cam = Camera.main;
        if (cam == null || wakeRect == null || canvasRect == null) return;

        // Yatakta yatan karakterin sol yanına hizala (hem dik hem yatay ekranda yatağın yanında kalır)
        Vector3 worldAnchor = transform.position + new Vector3(-0.35f, 0.55f, -0.15f);
        Vector3 screenPoint = cam.WorldToScreenPoint(worldAnchor);
        if (screenPoint.z <= 0f) return;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPoint, null, out Vector2 localPoint))
        {
            bool isPortrait = Screen.height > Screen.width;
            Vector2 wakeOffset = isPortrait ? new Vector2(0f, 34f) : new Vector2(-58f, 22f);
            wakeRect.anchorMin = new Vector2(0.5f, 0.5f);
            wakeRect.anchorMax = new Vector2(0.5f, 0.5f);
            wakeRect.pivot = new Vector2(0.5f, 0.5f);
            wakeRect.anchoredPosition = ClampToCanvas(localPoint + wakeOffset, wakeRect.rect.size);
        }
    }

    private void UpdateTakilPosition()
    {
        var cam = Camera.main;
        if (cam == null || takilRect == null || canvasRect == null) return;

        Vector3 headOffset = isSeated ? new Vector3(0f, 2.22f, 0f) : takilWorldOffset;
        Vector3 worldAnchor = transform.position + headOffset;
        Vector3 screenPoint = cam.WorldToScreenPoint(worldAnchor);

        if (screenPoint.z <= 0f) return;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPoint, null, out Vector2 localPoint))
        {
            bool isPortrait = Screen.height > Screen.width;
            Vector2 offset = isPortrait ? new Vector2(-38f, 26f) : takilScreenOffset;
            takilRect.anchorMin = new Vector2(0.5f, 0.5f);
            takilRect.anchorMax = new Vector2(0.5f, 0.5f);
            takilRect.pivot = new Vector2(0.5f, 0.5f);
            takilRect.anchoredPosition = ClampToCanvas(localPoint + offset, takilRect.rect.size);
        }
    }

    private Vector2 ClampToCanvas(Vector2 pos, Vector2 elemSize)
    {
        if (canvasRect == null) return pos;
        Rect r = canvasRect.rect;
        float padX = elemSize.x * 0.5f + 16f;
        float padY = elemSize.y * 0.5f + 16f;
        pos.x = Mathf.Clamp(pos.x, r.xMin + padX, r.xMax - padX);
        pos.y = Mathf.Clamp(pos.y, r.yMin + padY, r.yMax - padY);
        return pos;
    }

    public void TriggerWakeUp()
    {
        if (hasWokenUp) return;

        wakeClickCount++;
        if (wakeClickCount == 1)
        {
            if (speechBubble != null)
                speechBubble.SetActive(true);
            if (wakeUpButton != null)
            {
                var tmpTxt = wakeUpButton.GetComponentInChildren<TMP_Text>();
                if (tmpTxt != null) tmpTxt.text = "Hadi Kalk!";
                var legacyTxt = wakeUpButton.GetComponentInChildren<UnityEngine.UI.Text>();
                if (legacyTxt != null) legacyTxt.text = "Hadi Kalk!";
            }
            return;
        }

        hasWokenUp = true;

        if (wakeUpButton != null)
            wakeUpButton.SetActive(false);
        if (speechBubble != null)
            speechBubble.SetActive(false);

        StartCoroutine(WakeUpRoutine());
    }

    public void TriggerFreeRoam()
    {
        if (!hasWokenUp || isFreeRoaming) return;
        StartCoroutine(FreeRoamRoutine());
    }

    private IEnumerator WakeUpRoutine()
    {
        if (animator != null)
            animator.SetTrigger("WakeUp");

        Vector3 startPos = transform.position;
        Quaternion startRot = transform.rotation;
        Vector3 endPos = WakeLandingPos;
        bool swapped = false;

        float elapsed = 0f;
        while (elapsed < jumpDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / jumpDuration);

            Vector3 pos = Vector3.Lerp(startPos, endPos, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * jumpHeight;
            transform.position = pos;

            Quaternion upright = Quaternion.Euler(0f, t * 360f, 0f);
            transform.rotation = Quaternion.Slerp(startRot, upright, Mathf.Clamp01(t * 2f));

            if (!swapped && t >= 0.5f)
            {
                swapped = true;
                if (transformVfx != null)
                    transformVfx.Play();
                if (pijamaOutfit != null)
                    pijamaOutfit.SetActive(false);
                if (footballOutfit != null)
                    footballOutfit.SetActive(true);
            }

            yield return null;
        }

        transform.position = endPos;
        transform.rotation = Quaternion.Euler(0f, 135f, 0f);

        CacheTakilReferences();
        if (takilButton != null)
        {
            takilButton.SetActive(true);
            SetTakilInteractable(true);
            UpdateTakilPosition();
        }
    }

    private void SetTakilInteractable(bool interactable)
    {
        if (takilBtnComp != null)
            takilBtnComp.interactable = interactable;
        if (takilCanvasGroup != null)
            takilCanvasGroup.alpha = interactable ? 1f : 0.65f;
    }

    private IEnumerator FreeRoamRoutine()
    {
        isFreeRoaming = true;
        SetTakilInteractable(false);

        var chair = GameObject.Find("Gaming_Chair");
        if (chair != null && !chairRestCached)
        {
            chairRestCached = true;
            chairRestPos = chair.transform.position;
            chairRestRot = chair.transform.rotation;
        }

        // Eğer karakter zaten koltukta oturuyorsa önce koltuktan kalksın
        if (isSeated)
        {
            isSeated = false;
            yield return MoveTo(new Vector3(1.25f, 0f, 1.55f), 0.25f);
        }

        var ball = GameObject.Find("Soccer_Ball");
        if (ball != null && Vector3.Distance(ball.transform.position, GoalTargetPos) < 0.75f)
        {
            // Top zaten kaledeyse tekrar şut çekebilmesi için sahaya yuvarlansın
            yield return RollBallBack(ball.transform, BallDefaultPos, 0.35f);
        }

        // 1. Topa doğru koş
        Vector3 ballPos = ball != null ? ball.transform.position : BallDefaultPos;
        Vector3 kickSpot = new Vector3(ballPos.x + 0.45f, 0f, ballPos.z + 0.25f);
        yield return MoveTo(kickSpot, 0.7f);

        transform.LookAt(new Vector3(GoalTargetPos.x, transform.position.y, GoalTargetPos.z));

        // 2. Topa tekme at (top kaleye uçar, döner ve fileyi sallar)
        if (ball != null)
            StartCoroutine(KickBall(ball.transform, GoalTargetPos, 0.55f));

        yield return new WaitForSeconds(0.35f);

        // 3. Koltuğun yanına git, koltuğu çekip çevir, otur ve masaya dön
        yield return MoveTo(new Vector3(1.25f, 0f, 1.55f), 0.75f);

        if (chair != null)
        {
            Vector3 chairOrigPos = chairRestPos;
            Quaternion chairOrigRot = chairRestRot;
            Vector3 chairPulledPos = chairOrigPos + new Vector3(-0.15f, 0f, -0.25f);
            Quaternion chairPulledRot = Quaternion.Euler(0f, -35f, 0f);

            float t = 0f;
            while (t < 0.35f)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / 0.35f);
                chair.transform.position = Vector3.Lerp(chairOrigPos, chairPulledPos, k);
                chair.transform.rotation = Quaternion.Slerp(chairOrigRot, chairPulledRot, k);
                yield return null;
            }

            yield return MoveTo(new Vector3(chairPulledPos.x, 0.04f, chairPulledPos.z), 0.3f);
            transform.rotation = chairPulledRot;
            isSeated = true;

            t = 0f;
            while (t < 0.45f)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / 0.45f);
                chair.transform.position = Vector3.Lerp(chairPulledPos, chairOrigPos, k);
                chair.transform.rotation = Quaternion.Slerp(chairPulledRot, chairOrigRot, k);
                transform.position = new Vector3(chair.transform.position.x, 0.04f, chair.transform.position.z);
                transform.rotation = chair.transform.rotation;
                yield return null;
            }
        }

        isFreeRoaming = false;
        SetTakilInteractable(true);
    }

    private IEnumerator RollBallBack(Transform ball, Vector3 target, float duration)
    {
        Vector3 start = ball.position;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            Vector3 pos = Vector3.Lerp(start, target, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * 0.25f;
            ball.position = pos;
            ball.Rotate(Vector3.forward * (Time.deltaTime * 540f));
            yield return null;
        }
        ball.position = target;
    }

    private IEnumerator MoveTo(Vector3 target, float duration)
    {
        Vector3 start = transform.position;
        Vector3 dir = (target - start);
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(dir);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            transform.position = Vector3.Lerp(start, target, t);
            yield return null;
        }
        transform.position = target;
    }

    private IEnumerator KickBall(Transform ball, Vector3 target, float duration)
    {
        Vector3 start = ball.position;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            Vector3 pos = Vector3.Lerp(start, target, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * 0.65f;
            ball.position = pos;
            ball.Rotate(Vector3.right * (Time.deltaTime * 720f));
            yield return null;
        }
        ball.position = target;

        var net = GameObject.Find("Net_Group");
        if (net != null)
            StartCoroutine(ShakeNet(net.transform));
    }

    private IEnumerator ShakeNet(Transform net)
    {
        Vector3 orig = net.localPosition;
        float elapsed = 0f;
        while (elapsed < 0.35f)
        {
            elapsed += Time.deltaTime;
            float s = Mathf.Sin(elapsed * 35f) * (1f - elapsed / 0.35f) * 0.08f;
            net.localPosition = orig + new Vector3(0f, 0f, -Mathf.Abs(s));
            yield return null;
        }
        net.localPosition = orig;
    }
}
