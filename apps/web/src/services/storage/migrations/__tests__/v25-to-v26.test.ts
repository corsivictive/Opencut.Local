import { describe, expect, test } from "bun:test";
import { transformProjectV25ToV26 } from "../transformers/v25-to-v26";

describe("V25 to V26 Migration", () => {
	test("preserves clip effects, effect tracks, and animations", () => {
		const effects = [
			{
				id: "clip-effect",
				type: "blur",
				enabled: true,
				params: { intensity: 30 },
			},
		];
		const animations = {
			bindings: {
				"effects.clip-effect.params.intensity": {
					path: "effects.clip-effect.params.intensity",
					components: [
						{ channelId: "effects.clip-effect.params.intensity:value" },
					],
				},
			},
			channels: {
				"effects.clip-effect.params.intensity:value": {
					kind: "scalar",
					keys: [],
				},
			},
		};
		const effectElement = {
			id: "effect-element",
			type: "effect",
			effectType: "blur",
			params: { intensity: 18 },
			duration: 60,
			startTime: 0,
			trimStart: 0,
			trimEnd: 0,
		};
		const result = transformProjectV25ToV26({
			project: {
				id: "project-v25-effects",
				version: 25,
				scenes: [
					{
						id: "scene-1",
						tracks: {
							main: {
								id: "main",
								type: "video",
								elements: [
									{
										id: "video-1",
										type: "video",
										effects,
										animations,
									},
								],
							},
							overlay: [
								{
									id: "effect-track",
									type: "effect",
									elements: [effectElement],
								},
							],
							audio: [],
						},
					},
				],
			},
		});

		expect(result.skipped).toBe(false);
		expect(result.project.version).toBe(26);
		const scene = (result.project.scenes as Array<Record<string, unknown>>)[0];
		const tracks = scene.tracks as Record<string, unknown>;
		const main = tracks.main as Record<string, unknown>;
		const elements = main.elements as Array<Record<string, unknown>>;
		expect(elements[0].effects).toEqual(effects);
		expect(elements[0].animations).toEqual(animations);
		expect(tracks.overlay).toEqual([
			{
				id: "effect-track",
				type: "effect",
				elements: [effectElement],
			},
		]);
	});
});
