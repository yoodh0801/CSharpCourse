// ============================================================================
// PROCEDURAL WEB AUDIO: 외부 오디오 파일 없이 타격감(Game Juice) 사운드 합성
// ============================================================================
const SoundFX = (() => {
  let ctx = null;

  function init() {
    if (!ctx) {
      const AudioCtx = window.AudioContext || window.webkitAudioContext;
      if (AudioCtx) ctx = new AudioCtx();
    }
  }

  function playTone(freqStart, freqEnd, duration, type = "sawtooth", gainVal = 0.12) {
    init();
    if (!ctx) return;
    if (ctx.state === "suspended") ctx.resume();

    const osc = ctx.createOscillator();
    const gain = ctx.createGain();
    osc.type = type;
    osc.frequency.setValueAtTime(freqStart, ctx.currentTime);
    osc.frequency.exponentialRampToValueAtTime(Math.max(20, freqEnd), ctx.currentTime + duration);

    gain.gain.setValueAtTime(gainVal, ctx.currentTime);
    gain.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + duration);

    osc.connect(gain);
    gain.connect(ctx.destination);
    osc.start();
    osc.stop(ctx.currentTime + duration);
  }

  return {
    shoot: () => playTone(520, 110, 0.09, "sawtooth", 0.1),
    hit: () => playTone(240, 60, 0.08, "square", 0.12),
    kill: () => playTone(180, 35, 0.22, "triangle", 0.18),
    buy: () => playTone(440, 880, 0.14, "sine", 0.12),
    hurt: () => playTone(150, 40, 0.25, "sawtooth", 0.18)
  };
})();
