using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class ShrinkRecapClearEffect : RecapClearEffect
{
    [SerializeField] private float shrinkDuration = 0.25f;
    [SerializeField] private float stagger = 0.01f;
    [SerializeField] private Ease ease = Ease.InBack;

    public override IEnumerator Play(IReadOnlyList<RecapPatient> patients)
    {
        Tween last = null;

        for (int i = 0; i < patients.Count; i++)
        {
            GameObject patient = patients[i].gameObject;
            last = patient.transform.DOScale(Vector3.zero, shrinkDuration)
                .SetDelay(i * stagger)
                .SetEase(ease)
                .SetLink(patient)
                .OnComplete(() => Destroy(patient));
        }

        // The last patient has the longest delay, so it finishes last.
        if (last != null)
            yield return last.WaitForCompletion();
    }
}
