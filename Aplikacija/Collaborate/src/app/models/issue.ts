export interface Issue {
    id?:string;
    subject:string;
    content:string;
    isUrgent:boolean;
    timestamp?:Date;
    source: string;
}