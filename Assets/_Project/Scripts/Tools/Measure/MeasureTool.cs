using System;
using System.Collections.Generic;
using UnityEngine;
using Viewer.Core;

namespace Viewer.Tools.Measure
{
    /// <summary>
    /// The Measure tool. It owns no measuring logic itself: it holds the modes, keeps exactly one active
    /// (ActiveSlot, the same rule as the rail one level up) and forwards pointer events to it.
    /// </summary>
    public sealed class MeasureTool : ITool, IHasModes
    {
        private readonly IReadOnlyList<ModeDefinition> _modeDefinitions;
        private readonly Dictionary<ModeDefinition, IMeasureMode> _modes =
            new Dictionary<ModeDefinition, IMeasureMode>();
        private readonly ActiveSlot<IMeasureMode> _slot = new ActiveSlot<IMeasureMode>();

        public IReadOnlyList<ModeDefinition> ModeDefinitions => _modeDefinitions;
        public ModeDefinition ActiveModeDefinition { get; private set; }
        public IActivatable ActiveMode => _slot.Current;
        public event Action ActiveModeChanged;

        /// <param name="modeDefinitions">The panel's buttons, top to bottom. The first is the default mode.</param>
        public MeasureTool(IReadOnlyList<ModeDefinition> modeDefinitions)
        {
            _modeDefinitions = modeDefinitions;
            _slot.Changed += _ => ActiveModeChanged?.Invoke();
        }

        public bool IsRegistered(ModeDefinition definition) => _modes.ContainsKey(definition);

        public void Register(ModeDefinition definition, IMeasureMode mode) => _modes.Add(definition, mode);

        public void SelectMode(ModeDefinition definition)
        {
            if (definition == ActiveModeDefinition) return;

            if (!_modes.TryGetValue(definition, out var mode))
                throw new InvalidOperationException($"No measure mode registered for '{definition.id}'.");

            // Set before Activate, so ActiveModeChanged listeners already see the new definition.
            ActiveModeDefinition = definition;
            _slot.Activate(mode);
        }

        // Opening the tool always starts in the first mode (Custom).
        public void Enter() => SelectMode(_modeDefinitions[0]);

        // Closing the tool exits the active mode, which cancels its unfinished work.
        public void Exit()
        {
            ActiveModeDefinition = null;
            _slot.Deactivate();
        }

        // Pointer events go to the active mode; the mode decides what they mean.
        public bool OnPointerDown(Vector2 screenPosition) =>
            _slot.Current != null && _slot.Current.OnPointerDown(screenPosition);

        public void OnPointerDrag(Vector2 screenPosition) => _slot.Current?.OnPointerDrag(screenPosition);
        public void OnPointerUp(Vector2 screenPosition) => _slot.Current?.OnPointerUp(screenPosition);
        public void OnPointerMove(Vector2 screenPosition) => _slot.Current?.OnPointerMove(screenPosition);
    }
}