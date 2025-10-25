Basic Task Manager 
A simple, full-stack application built for fundamental development evaluation.

Implementation Details
Backend (TaskManagerApi):

Data Storage: Uses a static List<TaskItem> for simple in-memory storage.

Endpoints: Implements standard RESTful CRUD operations (GET, POST, PUT, DELETE) on the /api/tasks route.

Frontend (task-manager-ui):

Architecture: Single-page application (SPA).

State Management: Uses React Hooks (useState, useEffect) for managing the task list.
<img width="1770" height="633" alt="Screenshot 2025-10-25 093130" src="https://github.com/user-attachments/assets/988e8ebe-6e7b-45e6-917d-2cb468a10556" />
<img width="1522" height="731" alt="Screenshot 2025-10-25 093211" src="https://github.com/user-attachments/assets/8f52e9f6-dd87-46f1-8de9-f5857fbb4c0e" />
<img width="1463" height="758" alt="Screenshot 2025-10-25 093219" src="https://github.com/user-attachments/assets/27546ba1-ad23-4961-82b9-ea8ac326d1b6" />



How to Run Assignment 1
Open Terminal 1 (Backend): Navigate to Assignment1_BasicTaskMgr/TaskManagerApi.

Bash

dotnet run
(The API will start on http://localhost:5xxx)

Open Terminal 2 (Frontend): Navigate to Assignment1_BasicTaskMgr/task-manager-ui.

Bash

npm install
npm start
(The application will open at http://localhost:3000)
