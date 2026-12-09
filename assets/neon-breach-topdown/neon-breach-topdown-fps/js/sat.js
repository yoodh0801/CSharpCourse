// ============================================================================
// SAT PHYSICS ENGINE: 분리축 이론(Separating Axis Theorem) 기반 충돌 및 MTV 해소
// ============================================================================
const SAT = (() => {
  function dot(a, b) {
    return a.x * b.x + a.y * b.y;
  }

  function normalize(v) {
    const len = Math.hypot(v.x, v.y);
    return len === 0 ? { x: 0, y: 0 } : { x: v.x / len, y: v.y / len };
  }

  // 다각형의 모든 변에 대한 법선(분리축 후보) 추출
  function getPolygonAxes(vertices) {
    const axes = [];
    for (let i = 0; i < vertices.length; i++) {
      const p1 = vertices[i];
      const p2 = vertices[(i + 1) % vertices.length];
      const edge = { x: p2.x - p1.x, y: p2.y - p1.y };
      axes.push(normalize({ x: -edge.y, y: edge.x }));
    }
    return axes;
  }

  // 다각형을 특정 축에 투영하여 [min, max] 반환
  function projectPolygon(vertices, axis) {
    let min = dot(vertices[0], axis);
    let max = min;
    for (let i = 1; i < vertices.length; i++) {
      const p = dot(vertices[i], axis);
      if (p < min) min = p;
      if (p > max) max = p;
    }
    return { min, max };
  }

  // 원을 특정 축에 투영
  function projectCircle(center, radius, axis) {
    const c = dot(center, axis);
    return { min: c - radius, max: c + radius };
  }

  // 원(엔티티/탄환) vs 볼록 다각형(장애물) SAT 충돌 판정 및 최소 이동 벡터(MTV) 계산
  function circleVsPolygon(circle, polygon) {
    const axes = getPolygonAxes(polygon);

    // 원의 중심에서 다각형의 가장 가까운 꼭짓점으로 향하는 축 추가 (모서리 판정 정확도 보장)
    let closestVertex = polygon[0];
    let minDistSq = Infinity;
    for (const v of polygon) {
      const dx = v.x - circle.x;
      const dy = v.y - circle.y;
      const dSq = dx * dx + dy * dy;
      if (dSq < minDistSq) {
        minDistSq = dSq;
        closestVertex = v;
      }
    }
    const vertexAxis = normalize({
      x: closestVertex.x - circle.x,
      y: closestVertex.y - circle.y
    });
    if (vertexAxis.x !== 0 || vertexAxis.y !== 0) {
      axes.push(vertexAxis);
    }

    let minOverlap = Infinity;
    let smallestAxis = null;

    for (const axis of axes) {
      const pPoly = projectPolygon(polygon, axis);
      const pCirc = projectCircle(circle, circle.radius, axis);

      // 분리축 발견 -> 충돌하지 않음
      if (pPoly.max < pCirc.min || pCirc.max < pPoly.min) {
        return null;
      }

      const overlap = Math.min(pPoly.max, pCirc.max) - Math.max(pPoly.min, pCirc.min);
      if (overlap < minOverlap) {
        minOverlap = overlap;
        smallestAxis = axis;
      }
    }

    // 다각형 중심에서 원 중심 방향으로 법선 정렬
    let polyCenter = { x: 0, y: 0 };
    for (const v of polygon) {
      polyCenter.x += v.x;
      polyCenter.y += v.y;
    }
    polyCenter.x /= polygon.length;
    polyCenter.y /= polygon.length;

    const dir = { x: circle.x - polyCenter.x, y: circle.y - polyCenter.y };
    if (dot(dir, smallestAxis) < 0) {
      smallestAxis = { x: -smallestAxis.x, y: -smallestAxis.y };
    }

    return {
      collided: true,
      overlap: minOverlap,
      normal: smallestAxis,
      mtv: {
        x: smallestAxis.x * minOverlap,
        y: smallestAxis.y * minOverlap
      }
    };
  }

  // 원 vs 원 SAT 판정 (단일 중심 연결축 투영)
  function circleVsCircle(c1, c2) {
    const dx = c1.x - c2.x;
    const dy = c1.y - c2.y;
    const dist = Math.hypot(dx, dy);
    const minDist = c1.radius + c2.radius;
    if (dist >= minDist) return null;

    const normal = dist === 0 ? { x: 1, y: 0 } : { x: dx / dist, y: dy / dist };
    const overlap = minDist - dist;
    return {
      collided: true,
      overlap,
      normal,
      mtv: { x: normal.x * overlap, y: normal.y * overlap }
    };
  }

  return { circleVsPolygon, circleVsCircle };
})();
