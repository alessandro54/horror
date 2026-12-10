using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace NarrativeHorror.Editor
{
    public static class FirstRoomBuilder
    {
        const string Root = "Assets/_Game";
        const string ScenePath = Root + "/Scenes/FirstRoom.unity";
        static Transform Room => GameObject.Find("First room — blockout, dimensions in metres").transform;

        [MenuItem("Horror/Build First Room")]
        public static void Build()
        {
            if (EditorApplication.isPlaying) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (File.Exists(ScenePath))
            {
                EditorSceneManager.OpenScene(ScenePath);
                Validate();
                return;
            }

            Directory.CreateDirectory(Root + "/Scenes");
            Directory.CreateDirectory(Root + "/Materials");
            Directory.CreateDirectory(Root + "/Settings");
            AssetDatabase.Refresh();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var room = new GameObject("First room — blockout, dimensions in metres").transform;
            Material wall = Material("Plaster", new Color(.34f, .37f, .35f));
            Material wood = Material("Dark timber", new Color(.18f, .105f, .065f));
            Material floor = Material("Floorboards", new Color(.25f, .17f, .105f));
            Material trim = Material("Painted trim", new Color(.13f, .17f, .16f));
            Material metal = Material("Iron", new Color(.065f, .075f, .08f), .5f);
            Material fabric = Material("Linen", new Color(.39f, .38f, .32f));
            Material paper = Material("Paper", new Color(.82f, .77f, .61f));
            Material window = Material("Night glass", new Color(.11f, .21f, .3f));
            window.EnableKeyword("_EMISSION"); window.SetColor("_EmissionColor", new Color(.08f, .17f, .27f));
            Material bulb = Material("Warm lamp glass", new Color(.9f, .64f, .3f));
            bulb.EnableKeyword("_EMISSION"); bulb.SetColor("_EmissionColor", new Color(1f, .54f, .2f) * 2f);

            Box("Foundation", new Vector3(0, -.15f, 0), new Vector3(7.4f, .3f, 9.4f), wood);
            for (int i = 0; i < 20; i++)
                Box("Floorboard", new Vector3(-3.325f + i * .35f, .015f, 0), new Vector3(.342f, .03f, 9f), floor);
            Box("West wall", new Vector3(-3.65f, 1.6f, 0), new Vector3(.3f, 3.2f, 9.6f), wall);
            Box("East wall", new Vector3(3.65f, 1.6f, 0), new Vector3(.3f, 3.2f, 9.6f), wall);
            Box("South wall", new Vector3(0, 1.6f, -4.65f), new Vector3(7f, 3.2f, .3f), wall);
            Box("North wall", new Vector3(0, 1.6f, 4.65f), new Vector3(7f, 3.2f, .3f), wall);
            Box("Ceiling", new Vector3(0, 3.35f, 0), new Vector3(7.6f, .3f, 9.6f), wall);
            for (int side = -1; side <= 1; side += 2)
            {
                Box("Skirting", new Vector3(side * 3.47f, .14f, 0), new Vector3(.07f, .24f, 9f), trim);
                Box("Skirting", new Vector3(0, .14f, side * 4.47f), new Vector3(7f, .24f, .07f), trim);
                Box("Ceiling beam", new Vector3(0, 3.06f, side * 2.5f), new Vector3(7f, .28f, .2f), wood);
            }

            // Desk and letter, the first narrative interaction.
            Box("Desk top", new Vector3(-1.75f, .86f, 2.6f), new Vector3(1.65f, .12f, .85f), wood);
            foreach (float x in new[] { -2.43f, -1.07f })
                foreach (float z in new[] { 2.28f, 2.92f })
                    Box("Desk leg", new Vector3(x, .43f, z), new Vector3(.1f, .86f, .1f), wood);
            Box("Desk drawer", new Vector3(-1.75f, .69f, 2.57f), new Vector3(1.35f, .22f, .64f), wood);
            Box("Drawer handle", new Vector3(-1.75f, .69f, 2.23f), new Vector3(.23f, .035f, .04f), metal);
            var letter = Box("Letter — inspect with E", new Vector3(-1.68f, .934f, 2.43f), new Vector3(.3f, .025f, .4f), paper);
            letter.AddComponent<StoryNote>();
            for (int i = 0; i < 6; i++)
                Box("Handwritten line", new Vector3(-1.68f, .948f, 2.3f + i * .04f), new Vector3(i == 5 ? .12f : .23f, .002f, .003f), metal).transform.SetParent(letter.transform, true);
            Box("Chair seat", new Vector3(-2f, .47f, 1.62f), new Vector3(.48f, .09f, .48f), wood);
            Box("Chair back", new Vector3(-2f, .79f, 1.4f), new Vector3(.48f, .62f, .07f), wood);
            foreach (float x in new[] { -2.18f, -1.82f })
                foreach (float z in new[] { 1.44f, 1.8f })
                    Box("Chair leg", new Vector3(x, .23f, z), new Vector3(.055f, .46f, .055f), wood);

            // A simple bed gives the space a familiar human scale.
            Box("Bed frame", new Vector3(-2.55f, .3f, -1.3f), new Vector3(1.25f, .45f, 2.3f), wood);
            Box("Mattress", new Vector3(-2.55f, .62f, -1.3f), new Vector3(1.19f, .2f, 2.2f), fabric);
            Box("Folded blanket", new Vector3(-2.55f, .75f, -1.8f), new Vector3(1.2f, .08f, 1.2f), trim);
            Box("Pillow", new Vector3(-2.55f, .78f, -.48f), new Vector3(.8f, .17f, .4f), paper);

            Box("Door frame", new Vector3(1.85f, 1.25f, 4.37f), new Vector3(1.28f, 2.5f, .19f), trim);
            var door = Box("Locked door — inspect with E", new Vector3(1.85f, 1.15f, 4.24f), new Vector3(1.05f, 2.3f, .12f), wood);
            door.AddComponent<RoomDoor>();
            Box("Upper door panel", new Vector3(1.85f, 1.67f, 4.16f), new Vector3(.8f, .85f, .04f), floor).transform.SetParent(door.transform, true);
            Box("Lower door panel", new Vector3(1.85f, .6f, 4.16f), new Vector3(.8f, .78f, .04f), floor).transform.SetParent(door.transform, true);
            Box("Door handle", new Vector3(1.47f, 1.03f, 4.1f), new Vector3(.16f, .035f, .08f), metal).transform.SetParent(door.transform, true);

            Box("Window surround", new Vector3(3.45f, 1.95f, .2f), new Vector3(.15f, 1.75f, 1.65f), trim);
            Box("Night outside", new Vector3(3.35f, 1.95f, .2f), new Vector3(.025f, 1.5f, 1.4f), window);
            Box("Window crossbar", new Vector3(3.32f, 1.95f, .2f), new Vector3(.08f, .07f, 1.5f), trim);
            Box("Window mullion", new Vector3(3.32f, 1.95f, .2f), new Vector3(.08f, 1.6f, .06f), trim);
            Box("Window sill", new Vector3(3.26f, 1.08f, .2f), new Vector3(.5f, .12f, 1.8f), wood);

            Box("Pendant stem", new Vector3(-1.5f, 2.9f, 2.3f), new Vector3(.045f, .5f, .045f), metal);
            Box("Pendant housing", new Vector3(-1.5f, 2.63f, 2.3f), new Vector3(.38f, .12f, .38f), metal);
            Box("Pendant lens", new Vector3(-1.5f, 2.55f, 2.3f), new Vector3(.28f, .035f, .28f), bulb);
            Lamp("Desk pool of light", new Vector3(-1.5f, 2.43f, 2.3f), new Color(1f, .72f, .43f), 4f, 7f);
            Lamp("Cold window fill", new Vector3(2.7f, 2f, .2f), new Color(.32f, .52f, .8f), 2.4f, 7f);
            Lamp("Soft room bounce", new Vector3(0, 2.6f, -2.4f), new Color(.55f, .63f, .7f), .7f, 7f);

            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.16f, .19f, .23f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(.045f, .065f, .085f);
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = .018f;

            var player = new GameObject("Player — select to tune camera and walking");
            player.transform.position = new Vector3(.3f, .08f, -2.9f);
            player.transform.rotation = Quaternion.Euler(0, -12f, 0);
            var controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f; controller.center = new Vector3(0, .9f, 0);
            controller.radius = .28f; controller.stepOffset = .2f; controller.skinWidth = .035f;
            var cameraObject = new GameObject("Eyes — 1.68 m");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetParent(player.transform, false);
            cameraObject.transform.localPosition = new Vector3(0, 1.68f, 0);
            var camera = cameraObject.AddComponent<Camera>();
            camera.nearClipPlane = .05f; camera.farClipPlane = 60f; camera.fieldOfView = 72f;
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.025f, .04f, .06f);
            cameraObject.AddComponent<AudioListener>();
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            var flashlightObject = new GameObject("Flashlight — F to toggle");
            flashlightObject.transform.SetParent(cameraObject.transform, false);
            flashlightObject.transform.localPosition = new Vector3(.12f, -.13f, .15f);
            var flashlight = flashlightObject.AddComponent<Light>();
            flashlight.type = LightType.Spot; flashlight.range = 14f; flashlight.intensity = 6f;
            flashlight.spotAngle = 66f; flashlight.innerSpotAngle = 38f;
            flashlight.color = new Color(1f, .93f, .8f); flashlight.shadows = LightShadows.Soft;
            var explorer = player.AddComponent<FirstPersonExplorer>();
            explorer.viewCamera = camera; explorer.flashlight = flashlight;
            var hud = new GameObject("HUD — interaction, reading, camera comfort").AddComponent<ExplorerHUD>();
            hud.explorer = explorer;

            var volume = new GameObject("Atmosphere — no motion blur").AddComponent<Volume>();
            volume.isGlobal = true;
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var tonemapping = profile.Add<Tonemapping>(true);
            tonemapping.mode.Override(TonemappingMode.ACES);
            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(.18f); vignette.smoothness.Override(.5f);
            AssetDatabase.CreateAsset(profile, Root + "/Settings/FirstRoomAtmosphere.asset");
            volume.sharedProfile = profile;

            EditorSceneManager.SaveScene(scene, ScenePath);
            CorridorBuilder.Build();
            AssetDatabase.SaveAssets();
            // Preserve any existing build scenes and put this prototype first.
            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>
                { new EditorBuildSettingsScene(ScenePath, true) };
            foreach (var item in EditorBuildSettings.scenes) if (item.path != ScenePath) scenes.Add(item);
            EditorBuildSettings.scenes = scenes.ToArray();
            Selection.activeGameObject = player;
            if (SceneView.lastActiveSceneView != null)
                SceneView.lastActiveSceneView.LookAt(new Vector3(0, 1.4f, 0), Quaternion.Euler(25, -30, 0), 8f);
            Validate();
            Debug.Log("First Room ready. Press Play, then Enter the room. WASD: walk; mouse: look; E: inspect; F: flashlight; Esc: settings.");
        }

        static Material Material(string name, Color color, float metallic = 0f)
        {
            string path = Root + "/Materials/" + name + ".mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name };
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Metallic", metallic); material.SetFloat("_Smoothness", .22f);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        static GameObject Box(string name, Vector3 position, Vector3 scale, Material material)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name; box.transform.SetParent(Room, false);
            box.transform.position = position; box.transform.localScale = scale;
            box.GetComponent<Renderer>().sharedMaterial = material;
            return box;
        }

        static void Lamp(string name, Vector3 position, Color color, float intensity, float range)
        {
            var light = new GameObject(name).AddComponent<Light>();
            light.transform.SetParent(Room, false); light.transform.position = position;
            light.type = LightType.Point; light.color = color; light.intensity = intensity;
            light.range = range;
            light.shadows = name == "Desk pool of light" ? LightShadows.Soft : LightShadows.None;
        }

        [MenuItem("Horror/Finalize Prototype")]
        public static void FinalizePrototype()
        {
            if (EditorApplication.isPlaying) return;
            var note = UnityEngine.Object.FindAnyObjectByType<StoryNote>();
            var door = UnityEngine.Object.FindAnyObjectByType<RoomDoor>();
            foreach (var item in UnityEngine.Object.FindObjectsByType<Transform>())
            {
                if (item.name == "Handwritten line" && note != null) item.SetParent(note.transform, true);
                if ((item.name == "Upper door panel" || item.name == "Lower door panel") && door != null)
                    item.SetParent(door.transform, true);
            }
            foreach (var light in UnityEngine.Object.FindObjectsByType<Light>())
                if (light.name == "Cold window fill" || light.name == "Soft room bounce") light.shadows = LightShadows.None;
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            Validate();
        }

        [MenuItem("Horror/Run Play Mode Smoke Check")]
        public static void SmokeCheck()
        {
            if (!EditorApplication.isPlaying) throw new InvalidOperationException("Enter Play mode first.");
            Validate();
            var explorer = UnityEngine.Object.FindAnyObjectByType<FirstPersonExplorer>();
            var hud = UnityEngine.Object.FindAnyObjectByType<ExplorerHUD>();
            var note = UnityEngine.Object.FindAnyObjectByType<StoryNote>();
            var door = UnityEngine.Object.FindAnyObjectByType<RoomDoor>();
            var controller = explorer.GetComponent<CharacterController>();
            Vector3 initialPosition = explorer.transform.position;
            Quaternion initialRotation = explorer.transform.rotation;
            Quaternion initialLook = explorer.viewCamera.transform.localRotation;
            try
            {
                explorer.SetPaused(true);
                // Check collision with the east wall using the actual controller sweep.
                controller.enabled = false;
                explorer.transform.position = new Vector3(0f, .07f, 0f);
                controller.enabled = true;
                Physics.SyncTransforms();
                controller.Move(Vector3.right * 20f);
                if (explorer.transform.position.x > 3.3f || explorer.transform.position.x < 2f)
                    throw new InvalidOperationException("Controller did not stop at the room wall.");

                // Exercise the same occlusion-aware raycast used by the gameplay HUD.
                Vector3 noteOrigin = new Vector3(-1.68f, 1.68f, 1.2f);
                Vector3 noteAim = new Vector3(-1.68f, .948f, 2.42f);
                Physics.SyncTransforms();
                if (!Physics.Raycast(noteOrigin, (noteAim - noteOrigin).normalized, out var noteHit, hud.reach) ||
                    noteHit.collider.GetComponentInParent<StoryNote>() != note)
                    throw new InvalidOperationException("Note is not reachable through the interaction raycast.");
                note.Interact(hud);
                if (!explorer.Reading || !note.HasBeenRead || (!Application.isBatchMode && Cursor.lockState != CursorLockMode.None))
                    throw new InvalidOperationException("Reading did not open and release the cursor.");
                explorer.SetReading(false);
                if (explorer.Reading) throw new InvalidOperationException("Note did not close.");

                Vector3 doorOrigin = new Vector3(1.85f, 1.68f, 2.7f);
                Vector3 doorAim = new Vector3(1.85f, 1.3f, 4.24f);
                if (!Physics.Raycast(doorOrigin, (doorAim - doorOrigin).normalized, out var doorHit, hud.reach) ||
                    doorHit.collider.GetComponentInParent<RoomDoor>() != door)
                    throw new InvalidOperationException("Door is not reachable through the interaction raycast.");
                door.Interact(hud);
                explorer.SetPaused(false);
                if (explorer.Paused || (!Application.isBatchMode && Cursor.lockState != CursorLockMode.Locked))
                    throw new InvalidOperationException("Resume did not capture the cursor.");
                explorer.SetPaused(true);
                if (!Application.isBatchMode && Cursor.lockState != CursorLockMode.None)
                    throw new InvalidOperationException("Pause did not release the cursor.");
                string result = "PASS: scene wiring, floor, materials, controller wall collision, note raycast, note reading and closing, door raycast and interaction, pause and resume state.";
                result += Application.isBatchMode ? " Cursor capture requires an interactive Game view check." : " Cursor capture and release passed.";
                Directory.CreateDirectory("Logs");
                File.WriteAllText("Logs/FirstRoomSmokeCheck.txt", result);
                Debug.Log("FIRST_ROOM_SMOKE_CHECK_PASSED: " + result);
            }
            finally
            {
                controller.enabled = false;
                explorer.transform.SetPositionAndRotation(initialPosition, initialRotation);
                explorer.viewCamera.transform.localRotation = initialLook;
                controller.enabled = true;
                explorer.SetReading(false);
                explorer.SetPaused(true);
            }
        }

        [MenuItem("Horror/Validate First Room")]
        public static void Validate()
        {
            var explorer = UnityEngine.Object.FindAnyObjectByType<FirstPersonExplorer>();
            var hud = UnityEngine.Object.FindAnyObjectByType<ExplorerHUD>();
            if (explorer == null || hud == null || explorer.viewCamera == null || explorer.flashlight == null)
                throw new InvalidOperationException("Missing player, HUD, camera, or flashlight.");
            if (hud.explorer != explorer || Camera.allCameras.Length != 1)
                throw new InvalidOperationException("HUD reference or camera count is incorrect.");
            if (UnityEngine.Object.FindObjectsByType<StoryNote>().Length != 1 ||
                UnityEngine.Object.FindObjectsByType<RoomDoor>().Length != 1)
                throw new InvalidOperationException("Expected exactly one note and one door.");
            Physics.SyncTransforms();
            if (!Physics.Raycast(explorer.transform.position + Vector3.up * .3f, Vector3.down, 1f))
                throw new InvalidOperationException("Player has no floor underneath.");
            foreach (var renderer in UnityEngine.Object.FindObjectsByType<MeshRenderer>())
                if (renderer.sharedMaterial == null || renderer.sharedMaterial.shader == null || !renderer.sharedMaterial.shader.isSupported)
                    throw new InvalidOperationException("Missing or unsupported material: " + renderer.name);
            Debug.Log("FIRST_ROOM_VALIDATION_PASSED: player, HUD, camera, flashlight, note, door, floor, and materials.");
        }
    }
}
