using UnityEngine;

namespace NarrativeHorror
{
    public sealed class RoomDoor : Inspectable
    {
        public Transform hinge;
        public BoxCollider leafCollider;
        public float openingAngle = -100f;
        public float degreesPerSecond = 90f;

        public bool IsOpen => Mathf.Abs(targetAngle) > 1f;
        public bool IsMoving => Mathf.Abs(currentAngle - targetAngle) > .01f;
        Quaternion closedRotation;
        float currentAngle;
        float targetAngle;
        ExplorerHUD lastHUD;
        readonly Collider[] overlaps = new Collider[32];

        public override string Prompt => hinge == null ? "E   Try the door" :
            IsMoving ? "Door moving…" : IsOpen ? "E   Close the door" : "E   Open the door";

        void Awake()
        {
            if (hinge != null) closedRotation = hinge.localRotation;
        }

        void Update()
        {
            if (hinge == null || !IsMoving) return;
            // Small angular steps also protect against a large frame crossing the player.
            float next = Mathf.MoveTowards(currentAngle, targetAngle, degreesPerSecond * Time.deltaTime);
            int steps = Mathf.Max(1, Mathf.CeilToInt(Mathf.Abs(next - currentAngle) / 2f));
            float start = currentAngle;
            for (int i = 1; i <= steps; i++)
            {
                float angle = Mathf.Lerp(start, next, i / (float)steps);
                if (WouldHitPlayer(angle))
                {
                    targetAngle = currentAngle;
                    if (lastHUD != null) lastHUD.ShowMessage("The door is blocked. Step clear and try again.");
                    return;
                }
                currentAngle = angle;
                hinge.localRotation = closedRotation * Quaternion.Euler(0, currentAngle, 0);
            }
        }

        bool WouldHitPlayer(float angle)
        {
            if (leafCollider == null) return false;
            Vector3 center = hinge.InverseTransformPoint(leafCollider.transform.TransformPoint(leafCollider.center));
            Quaternion rotation = (hinge.parent != null ? hinge.parent.rotation : Quaternion.identity)
                * closedRotation * Quaternion.Euler(0, angle, 0);
            Quaternion leafRotation = Quaternion.Inverse(hinge.rotation) * leafCollider.transform.rotation;
            Vector3 worldCenter = hinge.position + rotation * Vector3.Scale(center, hinge.lossyScale);
            Vector3 halfSize = Vector3.Scale(leafCollider.size, leafCollider.transform.lossyScale) * .5f;
            halfSize = new Vector3(Mathf.Abs(halfSize.x), Mathf.Abs(halfSize.y), Mathf.Abs(halfSize.z)) + Vector3.one * .02f;
            int count = Physics.OverlapBoxNonAlloc(worldCenter, halfSize, overlaps, rotation * leafRotation,
                ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
                if (overlaps[i].GetComponentInParent<FirstPersonExplorer>() != null) return true;
            return count == overlaps.Length; // Stop safely if an unusually crowded scene fills the buffer.
        }

        public override void Interact(ExplorerHUD hud)
        {
            Toggle(hud);
        }

        public void Toggle(ExplorerHUD hud)
        {
            if (hinge == null)
            {
                hud.ShowMessage("Locked. Someone has removed the key.");
                return;
            }
            if (IsMoving) return;
            lastHUD = hud;
            targetAngle = IsOpen ? 0f : openingAngle;
        }
    }
}
