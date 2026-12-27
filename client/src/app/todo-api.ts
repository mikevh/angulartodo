import { HttpClient } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { firstValueFrom } from 'rxjs';

export interface Todo {
    id: number;
    title: string;
    isDone: boolean;
}

@Service()
export class TodoApi {
    private readonly http = inject(HttpClient);
    private readonly url = '/api/todos';

    create(title: string) {
        return firstValueFrom(this.http.post<Todo>(this.url, { title }));
    }

    update(todo: Todo) {
        const { title, isDone } = todo;
        return firstValueFrom(this.http.put<void>(`${this.url}/${todo.id}`, { title, isDone }));
    }

    delete(id: number) {
        return firstValueFrom(this.http.delete<void>(`${this.url}/${id}`));
    }

}
