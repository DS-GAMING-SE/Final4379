using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace WeightlessWayfare
{
    public static class LayerCatalog
    {
        public static int objectLayer = LayerMask.NameToLayer("Object");
        public static int objectMask = 1 << objectLayer;

        public static int playerLayer = LayerMask.NameToLayer("Player");
        public static int playerMask = 1 << playerLayer;
    }
}
