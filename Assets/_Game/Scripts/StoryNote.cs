using UnityEngine;

namespace NarrativeHorror
{
    public sealed class StoryNote : Inspectable
    {
        public string title = "Before you leave";
        [TextArea(5, 12)] public string body = "The room was empty when I locked it.\n\nIf you hear someone on the other side, do not answer.\n\nI left the light on for you.\n\n— M.";
        public bool HasBeenRead { get; private set; }
        public override string Prompt => HasBeenRead ? "E   Read the note again" : "E   Read the note";
        public override void Interact(ExplorerHUD hud)
        {
            HasBeenRead = true;
            hud.ShowNote(title, body);
        }
    }
}
