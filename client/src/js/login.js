import { config } from './config.js';
import { saveToken } from './services/auth.js';

const loginForm = document.getElementById('loginForm');
const registerForm = document.getElementById('registerForm');
const loginError = document.getElementById('loginError');
const registerMessage = document.getElementById('registerMessage');


loginForm.addEventListener('submit', async (e) => {
    e.preventDefault();
    loginError.textContent = '';

    const username = document.getElementById('loginUsername').value;
    const password = document.getElementById('loginPassword').value;

    try {
        const response = await fetch(`${config.apiUrl}/accounts/login`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            credentials: 'include',
            body: JSON.stringify({ userName: username, password: password })
        });

        if (!response.ok) {
            throw new Error('Felaktigt användarnamn eller lösenord.');
        }

        const data = await response.json();
        saveToken(data.token); 
        window.location.href = `${window.location.origin}/todo.html`;
 

    } catch (error) {
        loginError.textContent = error.message;
    }
});


registerForm.addEventListener('submit', async (e) => {
    e.preventDefault();
    registerMessage.textContent = '';

    const model = {
        firstName: document.getElementById('regFirstName').value,
        lastName: document.getElementById('regLastName').value,
        email: document.getElementById('regEmail').value,
        userName: document.getElementById('regEmail').value, 
        password: document.getElementById('regPassword').value,
    };

    try {
        const response = await fetch(`${config.apiUrl}/accounts/register`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            credentials: 'include',
            body: JSON.stringify(model)
        });

        if (response.status === 201) {
            registerMessage.textContent = 'Användare registrerad! Du kan nu logga in.';
            registerForm.reset();
        } else {
            const errorData = await response.json();
            const errorMessages = errorData.errors.map(err => err.description).join(', ');
            throw new Error(errorMessages);
        }
    } catch (error) {
        registerMessage.classList.add('error-message');
        registerMessage.textContent = `Kunde inte registrera: ${error.message}`;
    }
});