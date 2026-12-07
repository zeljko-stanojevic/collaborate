import { Tag } from "./tag";

export interface User

{   
    username: string;
    password?: string
    email:string;
    firstName: string;
    lastName: string;
    isArchived?:  boolean;
    description: string;
    role?: string;
    isPublic?: boolean;
    isRecommendable?: boolean;
    creationDate?: Date; 
    tags?: Tag[]
}