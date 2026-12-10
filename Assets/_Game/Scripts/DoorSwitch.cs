using UnityEngine;

namespace NarrativeHorror
{
    public sealed class DoorSwitch : Inspectable
    {
        public RoomDoor door;
        public Renderer indicator;
        MaterialPropertyBlock properties;

        public override string Prompt => door == null ? "Switch disconnected" :
            door.IsMoving ? "Door moving…" : door.IsOpen ? "E   Press button — close door" : "E   Press button — open door";

        void Awake() { properties = new MaterialPropertyBlock(); }

        void Update()
        {
            if (indicator == null || door == null) return;
            Color color = door.IsMoving ? new Color(1f, .55f, .08f) :
                door.IsOpen ? new Color(.15f, .8f, .4f) : new Color(.8f, .12f, .08f);
            properties.SetColor("_BaseColor", color);
            properties.SetColor("_EmissionColor", color * .6f);
            indicator.SetPropertyBlock(properties);
        }

        public override void Interact(ExplorerHUD hud)
        {
            if (door != null) door.Toggle(hud);
        }
    }
}
