using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public sealed class TopDownMinimap : MonoBehaviour
{
    [SerializeField] private Camera overviewCamera;
    [SerializeField] private Transform player;
    [SerializeField] private RectTransform playerMarker;

    private RenderTexture mapTexture;
    private bool needsRefresh;

    private void Start()
    {
        var mapImage = GetComponent<RawImage>();
        Rect mapRect = mapImage.rectTransform.rect;
        const int textureWidth = 432;
        int textureHeight = Mathf.RoundToInt(textureWidth * mapRect.height / mapRect.width);
        mapTexture = new RenderTexture(textureWidth, textureHeight, 16)
        {
            name = "Exploration Map Overview",
            filterMode = FilterMode.Bilinear
        };

        overviewCamera.targetTexture = mapTexture;
        overviewCamera.aspect = (float)textureWidth / textureHeight;
        needsRefresh = true;
        mapImage.texture = mapTexture;
        UpdatePlayerMarker();
    }

    private void LateUpdate()
    {
        if (needsRefresh && mapTexture != null)
        {
            overviewCamera.Render();
            needsRefresh = false;
        }
        UpdatePlayerMarker();
    }

    public void RefreshOverview()
    {
        needsRefresh = true;
    }

    private void UpdatePlayerMarker()
    {
        Vector2 position = overviewCamera.WorldToViewportPoint(player.position);
        playerMarker.anchorMin = position;
        playerMarker.anchorMax = position;
    }

    private void OnDestroy()
    {
        if (overviewCamera != null)
        {
            overviewCamera.targetTexture = null;
        }

        if (mapTexture != null)
        {
            Destroy(mapTexture);
        }
    }
}
