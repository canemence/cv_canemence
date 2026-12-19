using UnityEngine;

public class SimpleHumanoidAnimator : MonoBehaviour
{
    [SerializeField] private Transform leftArmPivot;
    [SerializeField] private Transform rightArmPivot;
    [SerializeField] private Transform leftLegPivot;
    [SerializeField] private Transform rightLegPivot;
    [SerializeField] private Transform headPivot;
    [SerializeField] private GameObject footballOutfit;

    private Vector3 lastPosition;
    private float walkPhase;
    private float idlePhase;

    private void Start()
    {
        lastPosition = transform.position;
    }

    private void LateUpdate()
    {
        if (footballOutfit == null || !footballOutfit.activeInHierarchy)
        {
            lastPosition = transform.position;
            return;
        }

        Vector3 delta = transform.position - lastPosition;
        lastPosition = transform.position;
        float horizSpeed = new Vector2(delta.x, delta.z).magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
        bool isSeated = transform.position.y > 0.02f && horizSpeed < 0.25f;

        if (isSeated)
        {
            // Oyuncu koltuğunda oturma pozu (bacaklar öne bükülü, kollar masaya/klavyeye doğru)
            SetLocalX(leftLegPivot, -85f);
            SetLocalX(rightLegPivot, -85f);
            SetLocalX(leftArmPivot, -55f);
            SetLocalX(rightArmPivot, -55f);
            idlePhase += Time.deltaTime * 2.2f;
            if (headPivot != null)
                headPivot.localRotation = Quaternion.Euler(Mathf.Sin(idlePhase) * 3f, Mathf.Sin(idlePhase * 0.6f) * 5f, 0f);
            return;
        }

        if (horizSpeed > 0.15f)
        {
            walkPhase += Time.deltaTime * 11f;
            float swing = Mathf.Sin(walkPhase) * 36f;
            SetLocalX(leftLegPivot, swing);
            SetLocalX(rightLegPivot, -swing);
            SetLocalX(leftArmPivot, -swing * 0.85f);
            SetLocalX(rightArmPivot, swing * 0.85f);
            if (headPivot != null)
                headPivot.localRotation = Quaternion.Euler(4f, 0f, 0f);
        }
        else
        {
            idlePhase += Time.deltaTime * 2.0f;
            float breathe = Mathf.Sin(idlePhase) * 3f;
            SetLocalX(leftLegPivot, 0f);
            SetLocalX(rightLegPivot, 0f);
            SetLocalX(leftArmPivot, breathe);
            SetLocalX(rightArmPivot, -breathe);
            if (headPivot != null)
                headPivot.localRotation = Quaternion.Euler(Mathf.Sin(idlePhase * 0.8f) * 2.5f, Mathf.Sin(idlePhase * 0.5f) * 4f, 0f);
        }
    }

    private static void SetLocalX(Transform t, float targetAngle)
    {
        if (t == null) return;
        Quaternion target = Quaternion.Euler(targetAngle, 0f, 0f);
        t.localRotation = Quaternion.Slerp(t.localRotation, target, Time.deltaTime * 14f);
    }
}
