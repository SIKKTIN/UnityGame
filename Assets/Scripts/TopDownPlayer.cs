using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

[RequireComponent(typeof(Rigidbody2D))]
public sealed class TopDownPlayer : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float moveSpeed = 6.4f;
    [SerializeField] private Transform facingMarker;
    [SerializeField] private string preparationScene = "Assets/Scenes/OutpostPreparation.unity";
    [SerializeField] private string mainMenuScene = "Assets/Scenes/MainMenu.unity";
    [FormerlySerializedAs("touchControls")]
    [SerializeField] private ExplorationHudControls hudControls;

    private Rigidbody2D body;
    private ExplorationInteractions interactions;
    private Vector2 moveInput;
    private float markerDistance;
    public bool IsReturning { get; private set; }
    public bool IsExplorationMenuOpen => hudControls.IsMenuOpen;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        interactions = GetComponent<ExplorationInteractions>();
        markerDistance = facingMarker.localPosition.magnitude;
    }

    private void Update()
    {
        if (IsReturning || ExpeditionSurvival.Current.IsVictorious)
        {
            return;
        }

        if (interactions.IsRepairPanelOpen || IsExplorationMenuOpen)
        {
            moveInput = Vector2.zero;
            if (Input.GetButtonDown("Cancel"))
            {
                if (IsExplorationMenuOpen) hudControls.CloseMenu();
                else interactions.CloseRepairPanel();
            }
            return;
        }

        if (Input.GetButtonDown("Cancel"))
        {
            if (!hudControls.TryCloseMedicinePouch())
            {
                ReturnToPreparation();
            }
            return;
        }

        if (ExpeditionSurvival.Current.IsFinished)
        {
            return;
        }

        var input = hudControls.Movement;
        if (input == Vector2.zero)
        {
            input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        }
        moveInput = Vector2.ClampMagnitude(input, 1f);
        if (moveInput.sqrMagnitude > 0f)
        {
            facingMarker.localPosition = moveInput.normalized * markerDistance;
        }
    }

    private void FixedUpdate()
    {
        var survival = ExpeditionSurvival.Current;
        body.velocity = !survival.IsFinished && !interactions.IsRepairPanelOpen && !IsExplorationMenuOpen
            ? moveInput * (moveSpeed * survival.MovementMultiplier)
            : Vector2.zero;
    }

    public void ReturnToPreparation()
    {
        if (!ExpeditionSurvival.Current.IsVictorious)
        {
            ReturnToScene(preparationScene);
        }
    }

    public void ReturnToMainMenu()
    {
        ReturnToScene(mainMenuScene);
    }

    private void ReturnToScene(string scene)
    {
        if (IsReturning || !Application.CanStreamedLevelBeLoaded(scene))
        {
            return;
        }

        IsReturning = true;
        moveInput = Vector2.zero;
        body.velocity = Vector2.zero;
        SceneManager.LoadSceneAsync(scene);
    }
}
