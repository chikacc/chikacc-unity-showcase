using System;

namespace Chikacc.Showcase.Mvp {
    public interface IDialogueView {
        event Action OnNextClicked;
        event Action OnPreviousClicked;

        void UpdateDisplay(string speakerName, string content);
    }
}
