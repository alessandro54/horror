using UnityEngine;
using UnityEngine.InputSystem;

namespace NarrativeHorror
{
    public sealed class ExplorerHUD : MonoBehaviour
    {
        public FirstPersonExplorer explorer;
        public float reach = 2.3f;
        Inspectable target;
        string noteTitle;
        string noteBody;
        string message;
        float messageUntil;
        GUIStyle heading, copy, small, prompt, button, toggle, paperHeading, paperCopy;
        Texture2D pixel;

        void Update()
        {
            target = null;
            var keyboard = Keyboard.current;
            if (explorer.Reading)
            {
                if (keyboard != null && keyboard.eKey.wasPressedThisFrame) explorer.SetReading(false);
                return;
            }
            if (!explorer.Captured) return;
            // Raycast against every solid object so walls correctly occlude interactions.
            var camera = explorer.viewCamera.transform;
            if (Physics.Raycast(camera.position, camera.forward, out var hit, reach, ~0, QueryTriggerInteraction.Ignore))
                target = hit.collider.GetComponentInParent<Inspectable>();
            if (target != null && keyboard != null && keyboard.eKey.wasPressedThisFrame) target.Interact(this);
        }

        public void ShowNote(string title, string body)
        {
            noteTitle = title;
            noteBody = body;
            explorer.SetReading(true);
        }

        public void ShowMessage(string text) { message = text; messageUntil = Time.unscaledTime + 4f; }

        void PrepareStyles()
        {
            if (pixel != null) return;
            pixel = new Texture2D(1, 1);
            pixel.SetPixel(0, 0, Color.white); pixel.Apply();
            heading = new GUIStyle(GUI.skin.label) { fontSize = 38, fontStyle = FontStyle.Bold, wordWrap = true };
            copy = new GUIStyle(GUI.skin.label) { fontSize = 20, wordWrap = true };
            small = new GUIStyle(copy) { fontSize = 16 };
            prompt = new GUIStyle(copy) { alignment = TextAnchor.MiddleCenter };
            button = new GUIStyle(GUI.skin.button) { fontSize = 20 };
            toggle = new GUIStyle(GUI.skin.toggle) { fontSize = 20 };
            paperHeading = new GUIStyle(heading) { normal = { textColor = new Color(.16f, .15f, .13f) } };
            paperCopy = new GUIStyle(copy) { fontSize = 24, normal = { textColor = new Color(.22f, .2f, .17f) } };
        }

        void Fill(Rect rect, Color color)
        {
            Color previous = GUI.color; GUI.color = color;
            GUI.DrawTexture(rect, pixel); GUI.color = previous;
        }

        void OnGUI()
        {
            PrepareStyles();
            float scale = Mathf.Max(.5f, Screen.height / 900f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
            float width = Screen.width / scale;
            float height = Screen.height / scale;

            if (explorer.Paused)
            {
                Fill(new Rect(0, 0, width, height), new Color(.025f, .035f, .045f, .94f));
                float x = (width - 560) / 2f;
                GUI.Label(new Rect(x, 125, 560, 30), "NARRATIVE HORROR  /  FIRST ROOM", small);
                GUI.Label(new Rect(x, 175, 560, 65), "A light left on.", heading);
                GUI.Label(new Rect(x, 250, 560, 75), "Read the note. Press the button beside the door.\nFollow the corridor into the next room.", copy);
                if (GUI.Button(new Rect(x, 345, 560, 52), "Enter the room", button)) explorer.SetPaused(false);
                GUI.Label(new Rect(x, 430, 560, 30), "CAMERA COMFORT", small);
                GUI.Label(new Rect(x, 475, 560, 30), "Mouse sensitivity   " + explorer.mouseSensitivity.ToString("F2"), copy);
                explorer.mouseSensitivity = GUI.HorizontalSlider(new Rect(x, 515, 560, 25), explorer.mouseSensitivity, .02f, .3f);
                GUI.Label(new Rect(x, 550, 560, 30), "Field of view   " + Mathf.RoundToInt(explorer.fieldOfView) + "°", copy);
                explorer.fieldOfView = GUI.HorizontalSlider(new Rect(x, 590, 560, 25), explorer.fieldOfView, 55f, 95f);
                explorer.headBob = GUI.Toggle(new Rect(x, 635, 270, 32), explorer.headBob, "  Subtle head bob", toggle);
                explorer.invertY = GUI.Toggle(new Rect(x + 300, 635, 260, 32), explorer.invertY, "  Invert vertical look", toggle);
                GUI.Label(new Rect(x, 715, 560, 80), "WASD / arrows  Walk     Mouse  Look     E  Inspect\nF  Flashlight     Shift  Walk slowly     Esc  Pause / close", small);
            }
            else if (explorer.Reading)
            {
                Fill(new Rect(0, 0, width, height), new Color(.01f, .015f, .02f, .8f));
                float x = (width - 630) / 2f;
                Fill(new Rect(x, 140, 630, 600), new Color(.89f, .86f, .76f));
                GUI.Label(new Rect(x + 45, 190, 540, 100), noteTitle, paperHeading);
                GUI.Label(new Rect(x + 45, 300, 540, 350), noteBody, paperCopy);
                if (GUI.Button(new Rect(x + 45, 665, 540, 42), "Put down   [E / Esc]", button)) explorer.SetReading(false);
            }
            else
            {
                Fill(new Rect(width / 2f - 2, height / 2f - 2, 4, 4), new Color(1, 1, 1, .65f));
                if (target != null)
                {
                    Fill(new Rect(width / 2 - 200, height * .72f, 400, 48), new Color(.02f, .03f, .04f, .8f));
                    GUI.Label(new Rect(width / 2 - 200, height * .72f, 400, 48), target.Prompt, prompt);
                }
                if (Time.unscaledTime < messageUntil)
                    GUI.Label(new Rect(width / 2 - 350, height * .83f, 700, 60), message, prompt);
                GUI.Label(new Rect(32, height - 45, width - 64, 30), "E  Inspect     F  Flashlight     Esc  Camera settings", small);
            }
        }

        void OnDestroy() { if (pixel != null) Destroy(pixel); }
    }
}
