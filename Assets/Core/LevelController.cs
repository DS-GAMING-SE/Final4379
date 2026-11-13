using DSGameUtils;
using UnityEngine;
using UnityEngine.Events;

namespace WeightlessWayfare
{
    public class LevelController : MonoBehaviour
    {
        public static LevelController instance;
        public LevelDef levelDef;

        public UnityEvent onWin;
        public UnityEvent onLose;

        private void OnEnable()
        {
            Util.SetSingleton(this, ref instance);
        }

        private void OnDisable()
        {
            Util.UnsetSingleton(this, ref instance);
        }

        public void Win()
        {

        }
        public void Lose()
        {

        }
    }
}
