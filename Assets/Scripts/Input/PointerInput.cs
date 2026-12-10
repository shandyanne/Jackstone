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
        [SerializeField] private UIManager ui;
        [SerializeField] private AimLine aim;
        [SerializeField] private float swipePixels = 110f;
        [SerializeField] private float tapPixels = 26f;
        [SerializeField] private float dragPixels = 10f;
        [SerializeField] private float maxTapSeconds = 0.5f;

        private bool tracking;
        private Vector2 startPosition;
        private float startTime;
        private bool fired;
        private bool consumed;
        private bool aiming;
        private Vector3 aimTarget;
        private float aimPower = 0.2f;

        private void Start()
        {
            if (ui == null)
            {
                ui = FindAnyObjectByType<UIManager>();
            }

            if (aim == null)
            {
                aim = AimLine.Create(transform);
            }
        }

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

            if (game == null || game.State == GameState.Menu || game.State == GameState.Paused || game.State == GameState.Result || game.State == GameState.GameComplete)
            {
                consumed = true;
                return;
            }

            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                consumed = true;
                return;
            }

            if (game.State == GameState.Scatter)
            {
                aiming = true;
                aimTarget = new Vector3(0f, 0.22f, 0f);
                aimPower = 0.2f;

                if (aim != null && ball != null)
                {
                    aim.Show(ball.transform.position, aimTarget);
                }

                return;
            }

            if (!game.CanGrab)
            {
                return;
            }

            if (game.GrabCount >= game.RequiredJacks)
            {
                game.TryCatch();
                consumed = true;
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
            if (aiming)
            {
                UpdateAim(position);
                return;
            }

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

            if (aiming)
            {
                aiming = false;
                ReleaseFlick(position);
                return;
            }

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
                return;
            }

            if (delta.y > tapPixels)
            {
                float power = Mathf.Max(0.35f, Mathf.InverseLerp(swipePixels, swipePixels * 4f, delta.y));
                Toss(power);
            }
        }

        private void Toss(float power)
        {
            if (ball != null)
            {
                ball.Toss(power);
            }
        }

        private void UpdateAim(Vector2 position)
        {
            GameManager game = GameManager.Instance;

            if (game == null || ball == null)
            {
                return;
            }

            Vector2 delta = position - startPosition;
            float lateral = Mathf.Clamp((delta.x / Mathf.Max(1f, Screen.width)) * 3.2f, -0.9f, 0.9f);
            aimTarget = new Vector3(lateral, 0.22f, 0f);
            aimPower = Mathf.Max(0.18f, Mathf.Clamp01(Mathf.InverseLerp(tapPixels, swipePixels * 3.5f, delta.magnitude)));

            if (aim != null)
            {
                aim.Show(ball.transform.position, aimTarget);
            }

            if (ui != null)
            {
                ui.SetPower(aimPower);
            }
        }

        private void ReleaseFlick(Vector2 position)
        {
            if (aim != null)
            {
                aim.Hide();
            }

            if (ui != null)
            {
                ui.SetPower(0f);
            }

            GameManager game = GameManager.Instance;
            Vector2 delta = position - startPosition;

            if (game == null || ball == null)
            {
                return;
            }

            Vector3 direction = aimTarget - ball.transform.position;
            direction.y = Mathf.Min(direction.y, -0.3f);

            float power = delta.magnitude <= tapPixels ? 0.45f : aimPower;

            if (delta.magnitude <= tapPixels)
            {
                Debug.Log("[Jacks] Tap flick: a tap throws the ball at the pile with a gentle flick");
            }

            game.ScatterFlick(direction, power);
        }
    }
}
