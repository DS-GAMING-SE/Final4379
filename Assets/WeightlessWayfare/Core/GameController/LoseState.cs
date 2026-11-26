using UnityEngine;
using WeightlessWayfare.EntityStates;

namespace WeightlessWayfare.EntityStates.GameController
{
    public class LoseState : EntityState
    {
        public override void OnEnter()
        {
            base.OnEnter();
            Debug.Log("STATE: Lose");
        }
    }
}
