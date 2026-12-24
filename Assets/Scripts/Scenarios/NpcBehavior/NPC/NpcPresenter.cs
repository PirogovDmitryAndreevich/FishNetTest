using Dreams.Features.NpcPanicController;
using System;
using UnityEngine;

namespace Bloodsuckers.Scenarios
{
    public class NpcPresenter : IDisposable
    {
        private readonly NpcModel _model;
        private readonly NpcView _view;
        private readonly StateMachine _stateMachine;
        private readonly IThreatPositionProvider _threatPositionProvider;
        private readonly IPanicController _panicController;

        public NpcView NpcView => _view;

        public NpcPresenter(
            NpcModel model,
            NpcView view,
            StateMachine stateMachine,
            IThreatPositionProvider threatPositionProvider,
            IPanicController panicController)
        {
            _model = model;
            _view = view;
            _stateMachine = stateMachine;
            _threatPositionProvider = threatPositionProvider;
            _panicController = panicController;
        }

        public void Dispose()
        {
            _threatPositionProvider.Dispose();
        }

        public void Update()
        {
            _view.FieldOfView.TrySeeTargets();
            _stateMachine.Update();

            _model.IsPanic = _panicController.IsPanicked;
            _model.PanicLevel = _panicController.PanicLevel;
        }
    }
}