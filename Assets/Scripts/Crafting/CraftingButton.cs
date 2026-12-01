using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class CraftingButton : MonoBehaviour
{
    [SerializeField] private CraftingRecipe _recipe;
    [SerializeField] private PlayerCrafting[] _players;

    private Button _button;
    private PlayerCrafting _activePlayer;

    private void Awake() => _button = GetComponent<Button>();

    private void OnEnable()
    {
        _button.onClick.AddListener(Craft);
        BindPlayer(FindActivePlayer());
    }

    private void Start() => Refresh();

    private void LateUpdate()
    {
        // Обновление при локальном переключении игроков, а не каждый кадр инвентаря.
        PlayerCrafting player = FindActivePlayer();
        if (player != _activePlayer) BindPlayer(player);
    }

    private PlayerCrafting FindActivePlayer()
    {
        if (_players != null)
            foreach (PlayerCrafting player in _players)
                if (player != null && player.AcceptLocalInput) return player;
        return null;
    }

    private void BindPlayer(PlayerCrafting player)
    {
        if (_activePlayer != null) _activePlayer.Inventory.Changed -= Refresh;
        _activePlayer = player;
        if (_activePlayer != null) _activePlayer.Inventory.Changed += Refresh;
        Refresh();
    }

    private void Refresh()
    {
        _button.interactable = _activePlayer != null && _activePlayer.AcceptLocalInput
            && _activePlayer.CanCraft(_recipe);
    }

    private void Craft()
    {
        PlayerCrafting player = FindActivePlayer();
        if (player != _activePlayer) BindPlayer(player);
        if (player != null) player.Craft(_recipe);
        Refresh();
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(Craft);
        if (_activePlayer != null) _activePlayer.Inventory.Changed -= Refresh;
        _activePlayer = null;
    }
}
