using DSGameUtils;
using System;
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
        public UnityEvent<int> onWin;
        public UnityEvent onLose;
        [NonSerialized]
        public int playerActionCount;
        public UnityEvent<int> onPlayerAction;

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
            if (levelDef)
            {
                int stars = 1;
                if (playerActionCount <= levelDef.threeStarMaxActions)
                {
                    stars = Math.Max(levelDef.stars, 3);
                }
                else if (playerActionCount <= levelDef.twoStarMaxActions)
                {
                    stars = Math.Max(levelDef.stars, 2);
                }
                else
                {
                    stars = Math.Max(levelDef.stars, 1);
                }
                levelDef.stars = stars;
                onWin?.Invoke(stars);
            }
            stateMachine.SetNextState(winState);
            onWin?.Invoke(levelDef.stars);
        }
        public void Lose()
        {
            stateMachine.SetNextState(loseState);
            onLose?.Invoke();
        }
        public void PlayerAction()
        {
            onPlayerAction?.Invoke(playerActionCount++);
        }
    }
}
