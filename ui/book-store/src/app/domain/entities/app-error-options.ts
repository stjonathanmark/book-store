export class AppErrorOptions implements ErrorOptions {
    cause?: unknown;
    data: Map<string, string> | null = null;
} 