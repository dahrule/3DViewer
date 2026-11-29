using System;
using System.Collections.Generic;
using UnityEngine;
using Viewer.Core;

namespace Viewer.Tools.Measure
{
    /// <summary>
    /// The Measure tool. It owns no measuring logic itself: it holds the modes, keeps exactly one active,
    /// and forwards pointer events to it. Switching mode closes the old mode first, so it can cancel
    /// unfinished work (the same rule ToolController follows for tools).
    /// </summary>
    public sealed class MeasureTool : ITool, IHasModes
    {
        private readonly List<ModeDefinition> _modeDefinitions;
        private readonly Dictionary<ModeDefinition, IMeasureMode> _modes = new Dictionary<ModeDefinition, IMeasureMode>();
        private IMeasureMode _activeMode;

        /// <summary>The panel's buttons, top to bottom.</summary>
        public IReadOnlyList<ModeDefinition> ModeDefinitions
        {
            get { return _modeDefinitions; }
        }

        public ModeDefinition ActiveModeDefinition { get; private set; }

        /// <summary>The active mode object; the panel checks it for a message.</summary>
        public IActivatable ActiveMode
        {
            get { return _activeMode; }
        }

        /// <summary>Raised after the mode has changed, so the panel can update its highlight and message.</summary>
        public event Action ActiveModeChanged;

        /// <param name="modeDefinitions">The panel's buttons, top to bottom. The first is the default mode.</param>
        public MeasureTool(IReadOnlyList<ModeDefinition> modeDefinitions)
        {
            if (modeDefinitions == null || modeDefinitions.Count == 0)
            {
                throw new ArgumentException("The Measure tool needs at least one mode. Fill Tool_Measure's Modes list.");
            }

            // A copy: the tool's list can't change if the asset is edited later.
            _modeDefinitions = new List<ModeDefinition>(modeDefinitions);
        }

        public void Register(ModeDefinition definition, IMeasureMode mode)
        {
            _modes.Add(definition, mode);
        }

        public void SelectMode(ModeDefinition definition)
        {
            // Clicking the mode that is already active does nothing.
            if (definition == ActiveModeDefinition)
            {
                return;
            }

            IMeasureMode next;
            if (!_modes.TryGetValue(definition, out next))
            {
                throw new InvalidOperationException("No measure mode registered for '" + definition.id + "'.");
            }

            // 1. Close the old mode first, so it cancels its unfinished work.
            if (_activeMode != null)
            {
                _activeMode.Exit();
            }

            // 2. Switch.
            ActiveModeDefinition = definition;
            _activeMode = next;

            // 3. Open the new mode.
            _activeMode.Enter();

            // 4. Tell the panel.
            RaiseActiveModeChanged();
        }

        // Opening the tool always starts in the first mode (Custom).
        public void Enter()
        {
            SelectMode(_modeDefinitions[0]); //default mode is first in modes array.
        }

        // Closing the tool closes the active mode, which cancels its unfinished work.
        public void Exit()
        {
            if (_activeMode == null)
            {
                return;
            }

            _activeMode.Exit();
            _activeMode = null;
            ActiveModeDefinition = null;
            RaiseActiveModeChanged();
        }

        // Pointer events go to the active mode; the mode decides what they mean.
        public bool OnPointerDown(Vector2 screenPosition)
        {
            if (_activeMode == null)
            {
                return false;
            }

            return _activeMode.OnPointerDown(screenPosition);
        }

        public void OnPointerDrag(Vector2 screenPosition)
        {
            if (_activeMode != null)
            {
                _activeMode.OnPointerDrag(screenPosition);
            }
        }

        public void OnPointerUp(Vector2 screenPosition)
        {
            if (_activeMode != null)
            {
                _activeMode.OnPointerUp(screenPosition);
            }
        }

        public void OnPointerMove(Vector2 screenPosition)
        {
            if (_activeMode != null)
            {
                _activeMode.OnPointerMove(screenPosition);
            }
        }

        private void RaiseActiveModeChanged()
        {
            if (ActiveModeChanged != null)
            {
                ActiveModeChanged();
            }
        }
    }
}