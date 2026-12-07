export interface Quest {
    id: string;
    title: string;
    description: string;
    isCompleted: boolean;
    hasSubtasks: boolean;
    dateCreated?: Date;
    children: Quest[];
}