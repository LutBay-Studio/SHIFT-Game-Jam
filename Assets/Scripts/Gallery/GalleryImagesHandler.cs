using UnityEngine;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

public class GalleryImagesHandler : MonoBehaviour
{
    [SerializeField] private UserDatabase userDatabase;

    [Header("Spawning")]
    [Tooltip("Parent that holds every gallery page (e.g. the Viewport).")]
    [SerializeField] private RectTransform galleriesParent;
    [Tooltip("Empty RectTransform with your GridLayoutGroup / ContentSizeFitter on it.")]
    [SerializeField] private GameObject galleryPagePrefab;
    [Tooltip("Your existing cell prefab (has 2+ Images, sprite goes on the 2nd).")]
    [SerializeField] private GameObject galleryCellPrefab;

    [Tooltip("Optional: so the scroll view follows the active page.")]
    [SerializeField] private ScrollRect scrollRect;

    [Header("Spawned (editor-persisted)")]
    [SerializeField]
    private SerializableDictionary<string, GameObject> galleries =
        new SerializableDictionary<string, GameObject>();

    private GameObject currentGallery;

    private void Start()
    {
        string first = "";
        foreach (UserInfo user in userDatabase.Users)
        {
            if (first == "")
            {
                first = user.UserName;
            }
            if (user != null && galleries.TryGetValue(user.UserName, out GameObject g) && g != null)
                g.SetActive(false);
        }
        galleries[first].SetActive(true);
        ShowGallery(first);
    }

    public void ShowGallery(string userName)
    {
        foreach (var gallery in galleries)
        {
            gallery.Value.SetActive(userName == gallery.Key);
            if (userName == gallery.Key)
            {
                currentGallery = gallery.Value;
            }
        }

        if (scrollRect != null)
        {
            scrollRect.content = currentGallery.GetComponent<RectTransform>();
            scrollRect.verticalNormalizedPosition = 1f;
        }
        
        print("Gallery current:" + currentGallery.name);
        currentGallery.SetActive(true);
    }

    [ContextMenu("Spawn Missing Galleries")]
    public void SpawnMissingGalleries()
    {
        if (userDatabase == null || galleriesParent == null ||
            galleryPagePrefab == null || galleryCellPrefab == null)
        {
            Debug.LogWarning("GalleryImagesHandler: assign database, parent and both prefabs first.");
            return;
        }

        foreach (UserInfo user in userDatabase.Users)
        {
            if (user == null || string.IsNullOrEmpty(user.UserName)) continue;

            // Already spawned (and not deleted) -> leave it alone so editor changes stay.
            if (galleries.TryGetValue(user.UserName, out GameObject existing) && existing != null)
                continue;

            galleries[user.UserName] = BuildGallery(user);
        }

        MarkDirty();
    }

    /// <summary>Destroys ALL spawned galleries (and your edits to them) and rebuilds.</summary>
    [ContextMenu("Rebuild All Galleries (discards edits)")]
    private void RebuildAllGalleries()
    {
        foreach (UserInfo user in userDatabase.Users)
        {
            if (user == null) continue;
            if (galleries.TryGetValue(user.UserName, out GameObject g) && g != null)
                DestroyObject(g);
        }

        galleries.Clear();
        SpawnMissingGalleries();
    }

    private GameObject BuildGallery(UserInfo user)
    {
        GameObject page = Create(galleryPagePrefab, galleriesParent);
        page.name = $"Gallery_{user.UserName}";

        if (user.Gallery != null)
        {
            foreach (Sprite sprite in user.Gallery.SpriteList)
            {
                GameObject cell = Create(galleryCellPrefab, page.transform);
                SetCellSprite(cell.transform, sprite);
            }
        }

        return page;
    }

    private GameObject Create(GameObject prefab, Transform parent)
    {
#if UNITY_EDITOR
        if (!Application.isPlaying && PrefabUtility.IsPartOfPrefabAsset(prefab))
        {
            // Keeps the prefab link so cells can still receive prefab updates.
            GameObject obj = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            Undo.RegisterCreatedObjectUndo(obj, "Spawn Gallery");
            return obj;
        }
#endif
        return Instantiate(prefab, parent);
    }

    private void DestroyObject(GameObject obj)
    {
#if UNITY_EDITOR
        if (!Application.isPlaying) { Undo.DestroyObjectImmediate(obj); return; }
#endif
        Destroy(obj);
    }

    private void MarkDirty()
    {
#if UNITY_EDITOR
        if (Application.isPlaying) return;
        EditorUtility.SetDirty(this);
        EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif
    }

    [ContextMenu("Update Gallery Images Only")]
    public void UpdateGalleryImagesOnly()
    {
        if (userDatabase == null)
        {
            Debug.LogWarning("GalleryImagesHandler: assign the user database first.");
            return;
        }

        foreach (UserInfo user in userDatabase.Users)
        {
            if (user == null || string.IsNullOrEmpty(user.UserName)) continue;

            if (!galleries.TryGetValue(user.UserName, out GameObject page) || page == null)
            {
                Debug.LogWarning($"GalleryImagesHandler: no spawned gallery for '{user.UserName}'. Run 'Spawn Missing Galleries' first.");
                continue;
            }

            if (user.Gallery == null) continue;

            var sprites = user.Gallery.SpriteList;
            int cellCount = page.transform.childCount;

            // Update existing cells by index
            for (int i = 0; i < sprites.Count && i < cellCount; i++)
                SetCellSprite(page.transform.GetChild(i), sprites[i]);

            // Gallery got more images: add cells for the new ones at the end
            for (int i = cellCount; i < sprites.Count; i++)
            {
                GameObject cell = Create(galleryCellPrefab, page.transform);
                SetCellSprite(cell.transform, sprites[i]);
            }

            // Gallery got fewer images: never delete cells automatically (they may hold puzzle setup)
            if (cellCount > sprites.Count)
                Debug.LogWarning($"GalleryImagesHandler: '{page.name}' has {cellCount - sprites.Count} more cell(s) than sprites. Extras were left untouched.");
        }

        MarkDirty();
    }

    /// <summary>
    /// Sets the sprite on the cell's child image (the holder image on the root is ignored).
    /// </summary>
    private void SetCellSprite(Transform cell, Sprite sprite)
    {
        Image target = null;

        foreach (Image img in cell.GetComponentsInChildren<Image>(true))
        {
            if (img.transform == cell) continue; // skip the holder
            target = img;
            break;
        }

        if (target == null)
        {
            Debug.LogWarning($"GalleryImagesHandler: no child Image found on cell '{cell.name}'.", cell);
            return;
        }

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            Undo.RecordObject(target, "Update Gallery Image");
            target.sprite = sprite;
            EditorUtility.SetDirty(target);
            return;
        }
#endif
        target.sprite = sprite;
    }
}