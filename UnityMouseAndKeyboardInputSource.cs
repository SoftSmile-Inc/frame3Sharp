using UnityEngine;
using g3;

namespace f3
{
    public sealed class UnityMouseAndKeyboardInputSource : IMouseAndKeyboardInputSource
    {
        public Vector3 Position { get { return Input.mousePosition; } }
        public Vector2f Delta
        {
            get { return new Vector2f(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")); }
        }
        public float WheelDelta { get { return Input.GetAxis("Mouse ScrollWheel"); } }

        public bool GetMouseButton(int button) { return Input.GetMouseButton(button); }
        public bool GetMouseButtonDown(int button) { return Input.GetMouseButtonDown(button); }
        public bool GetMouseButtonUp(int button) { return Input.GetMouseButtonUp(button); }
        public bool GetKey(KeyCode key) { return Input.GetKey(key); }
        public bool GetKeyDown(KeyCode key) { return Input.GetKeyDown(key); }
        public bool GetKeyUp(KeyCode key) { return Input.GetKeyUp(key); }
    }
}
