export type ResourceType =
  | "Article"
  | "Video"
  | "Course"
  | "Documentation"
  | "Note"
  | "File";

export interface SkillResource {
  id: string;
  skillNodeId: string;
  title: string;
  type: ResourceType;
  url: string | null;
  noteContent: string | null;
  fileName: string | null;
  contentType: string | null;
  fileSizeBytes: number | null;
  createdAt: string;
}

export interface CreateSkillResourceRequest {
  title: string;
  type: ResourceType;
  url?: string | null;
  noteContent?: string | null;
}

export interface UpdateSkillResourceRequest {
  title: string;
  type?: ResourceType | null;
  url?: string | null;
  noteContent?: string | null;
}

export interface UploadSkillResourceFileRequest {
  title: string;
  file: File;
  noteContent?: string | null;
}
