using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Presentation layer subscribing to PlayerWallet and SlotMachineController events
/// to update HUD labels, button states, lever animation, and the refill/info popup.
/// </summary>
public class SlotUIManager : MonoBehaviour
{
    [Header("Controllers")]
    [SerializeField] private SlotMachineController slotMachine;
    [SerializeField] private PlayerWallet wallet;

    [Header("HUD Labels")]
    [SerializeField] private TMP_Text creditsText;
    [SerializeField] private TMP_Text betText;
    [SerializeField] private TMP_Text statusText;

    [Header("Controls")]
    [SerializeField] private Button spinButton;
    [SerializeField] private Button leverButton;
    [SerializeField] private Button betUpButton;
    [SerializeField] private Button betDownButton;
    [SerializeField] private Button infoButton;

    [Header("Lever Visuals")]
    [SerializeField] private Image leverImage;
    [SerializeField] private Sprite leverUpSprite;
    [SerializeField] private Sprite leverDownSprite;
    [SerializeField, Min(0.05f)] private float leverPullDuration = 0.25f;

    [Header("Popup Panel")]
    [SerializeField] private GameObject popupPanel;
    [SerializeField] private TMP_Text popupTitleText;
    [SerializeField] private TMP_Text popupBodyText;
    [SerializeField] private Button popupYesButton;
    [SerializeField] private Button popupNoButton;
    [SerializeField] private Button popupCloseButton;

    [Header("Main Menu")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject gameplayPanel;
    [SerializeField] private Button playButton;
    [SerializeField] private Button menuPaytableButton;
    [SerializeField] private Button backToMenuButton;
    [SerializeField] private Button soundToggleButton;
    [SerializeField] private TMP_Text soundToggleLabel;

    [Header("UI Audio")]
    [SerializeField] private AudioSource uiAudioSource;
    [SerializeField] private AudioSource bgmAudioSource;
    [SerializeField] private AudioClip buttonClickSfx;

    private Coroutine _leverRoutine;
    private bool _isRefillPrompt;
    private bool _isSoundMuted;

    private void Awake()
    {
        if (popupPanel != null)
            popupPanel.SetActive(false);

        if (statusText != null)
            statusText.text = "READY TO SPIN";

        if (mainMenuPanel != null && gameplayPanel != null)
        {
            mainMenuPanel.SetActive(true);
            gameplayPanel.SetActive(false);
        }
    }

    private void OnEnable()
    {
        if (wallet != null)
        {
            wallet.OnCreditsChanged += HandleCreditsChanged;
            wallet.OnBetChanged += HandleBetChanged;
        }

        if (slotMachine != null)
        {
            slotMachine.OnSpinStarted += HandleSpinStarted;
            slotMachine.OnSpinCompleted += HandleSpinCompleted;
            slotMachine.OnInsufficientCredits += HandleInsufficientCredits;
        }

        if (spinButton != null) spinButton.onClick.AddListener(OnSpinClicked);
        if (leverButton != null) leverButton.onClick.AddListener(OnSpinClicked);
        if (betUpButton != null) betUpButton.onClick.AddListener(OnBetUpClicked);
        if (betDownButton != null) betDownButton.onClick.AddListener(OnBetDownClicked);
        if (infoButton != null) infoButton.onClick.AddListener(OnPaytableClicked);
        if (popupYesButton != null) popupYesButton.onClick.AddListener(OnPopupYesClicked);
        if (popupNoButton != null) popupNoButton.onClick.AddListener(OnPopupDismissClicked);
        if (popupCloseButton != null) popupCloseButton.onClick.AddListener(OnPopupDismissClicked);
        if (playButton != null) playButton.onClick.AddListener(OnPlayClicked);
        if (menuPaytableButton != null) menuPaytableButton.onClick.AddListener(OnPaytableClicked);
        if (backToMenuButton != null) backToMenuButton.onClick.AddListener(OnBackToMenuClicked);
        if (soundToggleButton != null) soundToggleButton.onClick.AddListener(OnSoundToggleClicked);
    }

    private void OnDisable()
    {
        if (wallet != null)
        {
            wallet.OnCreditsChanged -= HandleCreditsChanged;
            wallet.OnBetChanged -= HandleBetChanged;
        }

        if (slotMachine != null)
        {
            slotMachine.OnSpinStarted -= HandleSpinStarted;
            slotMachine.OnSpinCompleted -= HandleSpinCompleted;
            slotMachine.OnInsufficientCredits -= HandleInsufficientCredits;
        }

        if (spinButton != null) spinButton.onClick.RemoveListener(OnSpinClicked);
        if (leverButton != null) leverButton.onClick.RemoveListener(OnSpinClicked);
        if (betUpButton != null) betUpButton.onClick.RemoveListener(OnBetUpClicked);
        if (betDownButton != null) betDownButton.onClick.RemoveListener(OnBetDownClicked);
        if (infoButton != null) infoButton.onClick.RemoveListener(OnPaytableClicked);
        if (popupYesButton != null) popupYesButton.onClick.RemoveListener(OnPopupYesClicked);
        if (popupNoButton != null) popupNoButton.onClick.RemoveListener(OnPopupDismissClicked);
        if (popupCloseButton != null) popupCloseButton.onClick.RemoveListener(OnPopupDismissClicked);
        if (playButton != null) playButton.onClick.RemoveListener(OnPlayClicked);
        if (menuPaytableButton != null) menuPaytableButton.onClick.RemoveListener(OnPaytableClicked);
        if (backToMenuButton != null) backToMenuButton.onClick.RemoveListener(OnBackToMenuClicked);
        if (soundToggleButton != null) soundToggleButton.onClick.RemoveListener(OnSoundToggleClicked);
    }

    private void Start()
    {
        if (wallet != null)
        {
            HandleCreditsChanged(wallet.Credits);
            HandleBetChanged(wallet.CurrentBet);
        }

        SetLeverVisual(false);
        UpdateSoundToggleLabel();
        RefreshInteractableState();
    }

    private void OnSpinClicked()
    {
        PlayButtonClick();
        if (slotMachine != null)
            slotMachine.TrySpin();
    }

    private void OnBetUpClicked()
    {
        PlayButtonClick();
        if (wallet != null && (slotMachine == null || !slotMachine.IsSpinning))
            wallet.IncreaseBet();
    }

    private void OnBetDownClicked()
    {
        PlayButtonClick();
        if (wallet != null && (slotMachine == null || !slotMachine.IsSpinning))
            wallet.DecreaseBet();
    }

    private void OnPaytableClicked()
    {
        PlayButtonClick();
        ShowPaytablePopup();
    }

    private void OnPlayClicked()
    {
        PlayButtonClick();
        if (bgmAudioSource != null && !bgmAudioSource.isPlaying)
            bgmAudioSource.Play();

        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (gameplayPanel != null) gameplayPanel.SetActive(true);
    }

    private void OnBackToMenuClicked()
    {
        if (slotMachine != null && slotMachine.IsSpinning)
            return;

        PlayButtonClick();
        ClosePopup();
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }

    private void OnSoundToggleClicked()
    {
        _isSoundMuted = !_isSoundMuted;
        AudioListener.volume = _isSoundMuted ? 0f : 1f;
        UpdateSoundToggleLabel();
        if (!_isSoundMuted)
            PlayButtonClick();
    }

    private void OnPopupDismissClicked()
    {
        PlayButtonClick();
        ClosePopup();
    }

    public void PlayButtonClick()
    {
        if (uiAudioSource != null && buttonClickSfx != null && !_isSoundMuted)
            uiAudioSource.PlayOneShot(buttonClickSfx);
    }

    private void UpdateSoundToggleLabel()
    {
        if (soundToggleLabel != null)
            soundToggleLabel.text = _isSoundMuted ? "SOUND: OFF" : "SOUND: ON";
    }

    private void HandleCreditsChanged(int credits)
    {
        if (creditsText != null)
            creditsText.text = $"CREDITS: {credits}";

        RefreshInteractableState();
    }

    private void HandleBetChanged(int bet)
    {
        if (betText != null)
            betText.text = $"BET: {bet}";

        RefreshInteractableState();
    }

    private void HandleSpinStarted()
    {
        ClosePopup();

        if (statusText != null)
            statusText.text = "SPINNING...";

        TriggerLeverPull();
        RefreshInteractableState();
    }

    private void HandleSpinCompleted(SymbolData[] results, PayoutResult result)
    {
        if (statusText != null)
            statusText.text = result.Message;

        RefreshInteractableState();

        // Offer a quick credit refill when the player can no longer cover the minimum bet.
        if (wallet != null && wallet.Credits < wallet.MinBet)
            ShowRefillPopup();
    }

    private void HandleInsufficientCredits()
    {
        if (statusText != null)
            statusText.text = "NOT ENOUGH CREDITS!";

        ShowRefillPopup();
    }

    private void ShowRefillPopup()
    {
        if (popupPanel == null)
            return;

        _isRefillPrompt = true;
        if (popupTitleText != null) popupTitleText.text = "OUT OF CREDITS";
        if (popupBodyText != null) popupBodyText.text = "Refill your credits and keep spinning?";
        if (popupYesButton != null) popupYesButton.gameObject.SetActive(true);

        popupPanel.SetActive(true);
    }

    private void ShowPaytablePopup()
    {
        if (popupPanel == null || (slotMachine != null && slotMachine.IsSpinning))
            return;

        _isRefillPrompt = false;
        if (popupTitleText != null) popupTitleText.text = "PAYTABLE";
        if (popupBodyText != null)
            popupBodyText.text = BuildPaytableSummary();
        if (popupYesButton != null) popupYesButton.gameObject.SetActive(false);

        popupPanel.SetActive(true);
    }

    private string BuildPaytableSummary()
    {
        if (slotMachine == null || slotMachine.Symbols == null)
            return "Match 3 symbols to win!";

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.AppendLine("3x Match Multipliers:");
        foreach (SymbolData s in slotMachine.Symbols)
        {
            if (s == null) continue;
            string label = string.IsNullOrEmpty(s.symbolName) ? s.symbolType.ToString() : s.symbolName;
            sb.AppendLine($"• {label}: {s.payoutMultiplier}x Bet");
        }
        return sb.ToString();
    }

    private void OnPopupYesClicked()
    {
        PlayButtonClick();
        if (_isRefillPrompt && wallet != null)
        {
            wallet.RefillToStartingCredits();
            if (statusText != null)
                statusText.text = "CREDITS REFILLED!";
        }

        ClosePopup();
    }

    private void ClosePopup()
    {
        if (popupPanel != null)
            popupPanel.SetActive(false);
    }

    private void RefreshInteractableState()
    {
        bool spinning = slotMachine != null && slotMachine.IsSpinning;

        if (spinButton != null) spinButton.interactable = !spinning;
        if (leverButton != null) leverButton.interactable = !spinning;
        if (infoButton != null) infoButton.interactable = !spinning;
        if (backToMenuButton != null) backToMenuButton.interactable = !spinning;

        if (wallet != null)
        {
            if (betDownButton != null)
                betDownButton.interactable = !spinning && wallet.CurrentBet > wallet.MinBet;
            if (betUpButton != null)
                betUpButton.interactable = !spinning && wallet.CurrentBet < wallet.MaxBet;
        }
    }

    private void TriggerLeverPull()
    {
        if (leverImage == null || leverDownSprite == null || leverUpSprite == null)
            return;

        if (_leverRoutine != null)
            StopCoroutine(_leverRoutine);

        _leverRoutine = StartCoroutine(LeverPullRoutine());
    }

    private IEnumerator LeverPullRoutine()
    {
        SetLeverVisual(true);
        yield return new WaitForSeconds(leverPullDuration);
        SetLeverVisual(false);
        _leverRoutine = null;
    }

    private void SetLeverVisual(bool pulled)
    {
        if (leverImage == null)
            return;

        Sprite target = pulled ? leverDownSprite : leverUpSprite;
        if (target != null)
            leverImage.sprite = target;
    }
}
