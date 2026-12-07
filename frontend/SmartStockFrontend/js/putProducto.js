const idProducto = new URLSearchParams(window.location.search).get("id");

async function iniciarEdicion() {
    const respCat = await fetch(`${API_URL}/categoria`);
    const categorias = await respCat.json();
    const select = document.getElementById("IdCategoria");
    categorias.forEach(c => {
        select.innerHTML += `<option value="${c.IdCategoria}">${c.Nombre}</option>`;
    });

    const resp = await fetch(`${API_URL}/producto/${idProducto}`);
    const p = (await resp.json())[0];

    document.getElementById("IdCategoria").value = p.IdCategoria;
    document.getElementById("Nombre").value = p.Nombre;
    document.getElementById("Precio").value = p.Precio;
    document.getElementById("StockActual").value = p.StockActual;
    document.getElementById("PromedioVentaDiaria").value = p.PromedioVentaDiaria;
    document.getElementById("DiasReposicion").value = p.DiasReposicion;
    document.getElementById("StockSeguridad").value = p.StockSeguridad;
}
iniciarEdicion();

document.getElementById("formEditar").addEventListener("submit", async (e) => {
    e.preventDefault();
    const data = {
        IdProducto: parseInt(idProducto),
        IdCategoria: parseInt(document.getElementById("IdCategoria").value),
        Nombre: document.getElementById("Nombre").value,
        Precio: parseFloat(document.getElementById("Precio").value),
        StockActual: parseInt(document.getElementById("StockActual").value),
        PromedioVentaDiaria: parseFloat(document.getElementById("PromedioVentaDiaria").value),
        DiasReposicion: parseInt(document.getElementById("DiasReposicion").value),
        StockSeguridad: parseInt(document.getElementById("StockSeguridad").value)
    };

    const resp = await fetch(`${API_URL}/producto`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(data)
    });
    const ok = await resp.json();
    if (resp.ok && ok) {
        alert("Producto actualizado con éxito.");
        window.location.href = "productos.html";
    } else {
        alert("Error al actualizar producto.");
    }
});