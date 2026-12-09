// ============================================================================
// TWEEN ENGINE: UI 패널 및 HUD 애니메이션을 위한 경량 트윈 시스템
// ============================================================================
const TweenEngine = (() => {
  const activeTweens = [];

  const Easing = {
    outBack: (t) => {
      const c1 = 1.70158;
      const c3 = c1 + 1;
      return 1 + c3 * Math.pow(t - 1, 3) + c1 * Math.pow(t - 1, 2);
    },
    outCubic: (t) => 1 - Math.pow(1 - t, 3),
    outElastic: (t) => {
      const c4 = (2 * Math.PI) / 3;
      return t === 0 ? 0 : t === 1 ? 1 : Math.pow(2, -10 * t) * Math.sin((t * 10 - 0.75) * c4) + 1;
    }
  };

  function to(target, duration, props, easeName = "outBack", onComplete = null) {
    const startValues = {};
    for (const key in props) {
      startValues[key] = target[key] !== undefined ? target[key] : 0;
    }
    activeTweens.push({
      target,
      duration,
      elapsed: 0,
      startValues,
      endValues: props,
      ease: Easing[easeName] || Easing.outCubic,
      onComplete
    });
  }

  function update(dt) {
    for (let i = activeTweens.length - 1; i >= 0; i--) {
      const tw = activeTweens[i];
      tw.elapsed += dt;
      const progress = Math.min(1, tw.elapsed / tw.duration);
      const eased = tw.ease(progress);

      for (const key in tw.endValues) {
        const s = tw.startValues[key];
        const e = tw.endValues[key];
        tw.target[key] = s + (e - s) * eased;
      }

      if (tw.target._el) {
        const sc = tw.target.scale !== undefined ? tw.target.scale : 1;
        const ty = tw.target.translateY !== undefined ? tw.target.translateY : 0;
        const op = tw.target.opacity !== undefined ? tw.target.opacity : 1;
        tw.target._el.style.transform = `translateY(${ty}px) scale(${sc})`;
        tw.target._el.style.opacity = op;
      }

      if (progress >= 1) {
        activeTweens.splice(i, 1);
        if (tw.onComplete) tw.onComplete();
      }
    }
  }

  // DOM 요소 팝인(Pop-in) 트윈 헬퍼
  function animatePanelIn(element) {
    const state = { _el: element, scale: 0.86, translateY: 24, opacity: 0 };
    element.style.opacity = "0";
    element.style.transform = "translateY(24px) scale(0.86)";
    to(state, 0.38, { scale: 1, translateY: 0, opacity: 1 }, "outBack");
  }

  // 버튼/텍스트 펄스 트윈
  function pulseElement(element) {
    const state = { _el: element, scale: 1.18, translateY: 0, opacity: 1 };
    to(state, 0.25, { scale: 1 }, "outElastic");
  }

  return { to, update, animatePanelIn, pulseElement };
})();
