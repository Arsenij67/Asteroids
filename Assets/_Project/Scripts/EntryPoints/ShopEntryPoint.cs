using Asteroid.Database;
using Asteroid.Database.Connection;
using Asteroid.Generation;
using Asteroid.Services.IAP;
using Asteroid.Services.UnityCloud;
using Asteroid.UI;
using UnityEngine;
using Zenject;
using Asteroid.UI;

namespace Asteroid.EntryPoints
{
    public class ShopEntryPoint : MonoBehaviour
    {
        [Inject] private IPurchasingService _purchaseService;
        [Inject] private InstanceCreator _instanceLoader;
        [Inject] private IRemoteSavable _remoteSavable;
        [Inject] private IResourceLoader _resourceLoaderService;
        [Inject] private LocalSaveStrategy _localSaveStrategy;
        [Inject] private CloudDataPresenter _cloudSaveStrategy;
        [Inject] private SaveDataStrategyDefiner _saveDataStrategy;
        [Inject] private DataSave _dataSave;
        [Inject] private LocalSaveMetaData _localSave;
        [Inject] private WIFIConnector _wiFiChecker;
        [Inject] private PurchasesResultPresenter _purchasesResultPresenter;
        [Inject] private PurchasesResultData _purchasesResultData;

        [SerializeField] private PurchasesResultView _purchaseResultUI;
        [SerializeField] private SaveModeUI _saveModeUIPrefab;
        [SerializeField] RectTransform _parentUI;
        [SerializeField] private ShopView _shopUI;

        private async void Start()
        {
            _shopUI.Initialize();
            _wiFiChecker.Initialize(_instanceLoader);
            await _localSaveStrategy.Initialize(_dataSave,_localSave, _instanceLoader,_shopUI);
            await _cloudSaveStrategy.Initialize(_wiFiChecker, _dataSave, _instanceLoader, _remoteSavable, _shopUI);
            await _saveDataStrategy.Initialize(_wiFiChecker,_instanceLoader,_resourceLoaderService,_saveModeUIPrefab,_parentUI,_cloudSaveStrategy, _localSaveStrategy);
            _purchasesResultPresenter.Initialize(_purchaseResultUI,_purchasesResultData,_parentUI,_resourceLoaderService);

            _purchaseService.OnPlayerBoughtNoAds += _purchasesResultPresenter.OpenResultPurchasedAds;
            _purchaseService.OnPlayerBought100Coins += _purchasesResultPresenter.OpenResultPurchasedCoins;
            _purchaseService.OnPlayerBought100Coins += _saveDataStrategy.AddAndRefreshCoins;
            _purchaseService.OnPlayerBoughtNoAds += _saveDataStrategy.AddAndRefreshAds;
            _shopUI.OnPlayerClickBuy100Coins += _purchaseService.Buy100Coins;
            _shopUI.OnPlayerClickBuyNoAds += _purchaseService.BuyNoAds;
        }

        private void OnDestroy()
        {
            _purchaseService.OnPlayerBoughtNoAds -= _purchasesResultPresenter.OpenResultPurchasedAds;
            _purchaseService.OnPlayerBought100Coins -= _purchasesResultPresenter.OpenResultPurchasedCoins;
            _purchaseService.OnPlayerBought100Coins -= _saveDataStrategy.AddAndRefreshCoins;
            _purchaseService.OnPlayerBoughtNoAds -= _saveDataStrategy.AddAndRefreshAds;
            _shopUI.OnPlayerClickBuy100Coins -= _purchaseService.Buy100Coins;
            _shopUI.OnPlayerClickBuyNoAds -= _purchaseService.BuyNoAds;
            _resourceLoaderService.UnloadAllResources();
            _purchaseService.Dispose();
            _saveDataStrategy.Dispose();
        }
    }
}
