using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class StallPlacer
{
    [MenuItem("Tools/Diario/Criar as outras barracas a partir da selecionada")]
    public static void Place()
    {
        var template = Selection.activeGameObject;
        var stall = template != null ? template.GetComponent<Stall>() : null;
        if (stall == null)
        {
            EditorUtility.DisplayDialog("Barracas",
                "Selecione na Hierarchy a barraca pronta (com o script Stall) e rode de novo.", "OK");
            return;
        }

        var templateData = new SerializedObject(stall).FindProperty("data").objectReferenceValue;
        var guids = AssetDatabase.FindAssets("t:StallData", new[] { "Assets/Data/Barracas" });
        var created = new List<Object>();
        int i = 0;
        const float spacing = 2.5f;

        foreach (var guid in guids)
        {
            var data = AssetDatabase.LoadAssetAtPath<StallData>(AssetDatabase.GUIDToAssetPath(guid));
            if (data == null || data == templateData) continue;

            string id = data.name.Replace("Barraca_", "");
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Barracas/" + id + ".png");

            var go = Object.Instantiate(template, template.transform.parent);
            go.name = "Barraca_" + id;
            go.transform.position = template.transform.position +
                new Vector3((i % 6 + 1) * spacing, -(i / 6) * spacing, 0f);

            var sr = go.GetComponent<SpriteRenderer>();
            if (sr != null && sprite != null) sr.sprite = sprite;

            var so = new SerializedObject(go.GetComponent<Stall>());
            so.FindProperty("data").objectReferenceValue = data;
            so.ApplyModifiedProperties();

            Undo.RegisterCreatedObjectUndo(go, "Criar barraca");
            created.Add(go);
            i++;
        }

        EditorSceneManager.MarkSceneDirty(template.scene);
        Selection.objects = created.ToArray();
        Debug.Log("[Barracas] " + created.Count + " barracas criadas.");
    }
}