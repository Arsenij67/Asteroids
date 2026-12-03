using UnityEngine;
using Asteroid.UI;
using Asteroid.Exit;
using Asteroid.Database;
using Asteroid.Generation;
using Cysharp.Threading.Tasks;
using Asteroid.Audio;

namespace Asteroid.BootstrapLoading
{
    public class BootstrapPresenter
    {
        private BootstrapUI _bootstrapUI;
        private IApplicationQuitter _applicationQuitter;
        private BootstrapSceneData _bootstrapSceneModel;
        private ShopSceneData _shopSceneData;
        private ISceneLoader _sceneLoader;
        private float _loadingProgress = 0;
        private ServicesReadyModel _servicesState;
        private IAudioService _audioLocator;

        public async void Initialize(IAudioService audioLocator, ServicesReadyModel servicesState, BootstrapUI bootstrapUI, IApplicationQuitter applicationQuitter, BootstrapSceneData bootstrapSceneModel, ShopSceneData shopSceneData, ISceneLoader sceneLoader)
        {
            _servicesState = servicesState; 
            _bootstrapSceneModel = bootstrapSceneModel;
            _bootstrapUI = bootstrapUI;
            _applicationQuitter = applicationQuitter;
            _audioLocator = audioLocator;
            _sceneLoader = sceneLoader;
            _shopSceneData = shopSceneData;
            _servicesState = servicesState;
            _bootstrapUI.OnPlayerClickButtonStart += OpenLoadedGameScene; 
            _bootstrapUI.OnPlayerClickButtonExit += _applicationQuitter.Quit;
            await TickLoading();
            await OpenSceneShop();
            _bootstrapUI.ActivateButtonStart();
            _audioLocator.PlayBackgroundMusic();
        }

        public async void OpenLoadedGameScene()
        {
            await _sceneLoader.SwitchSceneActivation(_bootstrapSceneModel.SceneGameName, true);
            await _sceneLoader.UnloadSceneAsync(_bootstrapSceneModel.StartSceneName);
        }

        public void Dispose()
        {
            _bootstrapUI.OnPlayerClickButtonStart -= OpenLoadedGameScene;
            _bootstrapUI.OnPlayerClickButtonExit -= _applicationQuitter.Quit;
            _bootstrapUI.Dispose();
        }

        private void UpdateBootstrapUI()
        {
            _bootstrapUI.UpdateSlider(_loadingProgress);
        }

        private UniTask OpenSceneShop()
        {
            return _sceneLoader.SwitchSceneActivation(_shopSceneData.StartSceneName, true);
        }

        private async UniTask TickLoading()
        {
            const int TICK_TIME_MILLISECONDS = 1300;
            while (_loadingProgress < _bootstrapSceneModel.finalProgressTasks)
            {
                _loadingProgress = _bootstrapSceneModel.UpdateProgress(
                _servicesState.AnalyticsReady, 
                _servicesState.RemoteConfigReady,
                _servicesState.GameLoaded,
                _servicesState.AdvertisementReady,
                _servicesState.PurchaseLoaded,
                _servicesState.CloudSaveLoaded,
                _servicesState.ShopLoaded,
                _servicesState.ServiceCheckerLoaded);
                UpdateBootstrapUI();
                await UniTask.Delay(TICK_TIME_MILLISECONDS);
            }
        }
    }
}
