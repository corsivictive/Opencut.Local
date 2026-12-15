import type { EditorCore } from "@/core";
import { toast } from "sonner";

type SaveManagerEditor = {
	project: Pick<
		EditorCore["project"],
		| "getActiveOrNull"
		| "getIsLoading"
		| "getMigrationState"
		| "saveCurrentProject"
	>;
	scenes: Pick<EditorCore["scenes"], "subscribe">;
	timeline: Pick<EditorCore["timeline"], "subscribe">;
};

type SaveManagerOptions = {
	debounceMs?: number;
};

export class SaveManager {
	private debounceMs: number;
	private isPaused = false;
	private isSaving = false;
	private hasPendingSave = false;
	private savePromise: Promise<void> | null = null;
	private saveTimer: ReturnType<typeof setTimeout> | null = null;
	private unsubscribeHandlers: Array<() => void> = [];

	constructor(
		private editor: SaveManagerEditor,
		{ debounceMs = 800 }: SaveManagerOptions = {},
	) {
		this.debounceMs = debounceMs;
	}

	start(): void {
		if (this.unsubscribeHandlers.length > 0) return;

		this.unsubscribeHandlers = [
			this.editor.scenes.subscribe(() => {
				this.markDirty();
			}),
			this.editor.timeline.subscribe(() => {
				this.markDirty();
			}),
		];
	}

	stop(): void {
		for (const unsubscribe of this.unsubscribeHandlers) {
			unsubscribe();
		}
		this.unsubscribeHandlers = [];
		this.clearTimer();
	}

	pause(): void {
		this.isPaused = true;
		this.clearTimer();
	}

	resume(): void {
		this.isPaused = false;
		if (this.hasPendingSave) {
			this.queueSave();
		}
	}

	markDirty({ force = false }: { force?: boolean } = {}): void {
		if (this.isPaused && !force) return;
		this.hasPendingSave = true;
		this.queueSave();
	}

	async flush(): Promise<void> {
		if (this.isPaused || !this.editor.project.getActiveOrNull()) return;
		if (
			this.editor.project.getIsLoading() ||
			this.editor.project.getMigrationState().isMigrating
		) {
			return;
		}
		if (!this.hasPendingSave && !this.isSaving) return;

		this.clearTimer();
		while (this.hasPendingSave || this.isSaving) {
			if (this.isPaused) return;
			if (
				this.editor.project.getIsLoading() ||
				this.editor.project.getMigrationState().isMigrating
			) {
				return;
			}
			if (this.isSaving && this.savePromise) {
				await this.savePromise;
			} else {
				await this.saveNow();
			}
		}
	}

	getIsDirty(): boolean {
		return this.hasPendingSave || this.isSaving;
	}

	private queueSave(): void {
		if (this.isPaused) return;
		if (this.isSaving) return;
		if (this.saveTimer) {
			clearTimeout(this.saveTimer);
		}
		this.saveTimer = setTimeout(() => {
			void this.saveNow().catch((error: unknown) => {
				toast.error("Failed to save project", {
					description:
						error instanceof Error ? error.message : "Please try again",
				});
			});
		}, this.debounceMs);
	}

	private async saveNow(): Promise<void> {
		if (this.isPaused) return;
		if (this.isSaving) return;
		if (!this.hasPendingSave) return;

		const activeProject = this.editor.project.getActiveOrNull();
		if (!activeProject) return;
		if (this.editor.project.getIsLoading()) return;
		if (this.editor.project.getMigrationState().isMigrating) return;

		this.isSaving = true;
		this.hasPendingSave = false;
		this.clearTimer();

		const savePromise = this.editor.project.saveCurrentProject();
		this.savePromise = savePromise;
		let didSave = false;
		try {
			await savePromise;
			didSave = true;
		} catch (error) {
			this.hasPendingSave = true;
			throw error;
		} finally {
			if (this.savePromise === savePromise) {
				this.savePromise = null;
			}
			this.isSaving = false;
			if (this.hasPendingSave && !this.isPaused && didSave) {
				this.queueSave();
			}
		}
	}

	private clearTimer(): void {
		if (!this.saveTimer) return;
		clearTimeout(this.saveTimer);
		this.saveTimer = null;
	}
}
