using UnityEngine;
using g3;

namespace f3
{
    // Supplies mouse motion and button state, and keyboard key state.
    public interface IMouseAndKeyboardInputSource
    {
        Vector3 Position { get; }
        Vector2f Delta { get; }
        float WheelDelta { get; }

        bool GetMouseButton(int button);
        bool GetMouseButtonDown(int button);
        bool GetMouseButtonUp(int button);
        bool GetKey(KeyCode key);
        bool GetKeyDown(KeyCode key);
        bool GetKeyUp(KeyCode key);
    }
}
