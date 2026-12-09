using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerInput))]
public class Player : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private GameObject blueBallPrefab;
    [SerializeField] private GameObject redBallPrefab;
    [SerializeField] private GameObject orangeBallPrefab;
    [SerializeField] private Transform stackPanel;
    [SerializeField] private GameObject ballIcon;
    [SerializeField] private UIAnimator animatorUI;

    private const int Capacity = 6;
    private const float ScrollSequenceWindow = 0.25f;

    private readonly BallStack ballStack = new BallStack();
    private readonly Image[] icons = new Image[Capacity];
    private readonly Coroutine[] iconAnimations = new Coroutine[Capacity];
    private readonly Sprite[] sprites = new Sprite[3];
    private GameObject[] prefabs;
    private Rigidbody2D body;
    private InputAction move;
    private InputAction scroll;
    private Vector2 movementInput;
    private Vector2 lastAim = Vector2.down;
    private float nextThrow;
    private int wheelColor;
    private float lastScroll = float.NegativeInfinity;

    private void Awake()
    {
        CourtAudio.Attach(gameObject);
        body = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
        prefabs = new[] { blueBallPrefab, orangeBallPrefab, redBallPrefab };
        ballStack.Init(Capacity);

        for (int i = 0; i < prefabs.Length; i++)
            if (prefabs[i] != null && prefabs[i].TryGetComponent(out SpriteRenderer renderer))
                sprites[i] = renderer.sprite;

        if (stackPanel != null && ballIcon != null)
        {
            for (int i = 0; i < Capacity; i++)
            {
                var slot = Instantiate(ballIcon, stackPanel);
                icons[i] = slot.GetComponent<Image>();
                slot.SetActive(false);
            }
        }
    }

    private void Start()
    {
        move = playerInput.actions.FindAction("Player/Move", true);
        scroll = playerInput.actions.FindAction("Player/Scroll", true);
        scroll.performed += OnScroll;
        LoadBall(0);
    }

    private void OnEnable()
    {
        if (scroll != null) scroll.performed += OnScroll;
    }

    private void OnDisable()
    {
        if (scroll != null) scroll.performed -= OnScroll;
        movementInput = Vector2.zero;
        if (body != null) body.linearVelocity = Vector2.zero;
    }

    private void Update()
    {
        if (CourtPause.GameplayInputBlocked)
        {
            movementInput = Vector2.zero;
            return;
        }
        movementInput = Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f);
        if (movementInput.sqrMagnitude > 0.001f) lastAim = movementInput.normalized;
    }

    private void FixedUpdate()
    {
        // Las cuatro paredes físicas de la cancha limitan al jugador con su collider completo.
        body.linearVelocity = movementInput * speed;
    }

    private void OnScroll(InputAction.CallbackContext ctx)
    {
        if (ctx.ReadValue<Vector2>().y <= 0f || CourtPause.GameplayInputBlocked) return;
        if (Time.time - lastScroll > ScrollSequenceWindow) wheelColor = 0;
        lastScroll = Time.time;
        LoadBall(wheelColor);
        wheelColor = (wheelColor + 1) % prefabs.Length;
    }

    public void PushBlueBall(InputAction.CallbackContext ctx)
    {
        if (ctx.performed) LoadBall(0);
    }

    public void PushOrangeBall(InputAction.CallbackContext ctx)
    {
        if (ctx.performed) LoadBall(1);
    }

    public void PushRedBall(InputAction.CallbackContext ctx)
    {
        if (ctx.performed) LoadBall(2);
    }

    private void LoadBall(int color)
    {
        if (!isActiveAndEnabled || CourtPause.GameplayInputBlocked || !ballStack.Push(prefabs[color])) return;

        int slot = ballStack.Count - 1;
        Image icon = icons[slot];
        if (icon == null) return;
        icon.sprite = sprites[color];
        icon.preserveAspect = true;
        icon.color = Color.white;
        icon.gameObject.SetActive(true);
        if (animatorUI != null)
            iconAnimations[slot] = StartCoroutine(animatorUI.Appear(icon.gameObject, 0.12f));
    }

    public void PopBall(InputAction.CallbackContext ctx)
    {
        if (!isActiveAndEnabled || !ctx.performed || CourtPause.GameplayInputBlocked || Time.time < nextThrow) return;
        GameObject prefab = ballStack.Pop();
        if (prefab == null) return;

        Vector2 input = move != null ? move.ReadValue<Vector2>() : movementInput;
        if (input.sqrMagnitude > 0.001f) lastAim = input.normalized;
        Ball shot = Instantiate(prefab, body.position, Quaternion.identity).GetComponent<Ball>();
        shot.Launch(lastAim);
        nextThrow = Time.time + shot.culldownTime;
        CourtAudio.Throw();

        int slot = ballStack.Count;
        if (iconAnimations[slot] != null)
        {
            StopCoroutine(iconAnimations[slot]);
            iconAnimations[slot] = null;
        }
        if (icons[slot] != null) icons[slot].gameObject.SetActive(false);
    }
}
