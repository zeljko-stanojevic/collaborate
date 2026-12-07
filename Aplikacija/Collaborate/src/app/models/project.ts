import { Tag } from "./tag";

export interface Project {
    id: string;
    projectName: string;
    description: string;
    isArchived?:  boolean;
    isCompleted?: boolean;
    isPrivate: boolean;
    memberLimit: number;
    dateCreated?: Date;
    role?:string;
    tags?: Tag[];
}