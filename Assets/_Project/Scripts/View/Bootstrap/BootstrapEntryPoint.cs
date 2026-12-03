using Asteroid.Audio;
using Asteroid.Database;
using Asteroid.Database.Connection;
using Asteroid.Exit;
using Asteroid.Services.Analytics;
using Asteroid.Services.IAP;
using Asteroid.Services.RemoteConfig;
using Asteroid.Services.UnityAdvertisement;
using Asteroid.UI;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;
using Asteroid.BootstrapLoading;

namespace Asteroid.Generation
{
    public class BootstrapEntryPoint : MonoBehaviour
    {
        [SerializeField] private BootstrapUI _bootstrapUI;
        [SerializeField] private AudioData _audioData;
        [SerializeField] private ushort _poolSize = 1;

        [Inject] private List<UniTask> _loadingTasks;
        [Inject] private BootstrapPresenter _bootstrapPresenter;
        [Inject] private ServicesReadyModel _servicesReadyModel;
        [Inject] private ISceneLoader _sceneLoader;
        [Inject] private IAnalytics _analytics;
        [Inject] private IAdvertisementService _advertisementService;
        [Inject] private IRemoteConfigService _remoteConfigService;
        [Inject] private BootstrapSceneData _bootstrapSceneModel;
        [Inject] private ShopSceneData _shopData;
        [Inject] private IPurchasingService _purchasingService;
        [Inject] private DataSave _dataForSave;
        [Inject] private IApplicationQuitter _applicationQuitter;
        [Inject] private IRemoteSavable _remoteSave;
        [Inject] private WIFIConnector  _WIFIConnector;
        [Inject] private IInstanceCreator _instanceCreator;
        [Inject] private IResourceLoader _resourceLoader;
        [Inject] private IAudioService _audioLocator;
        [Inject] private IServiceDependencyChecker _serviceDependencyChecker;

        public async void Awake()
        {
            _bootstrapPresenter.Initialize(_servicesReadyModel, _bootstrapUI,_applicationQuitter,_bootstrapSceneModel,_shopData,_sceneLoader);
            _bootstrapUI.Initialize();
             await CheckServiceDependencies();
            _loadingTasks.Add(PrepareAdvertisementAsync());
            _loadingTasks.Add(PrepareAnalyticsAsync());
            _loadingTasks.Add(PrepareShopSceneAsync());
            _loadingTasks.Add(PrepareRemoteConfigAsync());
            _loadingTasks.Add(PreparePurchasingAsync());
            _loadingTasks.Add(PrepareCloudSaveServiceAsync());
            await UniTask.WhenAll(_loadingTasks);

            _audioLocator.Initialize(_audioData, _instanceCreator,_resourceLoader, _poolSize);
            _audioLocator.PlayBackgroundMusic();
            _bootstrapUI.ActivateButtonStart();
        }

        private void OnDestroy()
        {
            _bootstrapUI.OnPlayerClickButtonStart -= _bootstrapPresenter.OpenLoadedGameScene;
            _bootstrapUI.OnPlayerClickButtonExit -= _applicationQuitter.Quit;
            _bootstrapUI.Dispose();
            _sceneLoader.UnloadScene(_shopData.StartSceneName);
            _audioLocator.Dispose();
        }

        private async UniTask PrepareShopSceneAsync()
        {
             await _sceneLoader.LoadSceneAdditiveAsync(_shopData.StartSceneName,false);
            _servicesReadyModel.ShopLoaded = true;
        }

        private async UniTask PrepareAdvertisementAsync()
        {
            await _advertisementService.Initialize(false,_dataForSave);
            _servicesReadyModel.AdvertisementReady = true;
        }

        private async UniTask PrepareAnalyticsAsync()
        {
            await _analytics.Initialize(_serviceDependencyChecker.IsAvailable);
            _servicesReadyModel.AnalyticsReady = true;
        }

        private async void PrepareGameScene()
        {
            await _sceneLoader.LoadSceneAsync(_bootstrapSceneModel.SceneGameName, false).ContinueWith(_bootstrapPresenter.OpenLoadedGameScene);
            _servicesReadyModel.GameLoaded = true;
        }

        private async UniTask PrepareRemoteConfigAsync()
        {
            await _remoteConfigService.Initialize(_serviceDependencyChecker.IsAvailable,_WIFIConnector);
            _servicesReadyModel.RemoteConfigReady = true;
        }

        private async UniTask PreparePurchasingAsync()
        { 
            await _purchasingService.Initialize();
            _servicesReadyModel.RemoteConfigReady = true;
        }

        private async UniTask PrepareCloudSaveServiceAsync()
        { 
            await _remoteSave.Initialize(_dataForSave,_WIFIConnector);
            _servicesReadyModel.CloudSaveLoaded = true;
        }

        private async UniTask CheckServiceDependencies()
        {
            await _serviceDependencyChecker.CheckAndFixDependenciesAsync();
            if (!_serviceDependencyChecker.IsAvailable)
            {
                Debug.LogError($"Error init firebase {_serviceDependencyChecker.ErrorStatus}");
            }
            _servicesReadyModel.ServiceCheckerLoaded = true;
        }
    }
}