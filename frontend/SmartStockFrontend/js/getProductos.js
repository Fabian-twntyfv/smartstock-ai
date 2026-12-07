async function cargarProductos() {
    const resp = await fetch(`${API_URL}/producto`);
    const productos = await resp.json();
    const tbody = document.getElementById("tablaProductos");
    tbody.innerHTML = "";
    let alertas = 0;

    productos.forEach(p => {
        let badge = "bg-success";
        if (p.EstadoStock === "REABASTECER") { badge = "bg-warning text-dark"; alertas++; }
        if (p.EstadoStock === "QUIEBRE DE STOCK") { badge = "bg-danger"; alertas++; }

        const precioCOP = Number(p.Precio).toLocaleString("es-CO");

        tbody.innerHTML += `
            <tr>
                <td>${p.IdProducto}</td>
                <td>${p.Nombre}</td>
                <td>${p.NombreCategoria}</td>
                <td>$${precioCOP}</td>
                <td class="fw-bold">${p.StockActual}</td>
                <td>${p.PuntoReorden}</td>
                <td><span class="badge ${badge}">${p.EstadoStock}</span></td>
                <td>
                    <a href="editarProducto.html?id=${p.IdProducto}" class="btn btn-sm btn-warning">Editar</a>
                    <button onclick="eliminarProducto(${p.IdProducto})" class="btn btn-sm btn-danger">Eliminar</button>
                </td>
            </tr>`;
    });

    if (alertas > 0) {
        const banner = document.getElementById("bannerAlertas");
        banner.classList.remove("d-none");
        banner.innerHTML = `⚠️ <strong>Alerta SmartStock AI:</strong> Tienes <strong>${alertas}</strong> producto(s) en riesgo de desabastecimiento o quiebre de stock.`;
    }
}

async function eliminarProducto(id) {
    if (!confirm("¿Seguro que deseas eliminar este producto?")) return;
    const resp = await fetch(`${API_URL}/producto/${id}`, { method: "DELETE" });
    const ok = await resp.json();
    if (resp.ok && ok) {
        alert("Producto eliminado correctamente.");
        cargarProductos();
    }
}

cargarProductos();