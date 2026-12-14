using System.Collections.Generic;
using UnityEngine;

public sealed class ToolTrayController : MonoBehaviour
{
    [SerializeField] private Camera _worldCamera;
    [SerializeField] private Canvas _rootCanvas;
    [SerializeField] private RectTransform _dragLayer;
    [SerializeField] private List<StickyToolItem> _tools = new();

    private void Awake()
    {
        Camera uiCamera = _rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _rootCanvas.worldCamera;

        for (int index = 0; index < _tools.Count; index++)
        {
            _tools[index].Initialize(_worldCamera, uiCamera, _dragLayer);
        }
    }

    public void SetActiveCat(CatController cat)
    {
        for (int index = 0; index < _tools.Count; index++)
        {
            _tools[index].SetActiveCat(cat);
        }
    }

    public void SetToolUnlocked(CatProblemType problemType, bool unlocked)
    {
        for (int index = 0; index < _tools.Count; index++)
        {
            if (_tools[index].ProblemType == problemType)
            {
                _tools[index].SetUnlocked(unlocked);
            }
        }
    }

    public void SetAllToolsUnlocked(bool unlocked)
    {
        for (int index = 0; index < _tools.Count; index++)
        {
            _tools[index].SetUnlocked(unlocked);
        }
    }
}
