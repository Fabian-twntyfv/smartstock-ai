async function cargarUsuarios() {
    const resp = await fetch(`${API_URL}/usuario`);
    const lista = await resp.json();
    const tbody = document.getElementById("tablaUsuarios");
    tbody.innerHTML = "";
    lista.forEach(u => {
        tbody.innerHTML += `
            <tr>
                <td>${u.IdUsuario}</td>
                <td>${u.Nombre}</td>
                <td>${u.Correo}</td>
                <td>${u.Rol}</td>
                <td>
                    <a href="editarUsuario.html?id=${u.IdUsuario}" class="btn btn-sm btn-warning">Editar</a>
                    <button onclick="eliminarUsuario(${u.IdUsuario})" class="btn btn-sm btn-danger">Eliminar</button>
                </td>
            </tr>`;
    });
}
async function eliminarUsuario(id) {
    if (!confirm("¿Seguro que deseas eliminar este usuario?")) return;
    const resp = await fetch(`${API_URL}/usuario/${id}`, { method: "DELETE" });
    const ok = await resp.json();
    if (resp.ok && ok) { alert("Usuario eliminado."); cargarUsuarios(); }
}
cargarUsuarios();