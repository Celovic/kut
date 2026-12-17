using System;

namespace Kut.Combat
{
    /// <summary>
    /// QTE zamanlayıcısı (Unity'den bağımsız, test edilebilir). Sırayla tuş ister; yanlış tuş ya da süre dolması = başarısız.
    /// Tuşlar arasında kısa bir "boşluk" vardır (animasyon), bu sırada basılan tuş sayılmaz (ezbere basmayı önler).
    /// </summary>
    public sealed class FinisherRunner
    {
        public enum Result { Running, Success, Failed }

        public FinisherData Data { get; private set; }
        public int Index { get; private set; }
        public float PromptTime { get; private set; }      // mevcut istemde geçen süre
        public bool InGap { get; private set; }
        public Result State { get; private set; } = Result.Failed;

        public bool IsRunning => State == Result.Running;
        public QteButton Expected => Data.Sequence[Index];
        /// <summary>0..1 kalan süre (gösterge için).</summary>
        public float TimeLeft01 => InGap ? 1f : 1f - PromptTime / Data.TimePerPrompt;

        public event Action<int, QteButton> Prompted;     // yeni tuş isteği
        public event Action<int> Hit;                     // doğru tuş
        public event Action<Result> Finished;

        float _gapLeft;

        public void Begin(FinisherData d)
        {
            Data = d; Index = 0; PromptTime = 0f; InGap = false; State = Result.Running;
            if (d.Sequence == null || d.Sequence.Length == 0) { End(Result.Success); return; }
            Prompted?.Invoke(0, Expected);
        }

        public void Press(QteButton b)
        {
            if (!IsRunning || InGap) return;
            if (b != Expected) { End(Result.Failed); return; }
            Hit?.Invoke(Index);
            Index++;
            if (Index >= Data.Sequence.Length) { End(Result.Success); return; }
            InGap = true; _gapLeft = Data.Gap; PromptTime = 0f;
        }

        public void Tick(float dt)
        {
            if (!IsRunning) return;
            if (InGap)
            {
                _gapLeft -= dt;
                if (_gapLeft <= 0f) { InGap = false; PromptTime = 0f; Prompted?.Invoke(Index, Expected); }
                return;
            }
            PromptTime += dt;
            if (PromptTime >= Data.TimePerPrompt) End(Result.Failed);
        }

        public void Abort() { if (IsRunning) End(Result.Failed); }

        void End(Result r) { State = r; Finished?.Invoke(r); }
    }
}
