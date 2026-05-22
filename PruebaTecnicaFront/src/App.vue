<template>
    <div class="app-container">
        <h1>Sistema de Gestión de Reservas</h1>
        <hr />

        <div v-if="authError" class="auth-error">
            {{ authError }}
        </div>

        <Reservas :is-authenticated="isAuthenticated" @logout="handleLogout" />
    </div>
</template>

<script setup>
    import { ref, onMounted } from 'vue';
    import Reservas from './components/Reservas.vue';

    const PUERTO_API = '7026';
    const URL_LOGIN = `https://localhost:${PUERTO_API}/api/Auth/login`;

    const isAuthenticated = ref(false);
    const authError = ref('');

    onMounted(async () => {
        const urlParams = new URLSearchParams(window.location.search);
        const user = urlParams.get('username');
        const pass = urlParams.get('password');

        // Si hay credenciales en URL, intentamos login
        if (user && pass) {
            try {
                const response = await fetch(URL_LOGIN, {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ username: user, password: pass })
                });

                if (response.ok) {
                    const data = await response.json();
                    localStorage.setItem('jwt_token', data.token);
                    isAuthenticated.value = true;
                    // Limpiamos la URL para no dejar el pass expuesto
                    window.history.replaceState({}, document.title, window.location.pathname);
                } else {
                    authError.value = "Credenciales incorrectas.";
                }
            } catch (e) {
                authError.value = "Error al conectar con el servidor.";
            }
        }
        // O si ya teníamos token guardado, mantenemos sesión
        else if (localStorage.getItem('jwt_token')) {
            isAuthenticated.value = true;
        }
    });

    const handleLogout = () => {
        localStorage.removeItem('jwt_token');
        isAuthenticated.value = false;
        window.location.reload(); // Refrescamos para limpiar el estado visual
    };
</script>

<style>
    .app-container {
        font-family: Arial, sans-serif;
        max-width: 800px;
        margin: 20px auto;
        padding: 20px;
    }

    h1 {
        text-align: center;
        color: #ffffff;
    }
    
    .auth-error {
        background: #f8d7da;
        padding: 10px;
        color: #721c24;
        border-radius: 4px;
        margin-bottom: 15px;
    }
</style>