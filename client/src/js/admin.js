import * as api from './services/api.js';
import { logout, getUserRole, isLoggedIn } from './services/auth.js';

const createUserForm = document.getElementById('createUserForm');
const adminMessage = document.getElementById('adminMessage');


document.addEventListener('DOMContentLoaded', async () => { 
    
    if (!isLoggedIn() || getUserRole() !== 'Admin') {
        logout();
        return;
    }

    try {

        await api.get('antiforgery/token');
        
    } catch (error) {
        console.error('Kunde inte hämta CSRF-token:', error);
        
        adminMessage.className = 'error-message';
        adminMessage.textContent = 'Säkerhetsinitiering misslyckades. Prova att ladda om sidan.';
        return;
    }

    setupEventListeners();
});

const setupEventListeners = () => {
    createUserForm.addEventListener('submit', async (e) => {
        e.preventDefault();
        adminMessage.textContent = '';
        adminMessage.className = 'message';

        const model = {
            firstName: document.getElementById('adminFirstName').value,
            lastName: document.getElementById('adminLastName').value,
            email: document.getElementById('adminEmail').value,
            userName: document.getElementById('adminEmail').value,
            password: document.getElementById('adminPassword').value,
            roleName: document.getElementById('adminRoleName').value,
        };

        try {
            
            const result = await api.post('accounts/registerwithrole', model);
            adminMessage.textContent = result.message || 'Användare skapad!';
            createUserForm.reset();
        } catch (error) {
            adminMessage.className = 'error-message';
            adminMessage.textContent = `Kunde inte skapa användare: ${error.message}`;
        }
    });
};