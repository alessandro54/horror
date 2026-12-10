using UnityEngine;

namespace NarrativeHorror
{
    public abstract class Inspectable : MonoBehaviour
    {
        public abstract string Prompt { get; }
        public abstract void Interact(ExplorerHUD hud);
    }
}
