using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NpcCarryController : CharacterCarryController
{
    #region Map
    public virtual void ReturnToMap(BrainrotDumpPoint brainrotDump)
    {
        if (!HasBrainrot) return;
        var dropped = _currentBrainrot;
        _currentBrainrot.ReturnToMap(brainrotDump);

        _currentBrainrot = null;

    }
    #endregion
}
