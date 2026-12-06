using System;
using System.Collections.Generic;
using UnityEngine;

namespace WeightlessWayfare
{
    [Serializable]
    public class SaveData
    {
        public Dictionary<string, int> levelToStars = new Dictionary<string, int>();
    }
}
