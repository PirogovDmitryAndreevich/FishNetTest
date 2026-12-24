namespace Bloodsuckers.Scenarios
{
    public enum NpcTransitionsPriority
    {
        // High priority
        ToDeathTransition,
        ToShockTransition,
        ToExtractionBloodsTransition,
        ToAlertTransition,
        ShockToPatrolTransition,
        ToFleeTransition,
        AlertToIdleTransition,
        FleeToIdleTransition,
        PatrolToIdleTransition,
        IdleToPatrolTransition,
        // Low priority
    }
}
