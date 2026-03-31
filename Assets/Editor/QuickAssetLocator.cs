using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class QuickAssetLocator : EditorWindow
{
    [System.Serializable]
    private class AssetSlot
    {
        public string assetGUID = "";
    }

    private const int SLOT_COUNT = 20;
    private const string PREF_KEY = "QuickAssetLocator_Data";

    private List<AssetSlot> _slots = new List<AssetSlot>();
    private Vector2 _scrollPos;

    [MenuItem("Tools/Quick Asset Locator")]
    public static void OpenWindow()
    {
        var win = GetWindow<QuickAssetLocator>("Quick Asset Locator");
        win.minSize = new Vector2(200, 400);
    }

    private void OnEnable() => LoadData();
    private void OnDisable() => SaveData();

    private void OnGUI()
    {
        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
        GUILayout.Label("Quick Asset Locator", EditorStyles.boldLabel);
        GUILayout.FlexibleSpace();
        if (GUILayout.Button("Clear All", EditorStyles.toolbarButton, GUILayout.Width(70)))
        {
            if (EditorUtility.DisplayDialog("Clear All", "清空所有槽位？", "确认", "取消"))
            {
                foreach (var s in _slots) s.assetGUID = "";
                SaveData();
            }
        }
        EditorGUILayout.EndHorizontal();

        _scrollPos = EditorGUILayout.BeginScrollView(_scrollPos);
        for (int i = 0; i < _slots.Count; i++)
            DrawSlot(i);
        EditorGUILayout.EndScrollView();
    }

    private void DrawSlot(int index)
    {
        var slot = _slots[index];

        Object currentObj = null;
        if (!string.IsNullOrEmpty(slot.assetGUID))
        {
            string path = AssetDatabase.GUIDToAssetPath(slot.assetGUID);
            if (!string.IsNullOrEmpty(path))
                currentObj = AssetDatabase.LoadMainAssetAtPath(path);
        }

        Rect rowRect = EditorGUILayout.BeginHorizontal(GUILayout.Height(22));

        GUILayout.Label($"{index + 1:00}", GUILayout.Width(24));

        EditorGUI.BeginChangeCheck();
        Object newObj = EditorGUILayout.ObjectField(currentObj, typeof(Object), false);
        if (EditorGUI.EndChangeCheck())
        {
            slot.assetGUID = newObj != null
                ? AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(newObj))
                : "";
            SaveData();
        }

        EditorGUILayout.EndHorizontal();

        // 点击行定位
        if (currentObj != null
            && Event.current.type == EventType.MouseDown
            && rowRect.Contains(Event.current.mousePosition))
        {
            EditorGUIUtility.PingObject(currentObj);
            Selection.activeObject = currentObj;
            Event.current.Use();
        }
    }

    private void SaveData()
    {
        EditorPrefs.SetString(PREF_KEY, JsonUtility.ToJson(new SlotListWrapper { slots = _slots }));
    }

    private void LoadData()
    {
        _slots.Clear();
        string json = EditorPrefs.GetString(PREF_KEY, "");
        if (!string.IsNullOrEmpty(json))
        {
            try
            {
                var wrapper = JsonUtility.FromJson<SlotListWrapper>(json);
                if (wrapper?.slots != null) _slots = wrapper.slots;
            }
            catch { }
        }
        while (_slots.Count < SLOT_COUNT)
            _slots.Add(new AssetSlot());
    }

    [System.Serializable]
    private class SlotListWrapper { public List<AssetSlot> slots; }
}