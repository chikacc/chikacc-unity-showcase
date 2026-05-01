using System;
using UnityEngine;

namespace Chikacc.Showcase.Mvp {
    [CreateAssetMenu(menuName = "Chikacc/Showcase/MVP/Dialogue Model", fileName = "DialogueModel")]
    public sealed class DialogueModelAsset : ScriptableObject, IDialogueModel {
        [SerializeField] DialogueEntry[] _entries;

        int _currentIndex;

        public string CurrentSpeakerName =>
            IsValidIndex(CurrentIndex) ? _entries[CurrentIndex].SpeakerName : string.Empty;

        public string CurrentContent =>
            IsValidIndex(CurrentIndex) ? _entries[CurrentIndex].Content : string.Empty;

        public int CurrentIndex {
            get => _currentIndex;
            private set {
                if (value == _currentIndex) return;
                _currentIndex = value;
                NotifyUpdated(DialogueModelUpdateType.CurrentIndexChanged);
            }
        }

        public int TotalCount => _entries.Length;
        public bool IsEmpty => TotalCount == 0;
        public bool HasNext => CurrentIndex < TotalCount - 1;
        public bool HasPrevious => CurrentIndex > 0;

        public event Action<DialogueModelUpdateType>? OnUpdated;

#if UNITY_EDITOR
        void Reset() {
            _entries = Array.Empty<DialogueEntry>();
            NotifyUpdated(DialogueModelUpdateType.Reset);
        }

        void OnEnable() {
            UnityEditor.EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        void OnDisable() {
            UnityEditor.EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
        }

        void OnPlayModeStateChanged(UnityEditor.PlayModeStateChange state) {
            switch (state) {
                case UnityEditor.PlayModeStateChange.ExitingEditMode:
                    _currentIndex = 0;
                    NotifyUpdated(DialogueModelUpdateType.Reset);
                    break;
            }
        }
#endif

        public bool GoToNext() {
            if (IsValidIndex(CurrentIndex + 1)) {
                CurrentIndex++;
                return true;
            }

            return false;
        }

        public bool GoToPrevious() {
            if (IsValidIndex(CurrentIndex - 1)) {
                CurrentIndex--;
                return true;
            }

            return false;
        }

        public bool GoToStart() {
            if (IsValidIndex(0)) {
                CurrentIndex = 0;
                return true;
            }

            return false;
        }

        public bool GoToEnd() {
            if (IsValidIndex(_entries.Length - 1)) {
                CurrentIndex = _entries.Length - 1;
                return true;
            }

            return false;
        }

        public bool JumpTo(int index) {
            if (IsValidIndex(index)) {
                CurrentIndex = index;
                return true;
            }

            return false;
        }

        bool IsValidIndex(int index) => index >= 0 && index < _entries.Length;
        void NotifyUpdated(DialogueModelUpdateType updateType) => OnUpdated?.Invoke(updateType);
    }
}
