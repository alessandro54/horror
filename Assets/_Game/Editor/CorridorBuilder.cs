using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NarrativeHorror.Editor
{
    public static class CorridorBuilder
    {
        const string ExtensionName = "Corridor and second room";
        const string ScenePath = "Assets/_Game/Scenes/FirstRoom.unity";

        [MenuItem("Horror/Add Corridor and Second Room")]
        public static void Build()
        {
            if (EditorApplication.isPlaying)
                throw new InvalidOperationException("Stop Play mode before adding the corridor.");
            if (EditorSceneManager.GetActiveScene().path != ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                EditorSceneManager.OpenScene(ScenePath);
            }
            if (GameObject.Find(ExtensionName) != null) { Validate(); return; }
            var firstRoom = GameObject.Find("First room — blockout, dimensions in metres");
            var door = UnityEngine.Object.FindAnyObjectByType<RoomDoor>();
            if (firstRoom == null || door == null) throw new InvalidOperationException("Build First Room first.");

            Undo.IncrementCurrentGroup();
            int undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Add corridor and second room");
            Undo.RegisterFullObjectHierarchyUndo(firstRoom, "Open the north wall");
            var extension = new GameObject(ExtensionName);
            Undo.RegisterCreatedObjectUndo(extension, "Create corridor and room");
            Material plaster = Load("Plaster"), wood = Load("Dark timber"), floor = Load("Floorboards");
            Material trim = Load("Painted trim"), metal = Load("Iron"), fabric = Load("Linen");
            Material lamp = Load("Warm lamp glass");

            // Remove the solid wall and frame, then rebuild them around a real opening.
            foreach (Transform child in firstRoom.transform.GetComponentsInChildren<Transform>())
            {
                if (child == null) continue;
                if (child.name == "North wall" || child.name == "Door frame" ||
                    (child.name == "Skirting" && child.position.z > 4f))
                    Undo.DestroyObjectImmediate(child.gameObject);
            }
            Box(firstRoom.transform, "North wall — left of doorway", new Vector3(-1.2f, 1.6f, 4.65f), new Vector3(4.6f, 3.2f, .3f), plaster);
            Box(firstRoom.transform, "North wall — right of doorway", new Vector3(3.05f, 1.6f, 4.65f), new Vector3(.9f, 3.2f, .3f), plaster);
            Box(firstRoom.transform, "Doorway lintel", new Vector3(1.85f, 2.8f, 4.65f), new Vector3(1.5f, .8f, .3f), plaster);
            Box(firstRoom.transform, "Door jamb left", new Vector3(1.14f, 1.2f, 4.65f), new Vector3(.08f, 2.4f, .34f), trim);
            Box(firstRoom.transform, "Door jamb right", new Vector3(2.56f, 1.2f, 4.65f), new Vector3(.08f, 2.4f, .34f), trim);
            Box(firstRoom.transform, "Door frame header", new Vector3(1.85f, 2.44f, 4.65f), new Vector3(1.5f, .08f, .34f), trim);

            // Preserve the original leaf, its material, and decorations.
            foreach (var item in firstRoom.GetComponentsInChildren<Transform>())
                if (item.name == "Upper door panel" || item.name == "Lower door panel") item.SetParent(door.transform, true);
            door.transform.localScale = new Vector3(1.3f, 2.3f, .12f);
            door.transform.position = new Vector3(1.85f, 1.15f, 4.56f);
            door.name = "Connecting door — E or wall button";
            var hinge = new GameObject("Door hinge — opens into corridor").transform;
            hinge.SetParent(firstRoom.transform, false); hinge.position = new Vector3(1.2f, 0, 4.56f);
            door.transform.SetParent(hinge, true);
            door.hinge = hinge; door.leafCollider = door.GetComponent<BoxCollider>();
            door.openingAngle = -100f; door.degreesPerSecond = 90f;

            Switch(firstRoom.transform, door, metal, new Vector3(2.95f, 1.35f, 4.45f), false);
            Switch(extension.transform, door, metal, new Vector3(2.95f, 1.35f, 4.85f), true);

            Transform root = extension.transform;
            // An eight-metre passage, wide enough to pass the open door comfortably.
            Box(root, "Corridor floor", new Vector3(1.85f, -.1f, 8.5f), new Vector3(2.4f, .26f, 8f), floor);
            Box(root, "Corridor west wall", new Vector3(.5f, 1.6f, 8.65f), new Vector3(.3f, 3.2f, 8.3f), plaster);
            Box(root, "Corridor east wall", new Vector3(3.2f, 1.6f, 8.65f), new Vector3(.3f, 3.2f, 8.3f), plaster);
            Box(root, "Corridor ceiling", new Vector3(1.85f, 3.25f, 8.5f), new Vector3(3f, .1f, 8f), plaster);
            Box(root, "Corridor west skirting", new Vector3(.68f, .14f, 8.5f), new Vector3(.06f, .22f, 8f), trim);
            Box(root, "Corridor east skirting", new Vector3(3.02f, .14f, 8.5f), new Vector3(.06f, .22f, 8f), trim);
            foreach (float z in new[] { 6.2f, 9.8f })
            {
                Box(root, "Hall light housing", new Vector3(1.85f, 3.08f, z), new Vector3(.5f, .12f, .3f), metal);
                Box(root, "Hall light lens", new Vector3(1.85f, 3f, z), new Vector3(.38f, .04f, .22f), lamp);
                Light(root, "Hall light", new Vector3(1.85f, 2.8f, z), new Color(.72f, .8f, .88f), 2.8f, 5.3f);
            }

            // The next room is already loaded. Walking through the passage is the transition.
            Box(root, "Second room floor", new Vector3(1.85f, -.1f, 16f), new Vector3(7f, .26f, 7f), floor);
            Box(root, "Second room west wall", new Vector3(-1.8f, 1.6f, 16f), new Vector3(.3f, 3.2f, 7.6f), plaster);
            Box(root, "Second room east wall", new Vector3(5.5f, 1.6f, 16f), new Vector3(.3f, 3.2f, 7.6f), plaster);
            Box(root, "Second room north wall", new Vector3(1.85f, 1.6f, 19.65f), new Vector3(7f, 3.2f, .3f), plaster);
            Box(root, "Second room entrance left", new Vector3(-.5f, 1.6f, 12.65f), new Vector3(2.3f, 3.2f, .3f), plaster);
            Box(root, "Second room entrance right", new Vector3(4.2f, 1.6f, 12.65f), new Vector3(2.3f, 3.2f, .3f), plaster);
            Box(root, "Second room entrance lintel", new Vector3(1.85f, 2.95f, 12.65f), new Vector3(2.4f, .5f, .3f), plaster);
            Box(root, "Second room ceiling", new Vector3(1.85f, 3.25f, 16f), new Vector3(7.6f, .1f, 7.6f), plaster);
            Box(root, "Bench seat", new Vector3(-.85f, .52f, 15.5f), new Vector3(.6f, .13f, 2.3f), wood);
            Box(root, "Bench back", new Vector3(-1.12f, .88f, 15.5f), new Vector3(.1f, .65f, 2.3f), trim);
            foreach (float z in new[] { 14.6f, 16.4f })
                Box(root, "Bench support", new Vector3(-.85f, .25f, z), new Vector3(.5f, .5f, .13f), metal);
            Box(root, "Storage cabinet", new Vector3(1.85f, .9f, 18.8f), new Vector3(2.4f, 1.8f, .65f), trim);
            Box(root, "Cabinet left door", new Vector3(1.24f, .95f, 18.45f), new Vector3(1.12f, 1.6f, .06f), wood);
            Box(root, "Cabinet right door", new Vector3(2.46f, .95f, 18.45f), new Vector3(1.12f, 1.6f, .06f), wood);
            foreach (float x in new[] { 1.7f, 2f })
                Box(root, "Cabinet handle", new Vector3(x, .95f, 18.38f), new Vector3(.035f, .23f, .06f), metal);
            Box(root, "Covered storage crate", new Vector3(4.4f, .5f, 17.5f), new Vector3(1.25f, 1f, 1.1f), wood);
            Box(root, "Dust sheet", new Vector3(4.4f, 1.03f, 17.5f), new Vector3(1.3f, .06f, 1.15f), fabric);
            Light(root, "Second room cold light", new Vector3(1.85f, 2.85f, 16.3f), new Color(.52f, .7f, .82f), 4f, 8f);
            Light(root, "Cabinet warm fill", new Vector3(3.8f, 2.2f, 18.2f), new Color(1f, .62f, .32f), 1.5f, 5f);

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            Undo.CollapseUndoOperations(undoGroup);
            Validate();
            Selection.activeGameObject = extension;
            Debug.Log("CORRIDOR_READY: Press Play, look at the button beside the door and press E, then walk down the corridor.");
        }

        static Material Load(string name)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Game/Materials/" + name + ".mat");
            if (material == null) throw new InvalidOperationException("Missing material: " + name);
            return material;
        }

        static GameObject Box(Transform parent, string name, Vector3 position, Vector3 size, Material material)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name; box.transform.SetParent(parent, false);
            box.transform.position = position; box.transform.localScale = size;
            box.GetComponent<Renderer>().sharedMaterial = material;
            return box;
        }

        static void Light(Transform parent, string name, Vector3 position, Color color, float intensity, float range)
        {
            var light = new GameObject(name).AddComponent<Light>();
            light.transform.SetParent(parent, false); light.transform.position = position;
            light.type = LightType.Point; light.color = color; light.intensity = intensity;
            light.range = range; light.shadows = LightShadows.None;
        }

        static void Switch(Transform parent, RoomDoor door, Material metal, Vector3 position, bool reverse)
        {
            var plate = Box(parent, reverse ? "Door button — corridor side" : "Door button — bedroom side",
                position, new Vector3(.26f, .38f, .06f), metal);
            var button = Box(parent, "Illuminated door button", position + Vector3.forward * (reverse ? .05f : -.05f),
                new Vector3(.13f, .13f, .055f), Load("Warm lamp glass"));
            button.transform.SetParent(plate.transform, true);
            var script = plate.AddComponent<DoorSwitch>();
            script.door = door; script.indicator = button.GetComponent<Renderer>();
        }

        [MenuItem("Horror/Validate Corridor")]
        public static void Validate()
        {
            FirstRoomBuilder.Validate();
            var door = UnityEngine.Object.FindAnyObjectByType<RoomDoor>();
            var switches = UnityEngine.Object.FindObjectsByType<DoorSwitch>();
            if (GameObject.Find(ExtensionName) == null || door.hinge == null || door.leafCollider == null || switches.Length != 2)
                throw new InvalidOperationException("Corridor, hinge, door collider, or two switches are missing.");
            foreach (var button in switches)
                if (button.door != door || button.indicator == null)
                    throw new InvalidOperationException("Door button wiring is incomplete.");
            Physics.SyncTransforms();
            foreach (float z in new[] { 4.4f, 4.6f, 8f, 12.4f, 12.6f, 16f })
                if (!Physics.Raycast(new Vector3(1.85f, .4f, z), Vector3.down, 1f))
                    throw new InvalidOperationException("Missing floor on the route at z=" + z);
            Debug.Log("CORRIDOR_VALIDATION_PASSED: two connected rooms, continuous floor, door hinge, leaf collider, and two wired buttons.");
        }

        [MenuItem("Horror/Test Corridor in Play Mode")]
        public static void TestInPlayMode()
        {
            if (!EditorApplication.isPlaying || EditorApplication.isPaused)
                throw new InvalidOperationException("Enter Play mode and unpause the Editor before testing.");
            Validate();
            var player = UnityEngine.Object.FindAnyObjectByType<FirstPersonExplorer>();
            var controller = player.GetComponent<CharacterController>();
            var hud = UnityEngine.Object.FindAnyObjectByType<ExplorerHUD>();
            var door = UnityEngine.Object.FindAnyObjectByType<RoomDoor>();
            var switches = UnityEngine.Object.FindObjectsByType<DoorSwitch>();
            Vector3 original = player.transform.position;
            bool wasPaused = player.Paused;
            player.SetReading(false); player.SetPaused(true);
            controller.enabled = false; player.transform.position = new Vector3(1.85f, .07f, 3f); controller.enabled = true;
            Physics.SyncTransforms();
            // Ensure the physical button can be found using the gameplay raycast.
            if (!Physics.Raycast(new Vector3(2.95f, 1.68f, 3f), new Vector3(0, -.33f, 1.4f).normalized,
                out var hit, hud.reach) || hit.collider.GetComponentInParent<DoorSwitch>() == null)
                throw new InvalidOperationException("Bedroom button is blocked by another collider.");
            if (!door.IsOpen) switches[0].Interact(hud);
            double started = EditorApplication.timeSinceStartup;
            int stage = 0;
            EditorApplication.CallbackFunction tick = null;
            tick = () =>
            {
                try
                {
                    if (!EditorApplication.isPlaying) throw new InvalidOperationException("Play mode ended before the test finished.");
                    if (EditorApplication.timeSinceStartup - started > 10)
                        throw new TimeoutException("Door did not complete its animation.");
                    if (door.IsMoving) return;
                    Physics.SyncTransforms();
                    if (stage == 0)
                    {
                        if (!door.IsOpen) throw new InvalidOperationException("Button did not open the door.");
                        for (int i = 0; i < 125; i++) controller.Move(Vector3.forward * .1f);
                        if (player.transform.position.z < 14f) throw new InvalidOperationException("The route to the second room is blocked.");
                        for (int i = 0; i < 125; i++) controller.Move(Vector3.back * .1f);
                        if (player.transform.position.z > 4.2f) throw new InvalidOperationException("The return route is blocked.");
                        door.Toggle(hud); stage = 1; return;
                    }
                    if (door.IsOpen) throw new InvalidOperationException("Door did not close.");
                    if (!Physics.Raycast(new Vector3(1.85f, 1.2f, 3f), Vector3.forward, out var closedHit, 2f) ||
                        closedHit.collider.GetComponentInParent<RoomDoor>() != door)
                        throw new InvalidOperationException("The closed door does not block the opening.");
                    const string result = "PASS: floor continuity, switch wiring and raycast, opening animation, character-controller traversal to second room and back, closing animation, and closed-door collision.";
                    Directory.CreateDirectory("Logs"); File.WriteAllText("Logs/CorridorSmokeCheck.txt", result);
                    Debug.Log("CORRIDOR_PLAY_CHECK_PASSED: " + result);
                    Finish();
                }
                catch (Exception e) { Debug.LogException(e); Finish(); }
            };
            void Finish()
            {
                EditorApplication.update -= tick;
                if (player == null || controller == null) return;
                controller.enabled = false; player.transform.position = original; controller.enabled = true;
                player.SetPaused(wasPaused);
            }
            EditorApplication.update += tick;
        }
    }
}
