import { test } from "node:test";
import assert from "node:assert/strict";
import { computeEdgePoint } from "./index.js";

test("computeEdgePoint: |x| > |y| takes the x-dominant branch", () => {
    // Regression test for a typo bug where `edgey.y` (undefined) was used
    // instead of `edge.y`, throwing a ReferenceError whenever |x| > |y|.
    const edge = computeEdgePoint({ x: 0.6, y: 0.3 });
    assert.equal(edge.x, Math.sign(0.6) * Math.sqrt(1 - 0.3 * 0.3));
    assert.equal(edge.y, 0.3);
});

test("computeEdgePoint: |x| > |y| preserves the sign of x", () => {
    const edge = computeEdgePoint({ x: -0.6, y: 0.1 });
    assert.equal(edge.x, -Math.sqrt(1 - 0.1 * 0.1));
    assert.equal(edge.y, 0.1);
});

test("computeEdgePoint: |y| >= |x| takes the y-dominant branch", () => {
    const edge = computeEdgePoint({ x: 0.2, y: 0.7 });
    assert.equal(edge.x, 0.2);
    assert.equal(edge.y, Math.sign(0.7) * Math.sqrt(1 - 0.2 * 0.2));
});

test("computeEdgePoint: |y| >= |x| preserves the sign of y", () => {
    const edge = computeEdgePoint({ x: 0.1, y: -0.7 });
    assert.equal(edge.x, 0.1);
    assert.equal(edge.y, -Math.sqrt(1 - 0.1 * 0.1));
});

test("computeEdgePoint: equal magnitudes take the y-dominant branch", () => {
    // |x| > |y| is false when equal, so the else branch (y-dominant) runs.
    const edge = computeEdgePoint({ x: 0.5, y: 0.5 });
    assert.equal(edge.x, 0.5);
    assert.equal(edge.y, Math.sign(0.5) * Math.sqrt(1 - 0.5 * 0.5));
});
