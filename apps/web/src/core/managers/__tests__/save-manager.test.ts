import { describe, expect, mock, test } from "bun:test";
import { SaveManager } from "../save-manager";
import type { TProject } from "@/lib/project/types";

const activeProject: TProject = {
	metadata: {
		id: "project-1",
		name: "Project",
		duration: 0,
		createdAt: new Date(0),
		updatedAt: new Date(0),
	},
	scenes: [],
	currentSceneId: "",
	settings: {
		fps: { numerator: 30, denominator: 1 },
		canvasSize: { width: 1, height: 1 },
		background: { type: "color", color: "#000000" },
	},
	version: 26,
};

const wait = (milliseconds: number) =>
	new Promise<void>((resolve) => setTimeout(resolve, milliseconds));

function createSaveManager({
	project = activeProject,
	saveCurrentProject = mock(() => Promise.resolve()),
}: {
	project?: TProject | null;
	saveCurrentProject?: () => Promise<void>;
} = {}) {
	const listeners = new Set<() => void>();
	const manager = new SaveManager(
		{
			project: {
				getActiveOrNull: () => project,
				getIsLoading: () => false,
				getMigrationState: () => ({
					isMigrating: false,
					fromVersion: null,
					toVersion: null,
					projectName: null,
				}),
				saveCurrentProject,
			},
			scenes: {
				subscribe: (listener) => {
					listeners.add(listener);
					return () => listeners.delete(listener);
				},
			},
			timeline: {
				subscribe: (listener) => {
					listeners.add(listener);
					return () => listeners.delete(listener);
				},
			},
		},
		{ debounceMs: 1 },
	);

	return { manager, saveCurrentProject };
}

describe("SaveManager", () => {
	test("does not save while paused and resumes pending work afterward", async () => {
		const { manager, saveCurrentProject } = createSaveManager();

		manager.markDirty();
		manager.pause();
		await wait(5);

		expect(saveCurrentProject).not.toHaveBeenCalled();

		manager.resume();
		await wait(10);

		expect(saveCurrentProject).toHaveBeenCalledTimes(1);
		manager.stop();
	});

	test("flush waits for an in-flight save and persists later edits", async () => {
		const firstSave = { resolve: () => {} };
		let notifyFirstSaveStarted: (() => void) | null = null;
		const firstSaveStarted = new Promise<void>((resolve) => {
			notifyFirstSaveStarted = resolve;
		});
		const saveCurrentProject = mock(() => {
			if (saveCurrentProject.mock.calls.length === 1) {
				notifyFirstSaveStarted?.();
				return new Promise<void>((resolve) => {
					firstSave.resolve = resolve;
				});
			}
			return Promise.resolve();
		});
		const { manager } = createSaveManager({ saveCurrentProject });

		manager.markDirty();
		await firstSaveStarted;
		manager.markDirty();

		const flushPromise = manager.flush();
		firstSave.resolve();
		await flushPromise;

		expect(saveCurrentProject).toHaveBeenCalledTimes(2);
		manager.stop();
	});

	test("does not throw or save when no project is active", async () => {
		const { manager, saveCurrentProject } = createSaveManager({
			project: null,
		});

		manager.markDirty();
		await wait(5);

		expect(saveCurrentProject).not.toHaveBeenCalled();
		manager.stop();
	});

	test("keeps failed saves dirty and rejects flush", async () => {
		const saveError = new Error("Storage unavailable");
		const saveCurrentProject = mock(() => Promise.reject(saveError));
		const { manager } = createSaveManager({ saveCurrentProject });

		manager.markDirty();

		await expect(manager.flush()).rejects.toBe(saveError);
		expect(manager.getIsDirty()).toBe(true);
		manager.stop();
	});
});
