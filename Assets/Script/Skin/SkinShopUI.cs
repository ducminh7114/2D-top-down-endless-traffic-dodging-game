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

    private Button shopButton;
    private Button backButton;
    private Button[] carBuyButtons;
    private Action[] carCallbacks;
    private Label coinText;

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

    private void OnDisable()
    {
        if (IAPManager.Instance != null)
            IAPManager.Instance.Changed -= RefreshUI;

        if (SkinManager.Instance != null)
            SkinManager.Instance.OnSkinDataChanged -= RefreshUI;

        UnregisterButtons();
    }

    private void SetupUI()
    {
        if (mainMenuDocument == null || shopDocument == null)
        {
            Debug.LogError("Assign both UI Documents!");
            return;
        }

        VisualElement mainRoot =
            mainMenuDocument.rootVisualElement;

        VisualElement shopRoot =
            shopDocument.rootVisualElement;

        shopButton = mainRoot.Q<Button>(shopButtonName);
        backButton = shopRoot.Q<Button>(backButtonName);
        coinText = shopRoot.Q<Label>(coinTextName);

        Debug.Log("GameManager: " + GameManager.Instance);

        Debug.Log("CoinText found: " + (coinText != null));

        if (GameManager.Instance != null)
        {
            Debug.Log("Current coins: " + GameManager.Instance.totalCoins);
        }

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

            carBuyButtons[i] =
                shopRoot.Q<Button>(carBuyButtonNames[i]);

            if (carBuyButtons[i] != null)
            {
                carCallbacks[i] = () => HandleCarButton(index);
                carBuyButtons[i].clicked += carCallbacks[i];
            }
            else
            {
                Debug.LogWarning(
                    carBuyButtonNames[i] + " not found!");
            }
        }

        ShowMainMenu();
        RefreshUI();
    }

    private void OpenShop()
    {
        mainMenuDocument.rootVisualElement.style.display =
            DisplayStyle.None;

        shopDocument.rootVisualElement.style.display =
            DisplayStyle.Flex;

        RefreshUI();
    }

    private void CloseShop()
    {
        shopDocument.rootVisualElement.style.display =
            DisplayStyle.None;

        mainMenuDocument.rootVisualElement.style.display =
            DisplayStyle.Flex;
    }

    private void ShowMainMenu()
    {
        mainMenuDocument.rootVisualElement.style.display =
            DisplayStyle.Flex;

        shopDocument.rootVisualElement.style.display =
            DisplayStyle.None;
    }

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
        }
        else if (SkinManager.Instance.IsRealMoney(index))
        {
            if (IAPManager.Instance != null)
                IAPManager.Instance.Buy(
                    SkinManager.Instance.carSkins[index].productId);
            else
                Debug.LogError("IAPManager not found!");
        }
        else
        {
            SkinManager.Instance.BuySkin(index);
        }

        RefreshUI();
    }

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
                string price = iap != null
                    ? iap.GetPrice(SkinManager.Instance.carSkins[i].productId)
                    : null;

                // Shows the store price so players know it costs real money.
                carBuyButtons[i].text = price ?? "BUY $";
                carBuyButtons[i].SetEnabled(iap != null && !iap.IsBusy);
            }
            else
            {
                carBuyButtons[i].text = "BUY";
                carBuyButtons[i].SetEnabled(true);
            }
        }

        if (coinText != null)
        {
            if (GameManager.Instance != null)
            {
                coinText.text =
                    " " + GameManager.Instance.totalCoins;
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
                if (carBuyButtons[i] != null &&
                    carCallbacks[i] != null)
                {
                    carBuyButtons[i].clicked -= carCallbacks[i];
                }
            }
        }
    }
}