<template>
    <div class="reservas-container">

        <div class="sesion-panel">
            <div v-if="isAuthenticated" class="admin-activo">
                <span>✅ Modo Administrador Activo</span>
                <button @click="$emit('logout')" class="btn-logout">Cerrar Sesión</button>
            </div>
            <div v-else class="vista-publica">
                <span>👁️ Vista de Cliente: Solo lectura</span>
            </div>
        </div>

        <div v-if="isAuthenticated" class="form-seccion">
            <h2>Crear Nueva Reserva</h2>
            <form @submit.prevent="crearReserva">
                <div class="casilla">
                    <label>Nombre del Cliente:</label>
                    <input type="text" v-model="nuevaReserva.customerName" placeholder="Escribe el nombre..." required />
                </div>
                <div class="casilla">
                    <label>Fecha de la Reserva:</label>
                    <input type="datetime-local" v-model="nuevaReserva.reservationDate" required />
                </div>
                <button type="submit" class="btn-guardar">Confirmar Reserva</button>
            </form>
        </div>

        <div class="tabla-seccion">
            <h2 v-if="!isAuthenticated">Reservas Disponibles</h2>
            <h2 v-else>Gestión de Reservas</h2>

            <table class="tabla-reservas">
                <thead>
                    <tr>
                        <th>ID</th>
                        <th>Cliente</th>
                        <th>Fecha y Hora</th>
                        <th>Estado</th>
                        <th v-if="isAuthenticated">Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    <tr v-if="listaReservas.length === 0">
                        <td :colspan="isAuthenticated ? 5 : 4" class="sin-datos">No hay reservas guardadas.</td>
                    </tr>
                    <tr v-for="reserva in listaReservas" :key="reserva.id">
                        <td>{{ reserva.id }}</td>
                        <td>{{ reserva.customerName }}</td>
                        <td>{{ formatFecha(reserva.reservationDate) }}</td>

                        <td>
                            <select v-if="isAuthenticated" v-model="reserva.status" @change="actualizarEstado(reserva)">
                                <option value="Pendiente">Pendiente</option>
                                <option value="Confirmada">Confirmada</option>
                                <option value="Cancelada">Cancelada</option>
                            </select>
                            <span v-else class="status-badge">{{ reserva.status }}</span>
                        </td>

                        <td v-if="isAuthenticated">
                            <button @click="eliminarReserva(reserva.id)" class="btn-eliminar">Eliminar</button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</template>

<script setup>
    import { ref, onMounted } from 'vue';

    const props = defineProps({ isAuthenticated: Boolean });
    const emit = defineEmits(['logout']);

    const URL_API = 'https://localhost:7026/api/reservations';
    const listaReservas = ref([]);
    const nuevaReserva = ref({ customerName: '', reservationDate: '' });

    // Obtener datos iniciales
    const obtenerReservas = async () => {
        try {
            const respuesta = await fetch(URL_API);
            if (respuesta.ok) listaReservas.value = await respuesta.json();
        } catch (e) { console.error(e); }
    };

    // Crear nueva reserva
    const crearReserva = async () => {
        const token = localStorage.getItem('jwt_token');
        const respuesta = await fetch(URL_API, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json', 'Authorization': `Bearer ${token}` },
            body: JSON.stringify(nuevaReserva.value)
        });
        if (respuesta.ok) {
            nuevaReserva.value = { customerName: '', reservationDate: '' };
            await obtenerReservas();
        }
    };

    // Actualizar estado al cambiar el select
    const actualizarEstado = async (reserva) => {
        const token = localStorage.getItem('jwt_token');
        try {
            const respuesta = await fetch(`${URL_API}/${reserva.id}`, {
                method: 'PUT',
                headers: { 'Content-Type': 'application/json', 'Authorization': `Bearer ${token}` },
                body: JSON.stringify({
                    customerName: reserva.customerName,
                    reservationDate: reserva.reservationDate,
                    status: reserva.status
                })
            });
            if (respuesta.ok) await obtenerReservas();
            else alert("Error al actualizar el estado");
        } catch (e) { console.error(e); }
    };

    // Eliminar reserva
    const eliminarReserva = async (id) => {
        if (!confirm('¿Estás seguro de eliminar esta reserva?')) return;
        const token = localStorage.getItem('jwt_token');
        const respuesta = await fetch(`${URL_API}/${id}`, {
            method: 'DELETE',
            headers: { 'Authorization': `Bearer ${token}` }
        });
        if (respuesta.ok) await obtenerReservas();
    };

    const formatFecha = (f) => f ? new Date(f).toLocaleString() : '';

    onMounted(obtenerReservas);
</script>

<style scoped>
    .reservas-container {
        font-family: Arial, sans-serif;
        max-width: 900px;
        margin: auto;
        padding: 20px;
    }

    .admin-activo {
        background: #d4edda;
        padding: 10px;
        border-radius: 6px;
        display: flex;
        justify-content: space-between;
    }

    .vista-publica {
        background: #e2e3e5;
        padding: 10px;
        border-radius: 6px;
    }

    .tabla-reservas {
        width: 100%;
        border-collapse: collapse;
        margin-top: 20px;
    }

        .tabla-reservas th, .tabla-reservas td {
            border: 1px solid #ddd;
            padding: 12px;
        }

    .btn-eliminar {
        background: #ff4d4f;
        color: white;
        border: none;
        padding: 5px 10px;
        cursor: pointer;
    }

    .btn-guardar {
        background: #007bff;
        color: white;
        border: none;
        padding: 10px 20px;
        cursor: pointer;
    }

    .status-badge {
        padding: 4px 8px;
        border-radius: 4px;
        background: #eee;
    }
</style>