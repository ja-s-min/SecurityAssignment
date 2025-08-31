

export const saveToken = (token) => {
    sessionStorage.setItem('jwtToken', token);
};


export const getToken = () => {
    return sessionStorage.getItem('jwtToken');
};

export const logout = () => {
    sessionStorage.removeItem('jwtToken');
    window.location.href = './index.html'; 
};


export const getUserRole = () => {
    const token = getToken();
    if (!token) return null;

    try {
        
        const payload = JSON.parse(atob(token.split('.')[1]));

        const role = payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];
        return role;
    } catch (e) {
        console.error("Kunde inte avkoda token:", e);
        return null;
    }
};

export const isLoggedIn = () => {
    return !!getToken();
};