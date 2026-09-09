using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;

public class IAPManager : MonoBehaviour
{
    public static IAPManager Instance { get; private set; }

    [SerializeField] private List<IAPProductDefinition> products;

    private StoreController storeController;
    private readonly Dictionary<string, IAPProductDefinition> productLookup = new Dictionary<string, IAPProductDefinition>();

    public event Action<string> OnProductPurchased;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        foreach (IAPProductDefinition product in products)
            productLookup[product.productId] = product;
    }

    private async void Start()
    {
        storeController = UnityIAPServices.StoreController();

        storeController.OnPurchasePending += HandlePurchasePending;
        storeController.OnPurchaseConfirmed += HandlePurchaseConfirmed;
        storeController.OnPurchaseFailed += HandlePurchaseFailed;
        storeController.OnStoreDisconnected += HandleStoreDisconnected;

        await storeController.Connect();

        storeController.OnProductsFetched += HandleProductsFetched;
        storeController.OnProductsFetchFailed += HandleProductsFetchFailed;

        List<ProductDefinition> defs = new List<ProductDefinition>();
        foreach(IAPProductDefinition product in products)
            defs.Add(new ProductDefinition(product.productId, product.productType));

        storeController.FetchProducts(defs);
    }

    private void HandleProductsFetched(List<Product> fetchedProducts)
    {
        storeController.OnPurchasesFetched += HandlePurchasesFetched;
        storeController.FetchPurchases();
    }

    private void HandleProductsFetchFailed(ProductFetchFailed failure)
    {
        Debug.LogError($"IAP product fetch failed: {failure}");
    }

    private void HandlePurchasesFetched(Orders orders)
    {
        foreach (var order in orders.ConfirmedOrders)
            NotifyIfKnownProduct(order);
    }

    public void Purchase(string productId)
    {
        if(storeController == null)
        {
            Debug.LogWarning("IAP not initialized yet.");
            return;
        }

        storeController.PurchaseProduct(productId);
    }

    private void HandlePurchasePending(PendingOrder order)
    {
        storeController.ConfirmPurchase(order);
    }

    private void HandlePurchaseConfirmed(Order order)
    {
        NotifyIfKnownProduct(order);
    }

    private void NotifyIfKnownProduct(Order order)
    {
        IReadOnlyList<CartItem> items = order.CartOrdered.Items();
        if(items.Count == 0) return;

        string productId = items[0].Product.definition.id;
        if(productLookup.ContainsKey(productId))
            OnProductPurchased?.Invoke(productId);
    }

    private void HandlePurchaseFailed(FailedOrder order)
    {
        Debug.LogWarning($"Purchase failed: {order.FailureReason} - {order.Details}");
    }

    private void HandleStoreDisconnected(StoreConnectionFailureDescription description)
    {
        Debug.LogError($"Store disconnected: {description}");
    }
}