using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CanvasGroup))]
public class CraftingPanelUI : MonoBehaviour
{
    [SerializeField] private Transform _content;
    [SerializeField] private CraftingRecipeUI _recipePrefab;
    [SerializeField] private CraftingRecipe[] _recipes;

    private readonly List<CraftingRecipeUI> _rows = new List<CraftingRecipeUI>();
    private CanvasGroup _visibility;
    private PlayerCrafting _activePlayer;
    private Inventory _boundInventory;
    private bool _isOpen;

    private void Awake()
    {
        _visibility = GetComponent<CanvasGroup>();
        SetOpen(false);
    }

    private void Start()
    {
        if (_recipes == null) return;
        foreach (CraftingRecipe recipe in _recipes)
        {
            if (recipe == null) continue;
            CraftingRecipeUI row = Instantiate(_recipePrefab, _content);
            row.Initialize(recipe, this);
            _rows.Add(row);
        }
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            SetOpen(!_isOpen);
    }

    private void LateUpdate()
    {
        if (_isOpen) EnsureActivePlayer();
    }

    private void SetOpen(bool open)
    {
        _isOpen = open;
        _visibility.alpha = open ? 1f : 0f;
        _visibility.interactable = open;
        _visibility.blocksRaycasts = open;
        if (open)
        {
            EnsureActivePlayer();
            Refresh();
        }
        else BindPlayer(null);
    }

    private void EnsureActivePlayer()
    {
        if (_activePlayer != null && _activePlayer.AcceptLocalInput) return;
        PlayerCrafting next = null;
        foreach (PlayerCrafting player in FindObjectsOfType<PlayerCrafting>())
        {
            if (!player.AcceptLocalInput) continue;
            next = player;
            break;
        }
        if (next != _activePlayer || (_boundInventory != null && next == null))
            BindPlayer(next);
    }

    private void BindPlayer(PlayerCrafting player)
    {
        if (_boundInventory != null) _boundInventory.Changed -= Refresh;
        _activePlayer = player;
        _boundInventory = player != null ? player.Inventory : null;
        if (_boundInventory != null) _boundInventory.Changed += Refresh;
        Refresh();
    }

    private void Refresh()
    {
        foreach (CraftingRecipeUI row in _rows) row.Refresh(_activePlayer);
    }

    public void Craft(CraftingRecipe recipe)
    {
        if (!_isOpen) return;
        EnsureActivePlayer();
        if (_activePlayer != null) _activePlayer.Craft(recipe);
        Refresh();
    }

    private void OnDisable()
    {
        if (_visibility != null) SetOpen(false);
    }
}
