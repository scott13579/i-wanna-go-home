public interface IEffect
{
    void Play();
    void Stop();
    bool IsPlaying { get; }
    string EffectKey { get; } // 유일한 키
}