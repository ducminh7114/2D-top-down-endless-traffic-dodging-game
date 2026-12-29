using UnityEngine;
using UnityEngine.UIElements;
using System;

public class SkinShopUI : MonoBehaviour
{
    [Header("UI Documents")]
    public UIDocument mainMenuDocument;
    public UIDocument shopDocument;

    [Header("Button Names")]
    public string shopButtonName = "ShopButton";
    public string backButtonName = "BackButton";
    public string coinTextName = "CoinText";

    [Header("Car Buy Buttons")]
    public string[] carBuyButtonNames =
    {
        "Car1BuyButton",
        "Car2BuyButton",
        "Car3BuyButton",
        "Car4BuyButton",
        "Car5BuyButton",
        "Car6BuyButton"
    };

    [Header("Popup Template")]
    [Tooltip("Assign PurchasePopup.uxml here. The script will add it to the Shop UI automatically.")]
    public VisualTreeAsset purchasePopupTemplate;

    [Header("Popup UXML Element Names")]
    [Tooltip("These names must match the elements inside PurchasePopup.uxml.")]
    public string popupOverlayName = "PurchasePopup";
    public string popupTitleName = "PopupTitle";
    public string popupMessageName = "PopupMessage";
    public string popupYesButtonName = "PopupYesButton";
    public string popupNoButtonName = "PopupNoButton";
    public string popupOkButtonName = "PopupOkButton";

    private Button shopButton;
    private Button backButton;
    private Button[] carBuyButtons;
    private Action[] carCallbacks;
    private Label coinText;

    // These elements are created and styled in UXML/USS, not by this script.
    private VisualElement popupOverlay;
    private Label popupTitle;
    private Label popupMessage;
    private Button popupYesButton;
    private Button popupNoButton;
    private Button popupOkButton;
    private Action popupYesAction;
    private bool popupUIReady;

    // Real-money car waiting for the store's answer (-1 = none).
    private int pendingIndex = -1;

    private void OnEnable()
    {
        SetupUI();

        if (SkinManager.Instance != null)
            SkinManager.Instance.OnSkinDataChanged += RefreshUI;

        if (IAPManager.Instance != null)
            IAPManager.Instance.Changed += RefreshUI;
    }

    // Runs after every Awake, so both managers exist even if OnEnable was too early.
    private void Start()
    {
        if (SkinManager.Instance != null)
        {
            SkinManager.Instance.OnSkinDataChanged -= RefreshUI;
            SkinManager.Instance.OnSkinDataChanged += RefreshUI;
        }

        if (IAPManager.Instance != null)
        {
            IAPManager.Instance.Changed -= RefreshUI;
            IAPManager.Instance.Changed += RefreshUI;
        }

        RefreshUI();
    }

    private void Update()
    {
        CheckPendingPurchase();
    }

    private void OnDisable()
    {
        if (IAPManager.Instance != null)
            IAPManager.Instance.Changed -= RefreshUI;

        if (SkinManager.Instance != null)
            SkinManager.Instance.OnSkinDataChanged -= RefreshUI;

        UnregisterButtons();
        HidePopup();
        pendingIndex = -1;
    }

    private void SetupUI()
    {
        if (mainMenuDocument == null || shopDocument == null)
        {
            Debug.LogError("Assign both UI Documents!");
            return;
        }

        VisualElement mainRoot = mainMenuDocument.rootVisualElement;
        VisualElement shopRoot = shopDocument.rootVisualElement;

        shopButton = mainRoot.Q<Button>(shopButtonName);
        backButton = shopRoot.Q<Button>(backButtonName);
        coinText = shopRoot.Q<Label>(coinTextName);

        if (shopButton != null)
            shopButton.clicked += OpenShop;
        else
            Debug.LogError("ShopButton not found!");

        if (backButton != null)
            backButton.clicked += CloseShop;
        else
            Debug.LogError("BackButton not found!");

        carBuyButtons = new Button[carBuyButtonNames.Length];
        carCallbacks = new Action[carBuyButtonNames.Length];

        for (int i = 0; i < carBuyButtons.Length; i++)
        {
            int index = i;
            carBuyButtons[i] = shopRoot.Q<Button>(carBuyButtonNames[i]);

            if (carBuyButtons[i] != null)
            {
                carCallbacks[i] = () => HandleCarButton(index);
                carBuyButtons[i].clicked += carCallbacks[i];
            }
            else
            {
                Debug.LogWarning(carBuyButtonNames[i] + " not found!");
            }
        }

        SetupPopup(shopRoot);
        ShowMainMenu();
        RefreshUI();
    }

    private void SetupPopup(VisualElement shopRoot)
    {
        // First check whether the popup is already embedded in the Shop UXML.
        popupOverlay = shopRoot.Q<VisualElement>(popupOverlayName);

        // If it is not embedded, instantiate the separate UXML template automatically.
        // This avoids requiring the user to copy/paste the popup hierarchy into Shop.uxml.
        if (popupOverlay == null && purchasePopupTemplate != null)
        {
            purchasePopupTemplate.CloneTree(shopRoot);
            popupOverlay = shopRoot.Q<VisualElement>(popupOverlayName);
        }

        if (popupOverlay == null)
        {
            string reason = purchasePopupTemplate == null
                ? "Purchase Popup Template is not assigned. Drag PurchasePopup.uxml into this field in the Inspector."
                : "The assigned UXML does not contain an element named '" + popupOverlayName + "'.";

            Debug.LogError("Cannot set up the purchase popup. " + reason, this);
            popupUIReady = false;
            return;
        }

        // Always start hidden, before checking child elements.
        popupOverlay.style.display = DisplayStyle.None;

        // Find the required popup elements inside the instantiated popup.
        popupTitle = popupOverlay.Q<Label>(popupTitleName);
        popupMessage = popupOverlay.Q<Label>(popupMessageName);
        popupYesButton = popupOverlay.Q<Button>(popupYesButtonName);
        popupNoButton = popupOverlay.Q<Button>(popupNoButtonName);
        popupOkButton = popupOverlay.Q<Button>(popupOkButtonName);

        popupUIReady = popupTitle != null &&
                       popupMessage != null &&
                       popupYesButton != null &&
                       popupNoButton != null &&
                       popupOkButton != null;

        if (!popupUIReady)
        {
            Debug.LogError(
                "The popup UXML is missing one or more required elements. Check these names in PurchasePopup.uxml and the SkinShopUI Inspector: " +
                popupTitleName + ", " + popupMessageName + ", " + popupYesButtonName + ", " +
                popupNoButtonName + ", " + popupOkButtonName + ".",
                this);
            return;
        }

        // Connect the buttons to the existing purchase logic.
        popupYesButton.clicked -= ConfirmPopup;
        popupNoButton.clicked -= HidePopup;
        popupOkButton.clicked -= HidePopup;

        popupYesButton.clicked += ConfirmPopup;
        popupNoButton.clicked += HidePopup;
        popupOkButton.clicked += HidePopup;
    }

    private void OpenShop()
    {
        mainMenuDocument.rootVisualElement.style.display = DisplayStyle.None;
        shopDocument.rootVisualElement.style.display = DisplayStyle.Flex;
        RefreshUI();
    }

    private void CloseShop()
    {
        HidePopup();
        shopDocument.rootVisualElement.style.display = DisplayStyle.None;
        mainMenuDocument.rootVisualElement.style.display = DisplayStyle.Flex;
    }

    private void ShowMainMenu()
    {
        mainMenuDocument.rootVisualElement.style.display = DisplayStyle.Flex;
        shopDocument.rootVisualElement.style.display = DisplayStyle.None;
    }

    // ---------- Buying ----------

    private void HandleCarButton(int index)
    {
        if (SkinManager.Instance == null)
            return;

        if (index >= SkinManager.Instance.carSkins.Length)
            return;

        if (SkinManager.Instance.IsEquipped(index))
            return;

        if (SkinManager.Instance.IsOwned(index))
        {
            SkinManager.Instance.EquipSkin(index);
            RefreshUI();
            return;
        }

        SkinManager.CarSkin skin = SkinManager.Instance.carSkins[index];

        string cost = SkinManager.Instance.IsRealMoney(index)
            ? GetStorePrice(skin.productId) ?? "real money"
            : skin.price + " coins";

        ShowConfirm(
            "CONFIRM PURCHASE",
            "Buy " + skin.carName + " for " + cost + "?",
            () => PurchaseSkin(index));
    }

    // Runs only after the player presses the popup's YES button.
    private void PurchaseSkin(int index)
    {
        if (SkinManager.Instance == null || SkinManager.Instance.IsOwned(index))
            return;

        if (SkinManager.Instance.IsRealMoney(index))
            BuyWithMoney(index);
        else
            BuyWithCoins(index);

        RefreshUI();
    }

    private void BuyWithCoins(int index)
    {
        SkinManager.CarSkin skin = SkinManager.Instance.carSkins[index];

        if (SkinManager.Instance.BuySkin(index))
        {
            ShowSuccess(skin.carName);
            return;
        }

        string reason = "Something went wrong. Please try again.";

        if (GameManager.Instance != null &&
            GameManager.Instance.totalCoins < skin.price)
        {
            int missing = skin.price - GameManager.Instance.totalCoins;
            reason = "Not enough coins. You need " + missing + " more.";
        }

        ShowResult("PURCHASE FAILED", reason);
    }

    private void BuyWithMoney(int index)
    {
        IAPManager iap = IAPManager.Instance;

        if (iap == null || iap.IsBusy)
        {
            ShowResult("PURCHASE FAILED", "The store is not ready. Please try again.");
            return;
        }

        pendingIndex = index;
        iap.Buy(SkinManager.Instance.carSkins[index].productId);
        CheckPendingPurchase();
    }

    // Owned = success. Store no longer busy and still not owned = failed or cancelled.
    private void CheckPendingPurchase()
    {
        if (pendingIndex < 0 || SkinManager.Instance == null)
            return;

        int index = pendingIndex;

        if (SkinManager.Instance.IsOwned(index))
        {
            pendingIndex = -1;
            ShowSuccess(SkinManager.Instance.carSkins[index].carName);
            RefreshUI();
        }
        else if (IAPManager.Instance == null || !IAPManager.Instance.IsBusy)
        {
            pendingIndex = -1;
            ShowResult("PURCHASE FAILED", "The purchase was cancelled or not completed.");
            RefreshUI();
        }
    }

    private string GetStorePrice(string productId)
    {
        return IAPManager.Instance != null
            ? IAPManager.Instance.GetPrice(productId)
            : null;
    }

    // ---------- UI refresh ----------

    public void RefreshUI()
    {
        if (SkinManager.Instance == null || carBuyButtons == null)
            return;

        for (int i = 0; i < carBuyButtons.Length; i++)
        {
            if (carBuyButtons[i] == null)
                continue;

            if (i >= SkinManager.Instance.carSkins.Length)
                continue;

            bool owned = SkinManager.Instance.IsOwned(i);
            bool equipped = SkinManager.Instance.IsEquipped(i);

            if (equipped)
            {
                carBuyButtons[i].text = "EQUIPPED";
                carBuyButtons[i].SetEnabled(false);
            }
            else if (owned)
            {
                carBuyButtons[i].text = "EQUIP";
                carBuyButtons[i].SetEnabled(true);
            }
            else if (SkinManager.Instance.IsRealMoney(i))
            {
                IAPManager iap = IAPManager.Instance;

                // Shows the store price so players know it costs real money.
                carBuyButtons[i].text =
                    GetStorePrice(SkinManager.Instance.carSkins[i].productId) ?? "BUY $";
                carBuyButtons[i].SetEnabled(iap != null && !iap.IsBusy);
            }
            else
            {
                // Stays clickable without enough coins, so the fail popup can show.
                carBuyButtons[i].text =
                    SkinManager.Instance.carSkins[i].price + " COINS";
                carBuyButtons[i].SetEnabled(true);
            }
        }

        if (coinText != null)
        {
            if (GameManager.Instance != null)
            {
                coinText.text = " " + GameManager.Instance.totalCoins;
            }
            else
            {
                coinText.text = "TOTAL COIN: 0";
                Debug.LogError("GameManager.Instance is NULL!");
            }
        }
        else
        {
            Debug.LogError("CoinText Label was not found!");
        }
    }

    // ---------- Popup control ----------
    // This section only changes text, visibility and button behaviour.
    // All layout, colours, fonts, borders and images are set in UXML/USS.

    private void ShowConfirm(string title, string message, Action onYes)
    {
        popupYesAction = onYes;

        if (!OpenPopup(title, message, true))
            popupYesAction = null;
    }

    private void ShowResult(string title, string message)
    {
        popupYesAction = null;
        OpenPopup(title, message, false);
    }

    private void ShowSuccess(string carName)
    {
        ShowResult("PURCHASE SUCCESSFUL", "You now own " + carName + "!");
    }

    private bool OpenPopup(string title, string message, bool isConfirm)
    {
        if (!popupUIReady || popupOverlay == null)
        {
            Debug.LogError("Cannot show purchase popup because its UXML elements are not set up.");
            return false;
        }

        popupTitle.text = title;
        popupMessage.text = message;

        popupYesButton.style.display = isConfirm ? DisplayStyle.Flex : DisplayStyle.None;
        popupNoButton.style.display = isConfirm ? DisplayStyle.Flex : DisplayStyle.None;
        popupOkButton.style.display = isConfirm ? DisplayStyle.None : DisplayStyle.Flex;

        popupOverlay.style.display = DisplayStyle.Flex;
        popupOverlay.BringToFront();
        return true;
    }

    private void ConfirmPopup()
    {
        Action action = popupYesAction;
        HidePopup();
        action?.Invoke();
    }

    private void HidePopup()
    {
        popupYesAction = null;

        if (popupOverlay != null)
            popupOverlay.style.display = DisplayStyle.None;
    }

    private void UnregisterButtons()
    {
        if (shopButton != null)
            shopButton.clicked -= OpenShop;

        if (backButton != null)
            backButton.clicked -= CloseShop;

        if (carBuyButtons != null && carCallbacks != null)
        {
            for (int i = 0; i < carBuyButtons.Length; i++)
            {
                if (carBuyButtons[i] != null && carCallbacks[i] != null)
                    carBuyButtons[i].clicked -= carCallbacks[i];
            }
        }

        if (popupYesButton != null)
            popupYesButton.clicked -= ConfirmPopup;

        if (popupNoButton != null)
            popupNoButton.clicked -= HidePopup;

        if (popupOkButton != null)
            popupOkButton.clicked -= HidePopup;
    }
}
