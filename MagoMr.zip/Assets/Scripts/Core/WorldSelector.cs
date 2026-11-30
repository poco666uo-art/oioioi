using UnityEngine;
using UnityEngine.SceneManagement;

namespace MagoMR.Core
{
    public class WorldSelector : MonoBehaviour
    {
        public void LoadWorld(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName)) return;
            SceneManager.LoadScene(sceneName);
        }

        public void LoadStation() => LoadWorld("SpaceStation");
        public void LoadLounge() => LoadWorld("NightLounge");
        public void LoadPark() => LoadWorld("SocialPark");
        public void ReturnToBoot() => LoadWorld("Boot");
    }
}
