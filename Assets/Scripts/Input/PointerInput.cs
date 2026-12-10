using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Jackstone
{
    public class PointerInput : MonoBehaviour
    {
        [SerializeField] private Camera cam;
        [SerializeField] private BallController ball;
        [SerializeField] private StoneSelector stones;
        [SerializeField] private float swipePixels = 110f;
        [SerializeField] private float tapPixels = 26f;
        [SerializeField] private float dragPixels = 10f;
        [SerializeField] private float maxTapSeconds = 0.5f;

        private bool tracking;
        private Vector2 startPosition;
        private float startTime;
        private bool fired;
        private bool consumed;

        private void Update()
        {
            Pointer pointer = Pointer.current;

            if (pointer == null)
            {
                return;
            }

            Vector2 position = pointer.position.ReadValue();
            bool pressed = pointer.press.isPressed;

            if (pressed && !tracking)
            {
                Begin(position);
            }
            else if (pressed)
            {
                Track(position);
            }
            else if (!pressed && tracking)
            {
                Release(position);
            }
        }

        private void Begin(Vector2 position)
        {
            tracking = true;
            startPosition = position;
            startTime = Time.time;
            fired = false;
            consumed = false;

            GameManager game = GameManager.Instance;

            if (game == null || game.State == GameState.Menu || game.State == GameState.Result || game.State == GameState.GameComplete)
            {
                consumed = true;
                return;
            }

            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                consumed = true;
                return;
            }

            if (!game.CanGrab)
            {
                return;
            }

            if (stones != null && stones.TryGrabAt(position))
            {
                consumed = true;
                return;
            }

            game.TryCatch();
            consumed = true;
        }

        private void Track(Vector2 position)
        {
            if (fired)
            {
                return;
            }

            Vector2 delta = position - startPosition;
            GameManager game = GameManager.Instance;

            if (consumed)
            {
                if (game != null && game.CanGrab && delta.magnitude > dragPixels && stones != null)
                {
                    stones.TryGrabAt(position);
                }

                return;
            }

            if (game != null && game.State == GameState.Ready && delta.y > swipePixels && Mathf.Abs(delta.y) > Mathf.Abs(delta.x))
            {
                fired = true;
                float power = Mathf.InverseLerp(swipePixels, swipePixels * 4f, delta.y);
                Toss(power);
            }
        }

        private void Release(Vector2 position)
        {
            tracking = false;

            if (consumed || fired)
            {
                return;
            }

            GameManager game = GameManager.Instance;

            if (game == null || game.State != GameState.Ready)
            {
                return;
            }

            Vector2 delta = position - startPosition;

            if (delta.magnitude <= tapPixels && Time.time - startTime <= maxTapSeconds)
            {
                Toss(0.55f);
            }
        }

        private void Toss(float power)
        {
            if (ball != null)
            {
                ball.Toss(power);
            }
        }
    }
}
