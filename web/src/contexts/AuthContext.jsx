import { createContext, useContext, useState } from "react";
import api from '../services/api';

const AuthContext = createContext();

export function AuthProvider({ children }) {
    // Ao abrir o site, já tenta recuperar o usuário salvo no navegador
    const [user, setUser] = useState(() => {
        const savedUser = localStorage.getItem('user');
        return savedUser ? JSON.parse(savedUser) : null;
    });

    async function login(email, senha) {
        const response = await api.post('/auth/login', { email, senha });
        const { token, id, nome, email: userEmail, role } = response.data;

        const userData = { id, nome, email: userEmail, role };

        localStorage.setItem('token', token);
        localStorage.setItem('user', JSON.stringify(userData));
        setUser(userData);
    }

    function logout() {
        localStorage.removeItem('token');
        localStorage.removeItem('user');
        setUser(null);
    }

    return (
        <AuthContext.Provider value={{ user, login, logout }}>
            {children}
        </AuthContext.Provider>
    );
}

export function useAuth() {
    return useContext(AuthContext);
}