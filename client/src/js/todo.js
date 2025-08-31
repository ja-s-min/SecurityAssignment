import * as api from './services/api.js';
import { logout, getUserRole, isLoggedIn } from './services/auth.js';


const todoList = document.getElementById('todoList');
const addTodoForm = document.getElementById('addTodoForm');
const todoDescriptionInput = document.getElementById('todoDescription');
const logoutButton = document.getElementById('logoutButton');
const adminLink = document.getElementById('adminLink');


document.addEventListener('DOMContentLoaded', async () => { 
    if (!isLoggedIn()) {
        logout();
        return;
    }

    try {
        
        await api.get('antiforgery/token');
        
    } catch (error) {
        console.error('Kunde inte hämta CSRF-token:', error);
        
        document.body.innerHTML = '<h1>Ett fel uppstod</h1><p>Kunde inte initiera sidan säkert. Prova att logga in igen.</p>';
        return;
    }

    loadTodos();
    setupUI();
});


const setupUI = () => {
    logoutButton.addEventListener('click', logout);

    
    const role = getUserRole();
    if (role === 'Admin') {
        adminLink.style.display = 'block';
        adminLink.href = './admin.html';
    }
};


const loadTodos = async () => {
    try {
        const todos = await api.get('todo');
        renderTodos(todos);
    } catch (error) {
        console.error('Kunde inte ladda todos:', error);
    }
};

addTodoForm.addEventListener('submit', async (e) => {
    e.preventDefault();
    const description = todoDescriptionInput.value;
    if (!description) return;

    try {
        const newTodo = await api.post('todo', { description });
        addTodoToDOM(newTodo);
        addTodoForm.reset();
    } catch (error) {
        console.error('Kunde inte lägga till todo:', error);
    }
});

const updateTodo = async (id, newDescription, todoElement) => {
    try {
        
        await api.put(`todo/${id}`, { description: newDescription });
        
        todoElement.querySelector('span').textContent = newDescription;
        
        const updateBtn = todoElement.querySelector('.update-btn');
        updateBtn.style.display = 'inline';
    } catch (error) {
        console.error('Kunde inte uppdatera todo:', error);
    }
};

const deleteTodo = async (id, todoElement) => {
    try {
        await api.del(`todo/${id}`);
        todoElement.remove(); 
    } catch (error) {
        console.error('Kunde inte ta bort todo:', error);
    }
};


const renderTodos = (todos) => {
    todoList.innerHTML = '';
    todos.forEach(todo => addTodoToDOM(todo));
};

const addTodoToDOM = (todo) => {
    const li = document.createElement('li');
    li.dataset.id = todo.id;

    
    const todoText = document.createElement('span');
    todoText.textContent = todo.description;
    li.appendChild(todoText);

    
    const editInput = document.createElement('input');
    editInput.type = 'text';
    editInput.value = todo.description;
    editInput.style.display = 'none'; 
    li.appendChild(editInput);

    
    const deleteBtn = document.createElement('button');
    deleteBtn.textContent = 'Radera';
    deleteBtn.classList.add('delete-btn');
    deleteBtn.onclick = () => deleteTodo(todo.id, li);
    li.appendChild(deleteBtn);

    const updateBtn = document.createElement('button');
    updateBtn.textContent = 'Uppdatera';
    updateBtn.classList.add('update-btn');
    updateBtn.onclick = () => {
        
        if (updateBtn.textContent === 'Uppdatera') {
            todoText.style.display = 'none';
            editInput.style.display = 'inline';
            editInput.focus();
            updateBtn.textContent = 'Spara';
        } else {
            const newDescription = editInput.value;
            
            updateTodo(todo.id, newDescription, li);
           
            todoText.style.display = 'inline';
            editInput.style.display = 'none';
            updateBtn.textContent = 'Uppdatera';
        }
    };
    li.appendChild(updateBtn);
    
    todoList.appendChild(li);
};
