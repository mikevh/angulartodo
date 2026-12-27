import { TodoApi } from '../todo-api';
import { Component, inject, output, signal } from '@angular/core';
import { form, FormField, FormRoot, maxLength, pattern, required } from '@angular/forms/signals';

@Component({
  imports: [FormField, FormRoot],
  selector: 'app-add-todo',
  styleUrl: './add-todo.css',
  templateUrl: './add-todo.html',
})
export class AddTodo {
  private readonly todoApi = inject(TodoApi);
  readonly added = output<void>();
  private readonly model = signal({ title: '' });

  protected readonly todoForm = form(
    this.model,
    (path) => {
      required(path.title, { message: 'Title is required' });
      pattern(path.title, /\S/, { message: 'Enter a title' });
      maxLength(path.title, 200, { message: 'Keep it to 200 characters' });
    },
    {
      submission: {
        action: async (field) => {
          try {
            await this.todoApi.create(this.model().title);
          } catch {
            return { kind: 'server', message: 'error saving the todo' };
          }

          field().reset({title: ''});
          this.added.emit();
          return;
        }
      }
    }
  );
}
