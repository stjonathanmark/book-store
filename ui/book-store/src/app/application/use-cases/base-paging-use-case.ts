export abstract class BasePagingUseCase {
    pageNumber: number = 1;
    pageSize: number = 10;
    itemCount: number = 0;

    first: number | undefined;

    getNewPageNumber(skippedRows: number) {
        this.pageNumber = skippedRows === 0 ? 1 : skippedRows / this.pageSize + 1;
    }

    setupPaging(first: number | undefined, rows: number | null | undefined) {
        if (this.pageSize != rows) {
            this.pageNumber = 1
            this.pageSize = rows ?? 10;
        } else 
            this.getNewPageNumber(first ?? 1);

        this.first = this.pageNumber == 1 ? 0 : first;
    }
}