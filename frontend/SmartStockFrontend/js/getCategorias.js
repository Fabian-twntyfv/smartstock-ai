async function cargarCategorias() {
    const resp = await fetch(`${API_URL}/categoria`);
    const lista = await resp.json();
    const tbody = document.getElementById("tablaCategorias");
    tbody.innerHTML = "";
    lista.forEach(c => {
        tbody.innerHTML += `
            <tr>
                <td>${c.IdCategoria}</td>
                <td>${c.Nombre}</td>
                <td>${c.Descripcion}</td>
                <td>
                    <a href="editarCategoria.html?id=${c.IdCategoria}" class="btn btn-sm btn-warning">Editar</a>
                    <button onclick="eliminarCategoria(${c.IdCategoria})" class="btn btn-sm btn-danger">Eliminar</button>
                </td>
            </tr>`;
    });
}
async function eliminarCategoria(id) {
    if (!confirm("¿Seguro que deseas eliminar esta categoría?")) return;
    const resp = await fetch(`${API_URL}/categoria/${id}`, { method: "DELETE" });
    const ok = await resp.json();
    if (resp.ok && ok) { alert("Categoría eliminada."); cargarCategorias(); }
}
cargarCategorias();