export abstract class BaseResponse {
    data = new Map<string, string>();
    successful: boolean = false;
    message: string = ""
}