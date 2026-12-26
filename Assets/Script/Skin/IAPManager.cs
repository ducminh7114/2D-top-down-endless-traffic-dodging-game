using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;

// Add to the same GameObject as SkinManager. Requires the In-App Purchasing package 5.x.
public class IAPManager : MonoBehaviour
{
    public static IAPManager Instance { get; private set; }

    public event Action Changed;    // prices or busy state changed

    public bool IsBusy { get; private set; }

    private StoreController store;
    private bool connecting;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        store = UnityIAPServices.StoreController();

        // Subscribe before connecting so unfinished purchases are not missed.
        store.OnStoreDisconnected += OnStoreDisconnected;
        store.OnProductsFetched += OnProductsFetched;
        store.OnProductsFetchFailed += OnProductsFetchFailed;
        store.OnPurchasesFetched += OnPurchasesFetched;
        store.OnPurchasesFetchFailed += OnPurchasesFetchFailed;
        store.OnPurchasePending += OnPurchasePending;
        store.OnPurchaseConfirmed += OnPurchaseConfirmed;
        store.OnPurchaseFailed += OnPurchaseFailed;
        store.OnPurchaseDeferred += OnPurchaseDeferred;
    }

    // Start runs after SkinManager.Awake, so its car list is ready.
    private void Start()
    {
        ConnectAndFetch();
    }

    private async void ConnectAndFetch()
    {
        if (connecting)
            return;

        connecting = true;

        try
        {
            await store.Connect();

            var products = new List<ProductDefinition>();
            SkinManager skins = SkinManager.Instance;

            for (int i = 0; i < skins.carSkins.Length; i++)
            {
                if (skins.IsRealMoney(i))
                    products.Add(new ProductDefinition(
                        skins.carSkins[i].productId, ProductType.NonConsumable));
            }

            store.FetchProducts(products);
        }
        catch (Exception e)
        {
            Debug.LogError("IAP setup failed: " + e);
        }
        finally
        {
            connecting = false;
        }
    }

    // Price from the store, or null while it is not loaded.
    public string GetPrice(string productId)
    {
        return store.GetProductById(productId)?.metadata.localizedPriceString;
    }

    public void Buy(string productId)
    {
        if (IsBusy)
            return;

        Product product = store.GetProductById(productId);

        if (product == null || !product.availableToPurchase)
        {
            Debug.LogWarning("Store not ready for " + productId + ". Tap again.");
            ConnectAndFetch();
            return;
        }

        SetBusy(true);
        store.PurchaseProduct(product);
    }

    private void OnPurchasePending(PendingOrder order)
    {
        // Save the skin first, then confirm. Unconfirmed orders are sent again.
        if (Grant(order))
            store.ConfirmPurchase(order);
        else
            SetBusy(false);
    }

    private void OnPurchasesFetched(Orders orders)
    {
        // Gives back cars already paid for, e.g. after a reinstall.
        foreach (ConfirmedOrder order in orders.ConfirmedOrders)
            Grant(order);
    }

    private bool Grant(Order order)
    {
        bool granted = false;

        foreach (CartItem item in order.CartOrdered.Items())
            granted |= SkinManager.Instance.UnlockProduct(item.Product.definition.id);

        return granted;
    }

    private void OnPurchaseConfirmed(Order order)
    {
        SetBusy(false);

        if (order is FailedOrder failed)
            Debug.LogError($"Confirm failed: {failed.FailureReason} {failed.Details}");
    }

    private void OnPurchaseFailed(FailedOrder order)
    {
        SetBusy(false);
        Debug.LogWarning($"Purchase failed: {order.FailureReason} {order.Details}");

        // Already owned according to the store, so sync it back.
        if (order.FailureReason == PurchaseFailureReason.DuplicateTransaction)
            store.FetchPurchases();
    }

    private void OnPurchaseDeferred(DeferredOrder order)
    {
        // Not paid yet. It arrives in OnPurchasePending once approved.
        SetBusy(false);
        Debug.Log("Purchase pending approval.");
    }

    private void OnProductsFetched(List<Product> products)
    {
        Changed?.Invoke();
        store.FetchPurchases();
    }

    private void OnProductsFetchFailed(ProductFetchFailed failure)
    {
        Debug.LogError("Product fetch failed: " + failure.FailureReason);
    }

    private void OnPurchasesFetchFailed(PurchasesFetchFailureDescription failure)
    {
        Debug.LogError("Purchase fetch failed: " + failure.Message);
    }

    private void OnStoreDisconnected(StoreConnectionFailureDescription failure)
    {
        SetBusy(false);
        Debug.LogError("Store disconnected: " + failure.Message);
    }

    private void SetBusy(bool busy)
    {
        IsBusy = busy;
        Changed?.Invoke();
    }

    private void OnDestroy()
    {
        if (Instance != this || store == null)
            return;

        store.OnStoreDisconnected -= OnStoreDisconnected;
        store.OnProductsFetched -= OnProductsFetched;
        store.OnProductsFetchFailed -= OnProductsFetchFailed;
        store.OnPurchasesFetched -= OnPurchasesFetched;
        store.OnPurchasesFetchFailed -= OnPurchasesFetchFailed;
        store.OnPurchasePending -= OnPurchasePending;
        store.OnPurchaseConfirmed -= OnPurchaseConfirmed;
        store.OnPurchaseFailed -= OnPurchaseFailed;
        store.OnPurchaseDeferred -= OnPurchaseDeferred;

        Instance = null;
    }
}