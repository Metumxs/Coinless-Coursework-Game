using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;


/// <summary>
/// Handles the guide content showing logic on the GuideScreen.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class GuideContentDisplayController : MonoBehaviour
{
    [Header("Sections (Menu Button → Content Panel)")]
    [Tooltip("Order of elements is important: the index of the button corresponds to the index of the panel")]
    [SerializeField]
    private GuideSectionData[] _guideSections;

    [System.Serializable]
    public struct GuideSectionData
    {
        public Button guideMenuButton;
        public GameObject guideContent;
    }

    private void OnEnable()
    {
        // By default show the first section
        OnShowGuideSectionContentButtonClicked(0);
    }

    /// <summary>
    /// Show one section by index and hide all the others.
    /// Called by buttons through the inspector.
    /// </summary>
    public void OnShowGuideSectionContentButtonClicked(int indexToShow) // renaming will break references
    {
        for (int i = 0; i < _guideSections.Length; i++)
        {
            // Check if the current section should be shown
            bool shouldActivate = (i == indexToShow);
            var content = _guideSections[i].guideContent;
            if (content.activeSelf != shouldActivate)
                content.SetActive(shouldActivate);

            // Force rebuild the layout if the section is shown.
            // This is needed because the ScrollRect needs to be updated.
            if (shouldActivate)
            {
                var rectTransform = _guideSections[i].guideContent.GetComponent<RectTransform>();
                LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
            }
        }
    }
}

