using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Plays when a recap pile is full and about to restart from its first slot.
/// Implementations own the patients they receive and must destroy them when done.
/// To change the look, add a new subclass and swap the component on the RecapController object.
/// </summary>
public abstract class RecapClearEffect : MonoBehaviour
{
    public abstract IEnumerator Play(IReadOnlyList<RecapPatient> patients);
}
