import React, { useState, useEffect } from 'react';
import axios from 'axios';
import './App.css';

// 1. Define the Type to match the C# Model
interface TaskItem {
  id: string; // C# Guid becomes a string in JSON
  description: string;
  isCompleted: boolean;
}

// 2. Set the base URL for your API
// !!! CHANGE THIS PORT to match your C# API's port from Part 1
const API_URL = 'http://localhost:5035/api/tasks'; 

function App() {
  // 3. Use React Hooks for state management [cite: 36]
  const [tasks, setTasks] = useState<TaskItem[]>([]);
  const [description, setDescription] = useState('');

  // 4. Load all tasks from the API on startup
  useEffect(() => {
    fetchTasks();
  }, []);

  const fetchTasks = async () => {
    try {
      // GET /api/tasks
      const response = await axios.get(API_URL);
      setTasks(response.data);
    } catch (error) {
      console.error('Error fetching tasks:', error);
    }
  };

  // 5. Handle adding a new task [cite: 32]
  const handleAddTask = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!description.trim()) return;

    try {
      // POST /api/tasks
      const response = await axios.post(API_URL, { description });
      setTasks([...tasks, response.data]); // Add new task to state
      setDescription(''); // Clear input
    } catch (error) {
      console.error('Error adding task:', error);
    }
  };

  // 6. Handle toggling a task's status [cite: 33]
  const handleToggleTask = async (id: string) => {
    try {
      // PUT /api/tasks/{id}
      const response = await axios.put(`${API_URL}/${id}`);
      setTasks(tasks.map(task => 
        task.id === id ? response.data : task
      ));
    } catch (error) {
      console.error('Error updating task:', error);
    }
  };

  // 7. Handle deleting a task [cite: 34]
  const handleDeleteTask = async (id: string) => {
    try {
      // DELETE /api/tasks/{id}
      await axios.delete(`${API_URL}/${id}`);
      setTasks(tasks.filter(task => task.id !== id));
    } catch (error) {
      console.error('Error deleting task:', error);
    }
  };

  return (
    <div className="App">
      <h1>Basic Task Manager</h1>
      
      <form onSubmit={handleAddTask} className="task-form">
        <input 
          type="text"
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          placeholder="Enter a new task..."
        />
        <button type="submit">Add Task</button>
      </form>

      {/* List of all tasks [cite: 30] */}
      <ul className="task-list">
        {tasks.map(task => (
          <li key={task.id} className={task.isCompleted ? 'completed' : ''}>
            <span onClick={() => handleToggleTask(task.id)}>
              {task.description}
            </span>
            <button className="delete-btn" onClick={() => handleDeleteTask(task.id)}>
              Delete
            </button>
          </li>
        ))}
      </ul>
    </div>
  );
}

export default App;