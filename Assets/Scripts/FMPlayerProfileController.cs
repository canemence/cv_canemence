using UnityEngine;

public class FMPlayerProfileController : MonoBehaviour
{
    [SerializeField] private UnityEngine.UI.Button closeButton;
    [SerializeField] private CVSectionManager sectionManager;

    private void Awake()
    {
        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(() =>
            {
                if (sectionManager == null)
                    sectionManager = FindFirstObjectByType<CVSectionManager>();
                if (sectionManager != null)
                    sectionManager.FocusSection(0);
            });
        }
    }
}
