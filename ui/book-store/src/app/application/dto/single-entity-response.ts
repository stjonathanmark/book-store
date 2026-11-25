import { BaseResponse } from "./base-response";

export abstract class SingleEntityResponse<Entity> extends BaseResponse {
    entity: Entity | null = null
}