using BloodTargetComponent;
using Dreams.Features.NpcAnimatorController;
using Dreams.Features.NpcFieldOfViewSensor;
using Dreams.Features.NpcNavMeshMovement;
using Dreams.Features.NpcTriggerObserver;
using UnityEngine;

namespace Bloodsuckers.Scenarios
{
    [RequireComponent(typeof(NavMeshMovement), typeof(FieldOfViewGizmos), typeof(BloodTarget))]
    public sealed class NpcView : MonoBehaviour
    {
        [SerializeField] private BloodTarget _bloodTarget;
        [SerializeField] private FieldOfViewGizmos _fieldOfViewGizmos;
        [SerializeField] private NavMeshMovement _navMeshMovement;
        [SerializeField] private TriggerObserver _triggerObserver;
        [SerializeField] private NpcAnimator _animator;

        public BloodTarget BloodTarget => _bloodTarget;
        public FieldOfViewGizmos FieldOfView => _fieldOfViewGizmos;
        public INpcMovement NpcMovement => _navMeshMovement;
        public ITriggerObserver TriggerObserver => _triggerObserver;
        public INpcAnimator Animator => _animator;
    }
}