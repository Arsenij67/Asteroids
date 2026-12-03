using UnityEngine;

namespace Asteroid.Database
{
    public struct ServicesReadyModel
    {
        public bool AnalyticsReady { get; set; }
        public bool RemoteConfigReady { get; set; }
        public bool GameLoaded { get; set; }
        public bool AdvertisementReady { get; set; }
        public bool PurchaseLoaded { get; set; }
        public bool CloudSaveLoaded { get; set; }
        public bool ShopLoaded { get; set; }
        public bool ServiceCheckerLoaded { get; set; }
    }
}