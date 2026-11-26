using DSGameUtils;
using UnityEngine;
using UnityEngine.Events;
using WeightlessWayfare.EntityStates;

namespace WeightlessWayfare
{
    public class GameController : MonoBehaviour
    {
        public static GameController instance;
        public LevelDef levelDef;
        [Header("State Machine")]
        [SerializeField]
        private EntityStateMachine stateMachine;
        [SerializeField, SerializableType.RequiredType(typeof(EntityState), "WeightlessWayfare.EntityStates.GameController")]
        private SerializableType winState;
        [Space]
        [SerializeField, SerializableType.RequiredType(typeof(EntityState), "WeightlessWayfare.EntityStates.GameController")]
        private SerializableType loseState;
        [Header("Events")]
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
            stateMachine.SetNextState(winState);
        }
        public void Lose()
        {
            stateMachine.SetNextState(loseState);
        }
    }
}
