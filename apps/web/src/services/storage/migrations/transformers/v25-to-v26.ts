import type { MigrationResult, ProjectRecord } from "./types";
import { getProjectId } from "./utils";

export function transformProjectV25ToV26({
	project,
}: {
	project: ProjectRecord;
}): MigrationResult<ProjectRecord> {
	if (!getProjectId({ project })) {
		return { project, skipped: true, reason: "no project id" };
	}

	if (project.version !== 25) {
		return { project, skipped: true, reason: "not v25" };
	}

	return {
		project: { ...project, version: 26 },
		skipped: false,
	};
}
