using System;

namespace Chikacc.Showcase.Mvp {
    public interface IDialogueModel {
        string CurrentSpeakerName { get; }
        string CurrentContent { get; }
        int CurrentIndex { get; }
        int TotalCount { get; }
        bool IsEmpty { get; }
        bool HasNext { get; }
        bool HasPrevious { get; }

        event Action<DialogueModelUpdateType> OnUpdated;

        bool GoToNext();
        bool GoToPrevious();
        bool GoToStart();
        bool GoToEnd();
        bool JumpTo(int index);
    }

    public enum DialogueModelUpdateType {
        Reset,
        CurrentIndexChanged
    }
}
