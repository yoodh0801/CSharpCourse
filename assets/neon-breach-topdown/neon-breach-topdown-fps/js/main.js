// ============================================================================
// CORE GAME LOOP & SCENE MANAGER: 타이틀 -> 게임 -> 상점 -> 결과 -> 게임 순환
// ============================================================================
(() => {
  const canvas = document.getElementById("gameCanvas");
  const ctx = canvas.getContext("2d");

  // UI 요소 캐싱
  const ui = {
    hud: document.getElementById("hud-layer"),
    hpBar: document.getElementById("hp-bar"),
    hpText: document.getElementById("hp-text"),
    stageText: document.getElementById("stage-text"),
    enemyCountText: document.getElementById("enemy-count-text"),
    goldText: document.getElementById("gold-text"),
    weaponText: document.getElementById("weapon-text"),

    sceneTitle: document.getElementById("scene-title"),
    panelTitle: document.getElementById("panel-title"),
    sceneShop: document.getElementById("scene-shop"),
    panelShop: document.getElementById("panel-shop"),
    shopGold: document.getElementById("shop-gold"),
    shopItems: document.getElementById("shop-items"),

    sceneResult: document.getElementById("scene-result"),
    panelResult: document.getElementById("panel-result"),
    resultTitle: document.getElementById("result-title"),
    resStage: document.getElementById("res-stage"),
    resKills: document.getElementById("res-kills"),
    resGold: document.getElementById("res-gold")
  };

  // 게임 상태 (State)
  const state = {
    scene: "TITLE", // TITLE | GAME | SHOP | RESULT
    stageIndex: 0,
    gold: 0,
    totalGoldEarned: 0,
    kills: 0,
    damageMultiplier: 1,
    ownedWeapons: new Set(["pistol"]),
    currentWeaponId: "pistol",

    // Game Juice 상태 (화면 흔들림, 히트스톱, 파티클, 잔상, 플로팅 텍스트)
    shakeTime: 0,
    shakeIntensity: 0,
    hitStopTimer: 0,
    muzzleFlash: 0,

    player: null,
    enemies: [],
    bullets: [],
    particles: [],
    shells: [],
    floatingTexts: [],
    obstacles: []
  };

  const input = {
    keys: {},
    mouse: { x: 512, y: 320, down: false }
  };

  // --------------------------------------------------------------------------
  // 장면 전환 (Scene Transitions + Tween 애니메이션)
  // --------------------------------------------------------------------------
  function switchScene(nextScene) {
    state.scene = nextScene;
    ui.hud.classList.add("hidden");
    ui.sceneTitle.classList.add("hidden");
    ui.sceneShop.classList.add("hidden");
    ui.sceneResult.classList.add("hidden");

    if (nextScene === "TITLE") {
      ui.sceneTitle.classList.remove("hidden");
      TweenEngine.animatePanelIn(ui.panelTitle);
    } else if (nextScene === "GAME") {
      ui.hud.classList.remove("hidden");
      startStage(state.stageIndex);
    } else if (nextScene === "SHOP") {
      ui.sceneShop.classList.remove("hidden");
      renderShop();
      TweenEngine.animatePanelIn(ui.panelShop);
    } else if (nextScene === "RESULT") {
      ui.sceneResult.classList.remove("hidden");
      renderResult();
      TweenEngine.animatePanelIn(ui.panelResult);
    }
  }

  function resetRun() {
    state.stageIndex = 0;
    state.gold = 0;
    state.totalGoldEarned = 0;
    state.kills = 0;
    state.damageMultiplier = 1;
    state.ownedWeapons = new Set(["pistol"]);
    state.currentWeaponId = "pistol";
    state.player = {
      x: 110,
      y: GAME_DATA.config.height / 2,
      radius: GAME_DATA.config.playerRadius,
      hp: GAME_DATA.config.playerMaxHp,
      maxHp: GAME_DATA.config.playerMaxHp,
      angle: 0,
      fireCooldown: 0,
      invuln: 0,
      recoilOffset: 0
    };
  }

  function startStage(idx) {
    const stageData = GAME_DATA.stages[idx % GAME_DATA.stages.length];
    const loopMultiplier = 1 + Math.floor(idx / GAME_DATA.stages.length) * 0.35;

    state.obstacles = stageData.obstacles;
    state.bullets = [];
    state.particles = [];
    state.shells = [];
    state.floatingTexts = [];

    // 플레이어 안전 위치 배치
    state.player.x = 95;
    state.player.y = GAME_DATA.config.height / 2;
    state.player.invuln = 1.0;

    // 적 스폰 (우측 영역 및 장애물 회피)
    state.enemies = [];
    const totalEnemies = Math.round(stageData.enemyCount * loopMultiplier);
    for (let i = 0; i < totalEnemies; i++) {
      let ex, ey, valid;
      let attempts = 0;
      do {
        valid = true;
        ex = 480 + Math.random() * 480;
        ey = 70 + Math.random() * (GAME_DATA.config.height - 140);
        const testCircle = { x: ex, y: ey, radius: 18 };
        for (const poly of state.obstacles) {
          if (SAT.circleVsPolygon(testCircle, poly)) {
            valid = false;
            break;
          }
        }
        attempts++;
      } while (!valid && attempts < 40);

      state.enemies.push({
        x: ex,
        y: ey,
        radius: 16,
        hp: Math.round(stageData.enemyHp * loopMultiplier),
        maxHp: Math.round(stageData.enemyHp * loopMultiplier),
        speed: stageData.enemySpeed,
        reward: stageData.rewardPerKill,
        hitFlash: 0,
        knockback: { x: 0, y: 0 }
      });
    }

    updateHUD();
  }

  // --------------------------------------------------------------------------
  // Game Juice 헬퍼 (카메라 쉐이크, 히트스톱, 파티클, 탄피, 데미지 텍스트)
  // --------------------------------------------------------------------------
  function addScreenShake(intensity, duration) {
    state.shakeIntensity = Math.max(state.shakeIntensity, intensity);
    state.shakeTime = Math.max(state.shakeTime, duration);
  }

  function spawnParticles(x, y, color, count, speedMax = 220) {
    for (let i = 0; i < count; i++) {
      const ang = Math.random() * Math.PI * 2;
      const spd = 40 + Math.random() * speedMax;
      state.particles.push({
        x,
        y,
        vx: Math.cos(ang) * spd,
        vy: Math.sin(ang) * spd,
        life: 0.25 + Math.random() * 0.25,
        maxLife: 0.5,
        size: 2 + Math.random() * 3.5,
        color
      });
    }
  }

  function spawnFloatingText(x, y, text, color = "#ffffff") {
    state.floatingTexts.push({
      x,
      y,
      text,
      color,
      life: 0.75,
      vy: -45
    });
  }

  // --------------------------------------------------------------------------
  // 전투 및 사격 처리
  // --------------------------------------------------------------------------
  function shootWeapon() {
    const p = state.player;
    const weapon = GAME_DATA.weapons[state.currentWeaponId];
    if (p.fireCooldown > 0) return;

    p.fireCooldown = weapon.fireRate;
    p.recoilOffset = weapon.recoil;
    state.muzzleFlash = 0.05;

    addScreenShake(weapon.recoil * 0.65, 0.08);
    SoundFX.shoot();

    // 탄피 배출 Juice
    const ejectAngle = p.angle + Math.PI / 2 + (Math.random() - 0.5) * 0.4;
    state.shells.push({
      x: p.x + Math.cos(p.angle) * 10,
      y: p.y + Math.sin(p.angle) * 10,
      vx: Math.cos(ejectAngle) * (70 + Math.random() * 50),
      vy: Math.sin(ejectAngle) * (70 + Math.random() * 50),
      rot: Math.random() * Math.PI,
      vRot: (Math.random() - 0.5) * 18,
      life: 0.6
    });

    for (let i = 0; i < weapon.pellets; i++) {
      const spreadAngle = p.angle + (Math.random() - 0.5) * weapon.spread;
      state.bullets.push({
        x: p.x + Math.cos(p.angle) * 22,
        y: p.y + Math.sin(p.angle) * 22,
        vx: Math.cos(spreadAngle) * weapon.bulletSpeed,
        vy: Math.sin(spreadAngle) * weapon.bulletSpeed,
        radius: 4,
        damage: Math.round(weapon.damage * state.damageMultiplier),
        color: weapon.color,
        life: 1.2
      });
    }
  }

  // --------------------------------------------------------------------------
  // 상점 및 결과 UI 렌더링
  // --------------------------------------------------------------------------
  function renderShop() {
    ui.shopGold.textContent = state.gold;
    ui.shopItems.innerHTML = "";

    GAME_DATA.shopItems.forEach((item) => {
      const card = document.createElement("div");
      card.className = "shop-card";

      const isOwnedWeapon = item.type === "weapon" && state.ownedWeapons.has(item.weaponId);
      const isEquipped = item.type === "weapon" && state.currentWeaponId === item.weaponId;
      const canAfford = state.gold >= item.cost;

      let btnLabel = `${item.cost} G 구매`;
      let disabled = !canAfford;

      if (isEquipped) {
        btnLabel = "장착 중";
        disabled = true;
      } else if (isOwnedWeapon) {
        btnLabel = "장착하기";
        disabled = false;
      }

      card.innerHTML = `
        <div class="shop-info">
          <h4>${item.name}</h4>
          <p>${item.desc}</p>
        </div>
        <button class="btn primary">${btnLabel}</button>
      `;

      const btn = card.querySelector("button");
      btn.disabled = disabled;
      btn.addEventListener("click", () => {
        if (isOwnedWeapon) {
          state.currentWeaponId = item.weaponId;
          SoundFX.buy();
          renderShop();
          return;
        }
        if (state.gold < item.cost) return;

        state.gold -= item.cost;
        SoundFX.buy();
        TweenEngine.pulseElement(ui.shopGold);

        if (item.id === "heal") {
          state.player.hp = Math.min(state.player.maxHp, state.player.hp + 50);
        } else if (item.id === "maxHp") {
          state.player.maxHp += 25;
          state.player.hp += 25;
        } else if (item.id === "damage") {
          state.damageMultiplier += 0.2;
        } else if (item.type === "weapon") {
          state.ownedWeapons.add(item.weaponId);
          state.currentWeaponId = item.weaponId;
        }
        renderShop();
      });

      ui.shopItems.appendChild(card);
    });
  }

  function renderResult() {
    const survived = state.player && state.player.hp > 0;
    ui.resultTitle.textContent = survived ? "작전 완수 (VICTORY)" : "전사 (KIA - GAME OVER)";
    ui.resStage.textContent = `STAGE ${state.stageIndex + 1}`;
    ui.resKills.textContent = `${state.kills} 명`;
    ui.resGold.textContent = `${state.totalGoldEarned} G`;
  }

  function updateHUD() {
    if (!state.player) return;
    const pct = Math.max(0, (state.player.hp / state.player.maxHp) * 100);
    ui.hpBar.style.width = `${pct}%`;
    ui.hpText.textContent = `${Math.ceil(state.player.hp)} / ${state.player.maxHp}`;
    ui.stageText.textContent = `STAGE ${state.stageIndex + 1}`;
    ui.enemyCountText.textContent = `ENEMIES: ${state.enemies.length}`;
    ui.goldText.textContent = `${state.gold} G`;
    ui.weaponText.textContent = GAME_DATA.weapons[state.currentWeaponId].name;
  }

  // --------------------------------------------------------------------------
  // 메인 업데이트 (SAT 충돌 해결 포함)
  // --------------------------------------------------------------------------
  function updateGame(dt) {
    if (state.hitStopTimer > 0) {
      state.hitStopTimer -= dt;
      return;
    }

    const p = state.player;
    p.fireCooldown = Math.max(0, p.fireCooldown - dt);
    p.invuln = Math.max(0, p.invuln - dt);
    p.recoilOffset = Math.max(0, p.recoilOffset - dt * 45);
    state.muzzleFlash = Math.max(0, state.muzzleFlash - dt);

    if (state.shakeTime > 0) {
      state.shakeTime -= dt;
      if (state.shakeTime <= 0) state.shakeIntensity = 0;
    }

    // 1. 플레이어 이동 및 조준
    let mx = 0, my = 0;
    if (input.keys["KeyW"] || input.keys["ArrowUp"]) my -= 1;
    if (input.keys["KeyS"] || input.keys["ArrowDown"]) my += 1;
    if (input.keys["KeyA"] || input.keys["ArrowLeft"]) mx -= 1;
    if (input.keys["KeyD"] || input.keys["ArrowRight"]) mx += 1;

    if (mx !== 0 || my !== 0) {
      const len = Math.hypot(mx, my);
      p.x += (mx / len) * GAME_DATA.config.playerBaseSpeed * dt;
      p.y += (my / len) * GAME_DATA.config.playerBaseSpeed * dt;
    }

    p.angle = Math.atan2(input.mouse.y - p.y, input.mouse.x - p.x);

    // 화면 경계 제한
    p.x = Math.max(p.radius, Math.min(GAME_DATA.config.width - p.radius, p.x));
    p.y = Math.max(p.radius, Math.min(GAME_DATA.config.height - p.radius, p.y));

    // SAT: 플레이어 vs 볼록 다각형 장애물 충돌 해소
    for (const poly of state.obstacles) {
      const res = SAT.circleVsPolygon(p, poly);
      if (res) {
        p.x += res.mtv.x;
        p.y += res.mtv.y;
      }
    }

    if (input.mouse.down) shootWeapon();

    // 2. 탄환 업데이트 및 SAT 충돌 판정
    for (let i = state.bullets.length - 1; i >= 0; i--) {
      const b = state.bullets[i];
      b.x += b.vx * dt;
      b.y += b.vy * dt;
      b.life -= dt;

      if (
        b.life <= 0 ||
        b.x < 0 || b.x > GAME_DATA.config.width ||
        b.y < 0 || b.y > GAME_DATA.config.height
      ) {
        state.bullets.splice(i, 1);
        continue;
      }

      // SAT: 탄환 vs 장애물
      let hitWall = false;
      for (const poly of state.obstacles) {
        const res = SAT.circleVsPolygon(b, poly);
        if (res) {
          spawnParticles(b.x, b.y, b.color, 6, 140);
          hitWall = true;
          break;
        }
      }
      if (hitWall) {
        state.bullets.splice(i, 1);
        continue;
      }

      // SAT: 탄환 vs 적
      for (let j = state.enemies.length - 1; j >= 0; j--) {
        const e = state.enemies[j];
        const hit = SAT.circleVsCircle(b, e);
        if (hit) {
          e.hp -= b.damage;
          e.hitFlash = 0.09;
          const bSpeed = Math.hypot(b.vx, b.vy) || 1;
          e.knockback.x += (b.vx / bSpeed) * 190;
          e.knockback.y += (b.vy / bSpeed) * 190;

          spawnParticles(b.x, b.y, "#f43f5e", 8, 180);
          spawnFloatingText(e.x, e.y - 18, `-${b.damage}`, "#fde047");
          SoundFX.hit();

          state.bullets.splice(i, 1);

          if (e.hp <= 0) {
            state.kills++;
            state.gold += e.reward;
            state.totalGoldEarned += e.reward;
            state.hitStopTimer = 0.025; // 처치 시 짧은 히트스톱 Juice
            addScreenShake(7, 0.14);
            spawnParticles(e.x, e.y, "#fb7185", 20, 260);
            spawnFloatingText(e.x, e.y - 24, `+${e.reward} G`, "#fbbf24");
            SoundFX.kill();
            TweenEngine.pulseElement(ui.goldText);
            state.enemies.splice(j, 1);
          }
          updateHUD();
          break;
        }
      }
    }

    // 3. 적 AI 추적 및 SAT 충돌 해결
    for (let i = 0; i < state.enemies.length; i++) {
      const e = state.enemies[i];
      e.hitFlash = Math.max(0, e.hitFlash - dt);

      const dx = p.x - e.x;
      const dy = p.y - e.y;
      const dist = Math.hypot(dx, dy) || 1;

      e.x += ((dx / dist) * e.speed + e.knockback.x) * dt;
      e.y += ((dy / dist) * e.speed + e.knockback.y) * dt;
      e.knockback.x *= Math.pow(0.05, dt);
      e.knockback.y *= Math.pow(0.05, dt);

      // 적 간 SAT 밀어내기
      for (let j = i + 1; j < state.enemies.length; j++) {
        const sep = SAT.circleVsCircle(e, state.enemies[j]);
        if (sep) {
          e.x += sep.mtv.x * 0.5;
          e.y += sep.mtv.y * 0.5;
          state.enemies[j].x -= sep.mtv.x * 0.5;
          state.enemies[j].y -= sep.mtv.y * 0.5;
        }
      }

      // 적 vs 장애물 SAT 해소
      for (const poly of state.obstacles) {
        const res = SAT.circleVsPolygon(e, poly);
        if (res) {
          e.x += res.mtv.x;
          e.y += res.mtv.y;
        }
      }

      // 적 vs 플레이어 SAT 충돌
      const pHit = SAT.circleVsCircle(p, e);
      if (pHit) {
        p.x += pHit.mtv.x * 0.6;
        p.y += pHit.mtv.y * 0.6;
        e.x -= pHit.mtv.x * 0.4;
        e.y -= pHit.mtv.y * 0.4;

        if (p.invuln <= 0) {
          p.hp -= 18;
          p.invuln = 0.65;
          addScreenShake(10, 0.2);
          spawnParticles(p.x, p.y, "#ef4444", 14, 200);
          spawnFloatingText(p.x, p.y - 22, "-18 HP", "#ef4444");
          SoundFX.hurt();
          updateHUD();

          if (p.hp <= 0) {
            switchScene("RESULT");
            return;
          }
        }
      }
    }

    // 4. 파티클, 탄피, 플로팅 텍스트 업데이트
    for (let i = state.particles.length - 1; i >= 0; i--) {
      const pt = state.particles[i];
      pt.x += pt.vx * dt;
      pt.y += pt.vy * dt;
      pt.vx *= 0.92;
      pt.vy *= 0.92;
      pt.life -= dt;
      if (pt.life <= 0) state.particles.splice(i, 1);
    }

    for (let i = state.shells.length - 1; i >= 0; i--) {
      const sh = state.shells[i];
      sh.x += sh.vx * dt;
      sh.y += sh.vy * dt;
      sh.vx *= 0.88;
      sh.vy *= 0.88;
      sh.rot += sh.vRot * dt;
      sh.life -= dt;
      if (sh.life <= 0) state.shells.splice(i, 1);
    }

    for (let i = state.floatingTexts.length - 1; i >= 0; i--) {
      const ft = state.floatingTexts[i];
      ft.y += ft.vy * dt;
      ft.life -= dt;
      if (ft.life <= 0) state.floatingTexts.splice(i, 1);
    }

    // 5. 스테이지 클리어 판정 -> 상점(SHOP) 장면 전환
    if (state.enemies.length === 0) {
      switchScene("SHOP");
    }
  }

  // --------------------------------------------------------------------------
  // 렌더링 (탑뷰 전술 그래픽 + SAT 폴리곤 시각화)
  // --------------------------------------------------------------------------
  function render() {
    ctx.save();
    ctx.fillStyle = "#0d1219";
    ctx.fillRect(0, 0, GAME_DATA.config.width, GAME_DATA.config.height);

    // 카메라 쉐이크 적용
    if (state.shakeIntensity > 0) {
      const sx = (Math.random() - 0.5) * state.shakeIntensity * 2;
      const sy = (Math.random() - 0.5) * state.shakeIntensity * 2;
      ctx.translate(sx, sy);
    }

    // 전술 그리드 배경
    ctx.strokeStyle = "#161f2c";
    ctx.lineWidth = 1;
    const gridSize = 48;
    for (let x = 0; x < GAME_DATA.config.width; x += gridSize) {
      ctx.beginPath();
      ctx.moveTo(x, 0);
      ctx.lineTo(x, GAME_DATA.config.height);
      ctx.stroke();
    }
    for (let y = 0; y < GAME_DATA.config.height; y += gridSize) {
      ctx.beginPath();
      ctx.moveTo(0, y);
      ctx.lineTo(GAME_DATA.config.width, y);
      ctx.stroke();
    }

    if (state.scene === "TITLE") {
      ctx.restore();
      return;
    }

    // 탄피 렌더링
    for (const sh of state.shells) {
      ctx.save();
      ctx.translate(sh.x, sh.y);
      ctx.rotate(sh.rot);
      ctx.fillStyle = `rgba(251, 191, 36, ${Math.min(1, sh.life * 2)})`;
      ctx.fillRect(-3, -1.5, 6, 3);
      ctx.restore();
    }

    // SAT 볼록 다각형 장애물 렌더링
    for (const poly of state.obstacles) {
      ctx.beginPath();
      ctx.moveTo(poly[0].x, poly[0].y);
      for (let i = 1; i < poly.length; i++) {
        ctx.lineTo(poly[i].x, poly[i].y);
      }
      ctx.closePath();
      ctx.fillStyle = "#1e293b";
      ctx.fill();
      ctx.lineWidth = 2;
      ctx.strokeStyle = "#38bdf8";
      ctx.stroke();
    }

    // 적 렌더링
    for (const e of state.enemies) {
      ctx.save();
      ctx.translate(e.x, e.y);

      // 그림자
      ctx.fillStyle = "rgba(0,0,0,0.35)";
      ctx.beginPath();
      ctx.arc(3, 4, e.radius, 0, Math.PI * 2);
      ctx.fill();

      // 본체
      ctx.fillStyle = e.hitFlash > 0 ? "#ffffff" : "#f43f5e";
      ctx.beginPath();
      ctx.arc(0, 0, e.radius, 0, Math.PI * 2);
      ctx.fill();

      // 적 체력바
      const hpRatio = Math.max(0, e.hp / e.maxHp);
      ctx.fillStyle = "#0f172a";
      ctx.fillRect(-16, -24, 32, 4);
      ctx.fillStyle = "#fb7185";
      ctx.fillRect(-16, -24, 32 * hpRatio, 4);
      ctx.restore();
    }

    // 플레이어 렌더링
    if (state.player) {
      const p = state.player;
      ctx.save();
      ctx.translate(p.x, p.y);

      // 조준 레이저 사이트
      ctx.strokeStyle = "rgba(56, 189, 248, 0.22)";
      ctx.lineWidth = 1.5;
      ctx.beginPath();
      ctx.moveTo(0, 0);
      ctx.lineTo(Math.cos(p.angle) * 260, Math.sin(p.angle) * 260);
      ctx.stroke();

      ctx.rotate(p.angle);

      // 총기 반동 표현
      const gunX = 10 - p.recoilOffset;
      ctx.fillStyle = "#94a3b8";
      ctx.fillRect(gunX, -4, 16, 8);

      // 총구 화염 (Muzzle Flash)
      if (state.muzzleFlash > 0) {
        ctx.fillStyle = "#fef08a";
        ctx.beginPath();
        ctx.arc(gunX + 20, 0, 8, 0, Math.PI * 2);
        ctx.fill();
      }

      // 플레이어 본체
      ctx.globalAlpha = p.invuln > 0 && Math.floor(p.invuln * 16) % 2 === 0 ? 0.45 : 1;
      ctx.fillStyle = "#38bdf8";
      ctx.beginPath();
      ctx.arc(0, 0, p.radius, 0, Math.PI * 2);
      ctx.fill();
      ctx.lineWidth = 2.5;
      ctx.strokeStyle = "#e0f2fe";
      ctx.stroke();

      ctx.restore();
    }

    // 탄환 렌더링
    for (const b of state.bullets) {
      ctx.fillStyle = b.color;
      ctx.beginPath();
      ctx.arc(b.x, b.y, b.radius, 0, Math.PI * 2);
      ctx.fill();
    }

    // 파티클 렌더링
    for (const pt of state.particles) {
      ctx.globalAlpha = Math.max(0, pt.life / pt.maxLife);
      ctx.fillStyle = pt.color;
      ctx.fillRect(pt.x - pt.size / 2, pt.y - pt.size / 2, pt.size, pt.size);
    }
    ctx.globalAlpha = 1;

    // 플로팅 텍스트 렌더링
    ctx.font = "bold 13px sans-serif";
    ctx.textAlign = "center";
    for (const ft of state.floatingTexts) {
      ctx.globalAlpha = Math.min(1, ft.life * 1.5);
      ctx.fillStyle = ft.color;
      ctx.fillText(ft.text, ft.x, ft.y);
    }
    ctx.globalAlpha = 1;

    ctx.restore();
  }

  // --------------------------------------------------------------------------
  // 이벤트 바인딩 & 루프 실행
  // --------------------------------------------------------------------------
  window.addEventListener("keydown", (e) => { input.keys[e.code] = true; });
  window.addEventListener("keyup", (e) => { input.keys[e.code] = false; });

  canvas.addEventListener("mousemove", (e) => {
    const rect = canvas.getBoundingClientRect();
    input.mouse.x = (e.clientX - rect.left) * (canvas.width / rect.width);
    input.mouse.y = (e.clientY - rect.top) * (canvas.height / rect.height);
  });
  canvas.addEventListener("mousedown", () => { input.mouse.down = true; });
  window.addEventListener("mouseup", () => { input.mouse.down = false; });

  // 버튼 이벤트 (타이틀 -> 게임 -> 상점 -> 결과 -> 게임 흐름)
  document.getElementById("btn-start").addEventListener("click", () => {
    resetRun();
    switchScene("GAME");
  });

  document.getElementById("btn-next-stage").addEventListener("click", () => {
    state.stageIndex++;
    if (state.stageIndex >= GAME_DATA.stages.length) {
      // 모든 기본 스테이지 클리어 시 결과 장면으로 이동 (결과에서 재시작 시 다시 게임 루프)
      state.stageIndex = GAME_DATA.stages.length - 1;
      switchScene("RESULT");
    } else {
      switchScene("GAME");
    }
  });

  document.getElementById("btn-restart").addEventListener("click", () => {
    resetRun();
    switchScene("GAME");
  });

  document.getElementById("btn-to-title").addEventListener("click", () => {
    switchScene("TITLE");
  });

  let lastTime = performance.now();
  function loop(now) {
    const dt = Math.min(0.05, (now - lastTime) / 1000);
    lastTime = now;

    TweenEngine.update(dt);
    if (state.scene === "GAME") {
      updateGame(dt);
    }
    render();
    requestAnimationFrame(loop);
  }

  // 초기 타이틀 장면 활성화
  switchScene("TITLE");
  requestAnimationFrame(loop);
})();
