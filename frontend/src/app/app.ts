import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TaskService } from './services/task.service';
import { TaskItem } from './models/task-item.model';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  private taskService = inject(TaskService);

  tasks = signal<TaskItem[]>([]);
  newTitle = '';
  newDescription = '';
  editingTask: TaskItem | null = null;

  ngOnInit(): void {
    this.loadTasks();
  }

  loadTasks(): void {
    this.taskService.getTasks().subscribe(data => {
      this.tasks.set(data);
    });
  }

  saveTask(): void {
    if (!this.newTitle.trim()) return;

    if (this.editingTask) {
      const updatedTask: TaskItem = {
        ...this.editingTask,
        title: this.newTitle,
        description: this.newDescription
      };

      this.taskService.updateTask(updatedTask).subscribe(() => {
        this.cancelEdit();
        this.loadTasks();
      });
    } else {
      const newTask: TaskItem = {
        title: this.newTitle,
        description: this.newDescription,
        isCompleted: false
      };

      this.taskService.createTask(newTask).subscribe(() => {
        this.newTitle = '';
        this.newDescription = '';
        this.loadTasks();
      });
    }
  }

  startEdit(task: TaskItem): void {
    this.editingTask = task;
    this.newTitle = task.title;
    this.newDescription = task.description || '';
  }

  cancelEdit(): void {
    this.editingTask = null;
    this.newTitle = '';
    this.newDescription = '';
  }

  toggleComplete(task: TaskItem): void {
    task.isCompleted = !task.isCompleted;
    this.taskService.updateTask(task).subscribe();
  }

  deleteTask(id?: number): void {
    if (!id) return;
    this.taskService.deleteTask(id).subscribe(() => {
      this.loadTasks();
    });
  }
}