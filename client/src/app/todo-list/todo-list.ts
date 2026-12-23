import { Component } from '@angular/core';
import { httpResource } from '@angular/common/http'

interface Todo {
  id: number;
  title: string;
  isDone: boolean;
}

@Component({
  imports: [],
  selector: 'app-todo-list',
  styleUrl: './todo-list.css',
  templateUrl: './todo-list.html',
})
export class TodoList {
  protected readonly todos = httpResource<Todo[]>(() => '/api/todos');
}
