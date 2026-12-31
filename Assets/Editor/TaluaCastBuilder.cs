using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// EDITOR-ONLY tool. This file must live in a folder named "Editor" (e.g. Assets/Editor/).
// It adds a "Talua" menu at the top of Unity with two commands:
//   1. Build Starter Cast Assets   -> creates the NPC Data + Dialogue assets for Dirk (dock) and Wati (market)
//   2. Place Starter Cast In Scene -> drops them into the scene from your NamedNPC prefab
// Names, schedules and dialogue are placeholders: edit the assets afterwards however you like.
public static class TaluaCastBuilder
{
    private const string NpcFolder = "Assets/Data/NPCs";
    private const string DialogueFolder = "Assets/Data/Dialogue";

    // ------------------------------------------------------------------
    // 1. Build the assets
    // ------------------------------------------------------------------
    [MenuItem("Talua/1. Build Starter Cast Assets")]
    public static void BuildCastAssets()
    {
        EnsureFolder("Assets/Data");
        EnsureFolder(NpcFolder);
        EnsureFolder(DialogueFolder);

        // ---- Dirk: gruff dock worker. Cares about how YOU treat HIM (affinity). ----
        DialogueData dirkNeutral = CreateIfMissing<DialogueData>(DialogueFolder + "/Dirk_Neutral.asset", d => d.nodes = DirkNeutral());
        DialogueData dirkFriendly = CreateIfMissing<DialogueData>(DialogueFolder + "/Dirk_Friendly.asset", d => d.nodes = DirkFriendly());
        DialogueData dirkUnfriendly = CreateIfMissing<DialogueData>(DialogueFolder + "/Dirk_Unfriendly.asset", d => d.nodes = DirkUnfriendly());

        CreateIfMissing<NPCData>(NpcFolder + "/Dirk.asset", n =>
        {
            n.npcId = "dirk";
            n.displayName = "Dirk";
            n.schedule = new List<ScheduleEntry>
            {
                Entry(6,  "dock",   "mending nets"),
                Entry(12, "market", "buying lunch"),
                Entry(13, "dock",   "repairing his boat"),
                Entry(19, "market", "eating supper at a stall"),
                Entry(21, "dock",   "sleeping on his boat"),
            };
            n.dialogue = dirkNeutral;
            n.friendlyDialogue = dirkFriendly;
            n.unfriendlyDialogue = dirkUnfriendly;
        });

        // ---- Wati: shrewd, gossipy market seller. Her opinion follows the town's gossip. ----
        DialogueData watiNeutral = CreateIfMissing<DialogueData>(DialogueFolder + "/Wati_Neutral.asset", d => d.nodes = WatiNeutral());
        DialogueData watiFriendly = CreateIfMissing<DialogueData>(DialogueFolder + "/Wati_Friendly.asset", d => d.nodes = WatiFriendly());
        DialogueData watiUnfriendly = CreateIfMissing<DialogueData>(DialogueFolder + "/Wati_Unfriendly.asset", d => d.nodes = WatiUnfriendly());

        CreateIfMissing<NPCData>(NpcFolder + "/Wati.asset", n =>
        {
            n.npcId = "wati";
            n.displayName = "Wati";
            n.schedule = new List<ScheduleEntry>
            {
                Entry(5,  "dock",   "buying the morning catch"),
                Entry(7,  "market", "selling at her stall"),
                Entry(16, "dock",   "buying the afternoon catch"),
                Entry(17, "market", "packing up her stall"),
            };
            n.dialogue = watiNeutral;
            n.friendlyDialogue = watiFriendly;
            n.unfriendlyDialogue = watiUnfriendly;
        });

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Talua: starter cast assets ready in Assets/Data/NPCs and Assets/Data/Dialogue.");
    }

    // ------------------------------------------------------------------
    // 2. Place them in the scene
    // ------------------------------------------------------------------
    [MenuItem("Talua/2. Place Starter Cast In Scene")]
    public static void PlaceCastInScene()
    {
        GameObject prefab = FindPrefab("NamedNPC");
        if (prefab == null)
        {
            Debug.LogError("Talua: couldn't find a prefab named 'NamedNPC' in the project.");
            return;
        }

        PlaceNpc(prefab, NpcFolder + "/Dirk.asset", "dock", new Vector3(-1.5f, 0f, 0f));
        PlaceNpc(prefab, NpcFolder + "/Wati.asset", "market", new Vector3(1.5f, 0f, 0f));
    }

    private static void PlaceNpc(GameObject prefab, string dataPath, string locationId, Vector3 offset)
    {
        NPCData data = AssetDatabase.LoadAssetAtPath<NPCData>(dataPath);
        if (data == null)
        {
            Debug.LogError("Talua: missing " + dataPath + ". Run 'Talua > 1. Build Starter Cast Assets' first.");
            return;
        }

        // Don't place a second copy if this NPC is already in the scene.
        foreach (NPCScheduleRunner existing in Object.FindObjectsByType<NPCScheduleRunner>())
        {
            SerializedObject existingSo = new SerializedObject(existing);
            if (existingSo.FindProperty("data").objectReferenceValue == data)
            {
                Debug.Log("Talua: " + data.displayName + " is already in the scene, skipping.");
                return;
            }
        }

        Transform point = FindLocationPoint(locationId);
        if (point == null)
        {
            Debug.LogError("Talua: no LocationPoint with id '" + locationId + "' in the scene, so " + data.displayName + " wasn't placed.");
            return;
        }

        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        Undo.RegisterCreatedObjectUndo(instance, "Place " + data.displayName);
        instance.name = data.displayName;
        instance.transform.position = point.position + offset;

        NPCScheduleRunner runner = instance.GetComponentInChildren<NPCScheduleRunner>();
        if (runner == null)
        {
            Debug.LogError("Talua: the NamedNPC prefab has no NPCScheduleRunner component.");
            return;
        }

        // 'data' is a private field, so we set it through Unity's serialization system (same as dragging it in the Inspector).
        SerializedObject so = new SerializedObject(runner);
        so.FindProperty("data").objectReferenceValue = data;
        so.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(instance.scene);
        Debug.Log("Talua: placed " + data.displayName + " at '" + locationId + "'.");
    }

    // ------------------------------------------------------------------
    // Dialogue content
    // Choice format: Pick(text, nextNode, townReputationChange, affinityChange)   (nextNode -1 = end)
    // Default thresholds: friendly at +20, unfriendly at -20 (affinity + town reputation).
    // ------------------------------------------------------------------

    private static List<DialogueNode> DirkNeutral()
    {
        return new List<DialogueNode>
        {
            Line("Mind the nets. You planning to stand there, or are you here to help?", -1,
                Pick("I can lend a hand.", 1, 2, 10),
                Pick("Just looking around.", 2, 0, 0),
                Pick("Nets? Looks like a pile of rope.", 3, 0, -12)),
            Line("Hm. Hold this end and don't tangle it. ...Not bad. Come by when the tide's turning, I may have more work.", -1),
            Line("Looking's free. Staying out of my way is better.", -1),
            Line("That 'rope' feeds half this dock. Move along.", -1),
        };
    }

    private static List<DialogueNode> DirkFriendly()
    {
        return new List<DialogueNode>
        {
            Line("Oi, there you are. Tide's good today. Care to hold the line?", -1,
                Pick("Always.", 1, 3, 5),
                Pick("Maybe later, I'm heading to the market.", 2, 0, 0)),
            Line("Good. Folks tell me you've been treating people right. Keep it up, and this dock's yours as much as anyone's.", -1),
            Line("Fair enough. Tell Wati I'll take two of whatever she's selling.", -1),
        };
    }

    private static List<DialogueNode> DirkUnfriendly()
    {
        return new List<DialogueNode>
        {
            Line("I've heard what you've been up to. Not a good look around here.", -1,
                Pick("I'm sorry. I'll do better.", 1, 3, 8),
                Pick("People talk too much.", 2, -3, -8),
                Pick("(Leave.)", -1, 0, 0)),
            Line("Words are cheap. Show me with work, not talk.", -1),
            Line("Then maybe they're right about you. Go on, we're done.", -1),
        };
    }

    private static List<DialogueNode> WatiNeutral()
    {
        return new List<DialogueNode>
        {
            Line("Fresh catch, fresh gossip! Which are you after?", -1,
                Pick("What's the gossip?", 1, 1, 5),
                Pick("Just browsing.", 2, 0, 0),
                Pick("I heard your prices are a rip-off.", 3, -6, -10)),
            Line("Dirk pretends he hates visitors, but he never stops talking about them. Don't tell him I said so. Now, buying anything?", -1),
            Line("Browse as long as you like. Just don't poke the fish.", -1),
            Line("Rip-off? Say that again and by sundown the whole harbor will know your name. And not kindly.", -1),
        };
    }

    private static List<DialogueNode> WatiFriendly()
    {
        return new List<DialogueNode>
        {
            Line("There you are! Half the market's been saying nice things about you.", -1,
                Pick("That's kind of them.", 1, 3, 4),
                Pick("Do they pay you to say that?", 2, 0, 3)),
            Line("Kind has nothing to do with it. Word travels, and yours is good. Here, take a little something for the road.", -1),
            Line("Ha! Cheeky. Only the fish pay me. Come back anytime.", -1),
        };
    }

    private static List<DialogueNode> WatiUnfriendly()
    {
        return new List<DialogueNode>
        {
            Line("Oh. You. Everyone's heard about you. Buying, or just here to cause trouble?", -1,
                Pick("I want to make things right.", 1, 4, 8),
                Pick("Trouble is more fun.", 2, -4, -8)),
            Line("Then start by being decent to the people around here. My prices won't change, but my mood might.", -1),
            Line("Out. Now. Before I tell my customers what I think of you.", -1),
        };
    }

    // ------------------------------------------------------------------
    // Small helpers
    // ------------------------------------------------------------------

    private static ScheduleEntry Entry(int hour, string locationId, string activity)
    {
        return new ScheduleEntry { startHour = hour, locationId = locationId, activity = activity };
    }

    private static DialogueNode Line(string text, int nextNode, params DialogueChoice[] choices)
    {
        return new DialogueNode { text = text, nextNode = nextNode, choices = new List<DialogueChoice>(choices) };
    }

    private static DialogueChoice Pick(string text, int nextNode, int townChange, int affinityChange)
    {
        return new DialogueChoice
        {
            text = text,
            nextNode = nextNode,
            townReputationChange = townChange,
            affinityChange = affinityChange
        };
    }

    // Creates an asset only if one isn't already at that path, so re-running never wipes your edits.
    private static T CreateIfMissing<T>(string path, System.Action<T> fill) where T : ScriptableObject
    {
        T existing = AssetDatabase.LoadAssetAtPath<T>(path);
        if (existing != null)
        {
            Debug.Log("Talua: skipped (already exists): " + path);
            return existing;
        }

        T asset = ScriptableObject.CreateInstance<T>();
        fill(asset);
        AssetDatabase.CreateAsset(asset, path);
        return asset;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
        string folderName = System.IO.Path.GetFileName(path);
        AssetDatabase.CreateFolder(parent, folderName);
    }

    private static GameObject FindPrefab(string prefabName)
    {
        foreach (string guid in AssetDatabase.FindAssets(prefabName + " t:Prefab"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            string fileName = System.IO.Path.GetFileNameWithoutExtension(path);
            if (string.Equals(fileName, prefabName, System.StringComparison.OrdinalIgnoreCase))
                return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }
        return null;
    }

    // LocationPoints only register themselves while the game runs, so in the editor we read their id directly.
    private static Transform FindLocationPoint(string locationId)
    {
        foreach (LocationPoint point in Object.FindObjectsByType<LocationPoint>())
        {
            SerializedObject so = new SerializedObject(point);
            if (so.FindProperty("locationId").stringValue == locationId)
                return point.transform;
        }
        return null;
    }
}
