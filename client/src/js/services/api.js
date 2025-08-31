import { config } from '../config.js';
import { getToken, logout } from './auth.js';

const getCookie = (name) => {
    const value = `; ${document.cookie}`;
    const parts = value.split(`; ${name}=`);
    if (parts.length === 2) return parts.pop().split(';').shift();
}

const request = async (endpoint, method, data = null) => {
    const url = `${config.apiUrl}/${endpoint}`;
    const token = getToken();

    const headers = {
        'Content-Type': 'application/json',
    };

    
    if (token) {
        headers['Authorization'] = `Bearer ${token}`;
    }

        if (method !== 'GET' && method !== 'HEAD' && method !== 'OPTIONS') {
        const csrfToken = getCookie('XSRF-TOKEN'); 
        if (csrfToken) {
            headers['X-XSRF-TOKEN'] = csrfToken;
        }
    }

    const options = {
        method,
        headers,
        credentials: 'include',
    };

    if (data) {
        options.body = JSON.stringify(data);
    }

    try {
        const response = await fetch(url, options);

        if (response.status === 401) {
            
            logout();
            return; 
        }

          
        if (response.status === 400) {
           
            console.error("CSRF validation failed or other bad request.");
        }

        if (!response.ok) {
            const errorText = await response.text();
            throw new Error(`API-fel: ${response.status} ${response.statusText} - ${errorText}`);
        }

        
        if (response.status === 204) {
            return null;
        }

        return await response.json();
    } catch (error) {
        console.error("Fel i API-anrop:", error);
        throw error; 
    }
};


export const get = (endpoint) => request(endpoint, 'GET');
export const post = (endpoint, data) => request(endpoint, 'POST', data);
export const put = (endpoint, data) => request(endpoint, 'PUT', data);
export const del = (endpoint) => request(endpoint, 'DELETE');