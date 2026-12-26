using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class SkinManager : MonoBehaviour
{
    public static SkinManager Instance;

    [Serializable]
    public class CarSkin
    {
        public string carName;
        public Sprite carSprite;
        public int price = 500;

        [Header("Real Money (tick on 2 cars only)")]
        public bool paidWithRealMoney;
        public string productId;    // e.g. skin_car5
    }

    [Header("Car Skins")]
    public CarSkin[] carSkins = new CarSkin[6];

    [Header("Car References")]
    public string playerTag = "Player";

    [Header("Settings")]
    public int defaultCarIndex = 0;

    private const string EQUIPPED_KEY = "EquippedCar";

    public int EquippedCarIndex { get; private set; }

    public event Action OnSkinDataChanged;

    private string OwnedKey(int index)
    {
        return "CarSkin_Owned_" + index;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        LoadSkinData();

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }

    private void LoadSkinData()
    {
        EquippedCarIndex = PlayerPrefs.GetInt(
            EQUIPPED_KEY,
            defaultCarIndex
        );

        // First car is always owned
        PlayerPrefs.SetInt(OwnedKey(defaultCarIndex), 1);

        if (!IsOwned(EquippedCarIndex))
        {
            EquippedCarIndex = defaultCarIndex;
        }

        PlayerPrefs.SetInt(EQUIPPED_KEY, EquippedCarIndex);
        PlayerPrefs.Save();
    }

    public bool IsOwned(int index)
    {
        if (!IsValidIndex(index))
            return false;

        if (index == defaultCarIndex)
            return true;

        return PlayerPrefs.GetInt(OwnedKey(index), 0) == 1;
    }

    public bool IsEquipped(int index)
    {
        return EquippedCarIndex == index;
    }

    public bool IsRealMoney(int index)
    {
        return IsValidIndex(index) &&
               index != defaultCarIndex &&
               carSkins[index].paidWithRealMoney;
    }

    // Coin purchases only. Real-money cars go through IapManager.
    public bool BuySkin(int index)
    {
        if (!IsValidIndex(index))
            return false;

        if (IsOwned(index) || IsRealMoney(index))
            return false;

        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager not found!");
            return false;
        }

        int price = carSkins[index].price;

        if (!GameManager.Instance.TrySpendCoins(price))
        {
            Debug.Log("Not enough coins!");
            return false;
        }

        Unlock(index);
        return true;
    }

    // Called by IapManager after the store reports a payment.
    public bool UnlockProduct(string productId)
    {
        for (int i = 0; i < carSkins.Length; i++)
        {
            if (IsRealMoney(i) && carSkins[i].productId == productId)
            {
                if (!IsOwned(i))
                    Unlock(i);

                return true;
            }
        }

        Debug.LogError("No car uses product ID: " + productId);
        return false;
    }

    private void Unlock(int index)
    {
        PlayerPrefs.SetInt(OwnedKey(index), 1);
        PlayerPrefs.Save();

        OnSkinDataChanged?.Invoke();

        Debug.Log(carSkins[index].carName + " purchased!");
    }

    public bool EquipSkin(int index)
    {
        if (!IsValidIndex(index))
            return false;

        if (!IsOwned(index))
            return false;

        EquippedCarIndex = index;

        PlayerPrefs.SetInt(EQUIPPED_KEY, index);
        PlayerPrefs.Save();

        ApplyEquippedSkin();

        OnSkinDataChanged?.Invoke();

        Debug.Log(carSkins[index].carName + " equipped!");

        return true;
    }

    public void ApplyPreviewSkin(int index)
    {
        if (!IsValidIndex(index))
            return;
    }

    public void ApplyEquippedSkin()
    {
        ApplySkinToTaggedPlayer();
    }

    public void ApplySkinToTaggedPlayer()
    {
        if (!IsValidIndex(EquippedCarIndex))
            return;

        GameObject player = GameObject.FindGameObjectWithTag(playerTag);

        if (player == null)
        {
            Debug.LogWarning("Player car with tag " + playerTag + " not found!");
            return;
        }

        SpriteRenderer renderer =
            player.GetComponentInChildren<SpriteRenderer>();

        if (renderer == null)
        {
            Debug.LogWarning("Player car has no SpriteRenderer!");
            return;
        }

        renderer.sprite = carSkins[EquippedCarIndex].carSprite;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Always restore the equipped car when entering a scene
        ApplyEquippedSkin();
    }

    public void ResetSkinData()
    {
        // Remove ownership of all purchased cars
        for (int i = 0; i < carSkins.Length; i++)
        {
            PlayerPrefs.DeleteKey(OwnedKey(i));
        }

        // First car becomes the equipped car again
        EquippedCarIndex = defaultCarIndex;

        PlayerPrefs.SetInt(OwnedKey(defaultCarIndex), 1);
        PlayerPrefs.SetInt(EQUIPPED_KEY, defaultCarIndex);

        PlayerPrefs.Save();

        ApplyEquippedSkin();

        OnSkinDataChanged?.Invoke();

        Debug.Log("All car skins have been reset!");
    }

    private bool IsValidIndex(int index)
    {
        return carSkins != null &&
               index >= 0 &&
               index < carSkins.Length &&
               carSkins[index] != null &&
               carSkins[index].carSprite != null;
    }
}