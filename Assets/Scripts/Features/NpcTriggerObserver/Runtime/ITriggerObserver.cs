using System;
using UnityEngine;

namespace Dreams.Features.NpcTriggerObserver
{
    public interface ITriggerObserver
    {
        event Action<Collider> TriggerEnter;
        event Action<Collider> TriggerExit;
    }
}