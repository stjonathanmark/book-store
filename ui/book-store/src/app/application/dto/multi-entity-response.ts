import { BaseResponse } from "./base-response";
import { PagingInfo } from "./paging-info";

export abstract class MultiEntityResponse<Entity> extends BaseResponse {
    entities: Array<Entity> = []
    pagingInfo: PagingInfo | null = null;
}