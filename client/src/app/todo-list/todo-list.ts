import { httpResource } from '@angular/common/http'
import { Component, inject, signal } from '@angular/core';
import { AddTodo } from '../add-todo/add-todo';
import { Todo, TodoApi } from '../todo-api';

@Component({
  imports: [AddTodo],
  selector: 'app-todo-list',
  styleUrl: './todo-list.css',
  templateUrl: './todo-list.html',
})
export class TodoList {
  private readonly api = inject(TodoApi);

  protected readonly todos = httpResource<Todo[]>(() => '/api/todos');
  protected readonly actionError = signal('');

  protected async toggle(todo: Todo, checkbox: HTMLInputElement) {
    this.actionError.set('');

    try {
      await this.api.update({ ...todo, isDone: checkbox.checked});
      this.todos.reload();
    }
    catch {
      checkbox.checked = todo.isDone;
      this.actionError.set(`error updating: "${todo.title}"`);
    }
  }

  protected async remove(todo: Todo) {
    this.actionError.set('');
    try {
      await this.api.delete(todo.id);
      this.todos.reload();
    } catch {
      this.actionError.set(`couldn't delete "${todo.title}"`);
    }
  }
}
