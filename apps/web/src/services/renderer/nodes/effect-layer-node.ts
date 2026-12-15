import type { ElementAnimations } from "@/lib/animation/types";
import type { EffectPass } from "@/lib/effects/types";
import type { ParamValues } from "@/lib/params";
import { BaseNode } from "./base-node";

export type EffectLayerNodeParams = {
	effectId: string;
	effectType: string;
	effectParams: ParamValues;
	animations?: ElementAnimations;
	timeOffset: number;
	duration: number;
};

export type ResolvedEffectLayerNodeState = {
	passes: EffectPass[];
};

export class EffectLayerNode extends BaseNode<
	EffectLayerNodeParams,
	ResolvedEffectLayerNodeState
> {}
