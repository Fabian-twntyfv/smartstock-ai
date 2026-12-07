async function cargarCategorias() {
    const resp = await fetch(`${API_URL}/categoria`);
    const categorias = await resp.json();
    const select = document.getElementById("IdCategoria");
    categorias.forEach(c => {
        select.innerHTML += `<option value="${c.IdCategoria}">${c.Nombre}</option>`;
    });
}
cargarCategorias();

document.getElementById("formRegistrar").addEventListener("submit", async (e) => {
    e.preventDefault();
    const data = {
        IdCategoria: parseInt(document.getElementById("IdCategoria").value),
        Nombre: document.getElementById("Nombre").value,
        Precio: parseFloat(document.getElementById("Precio").value),
        StockActual: parseInt(document.getElementById("StockActual").value),
        PromedioVentaDiaria: parseFloat(document.getElementById("PromedioVentaDiaria").value),
        DiasReposicion: parseInt(document.getElementById("DiasReposicion").value),
        StockSeguridad: parseInt(document.getElementById("StockSeguridad").value)
    };

    const resp = await fetch(`${API_URL}/producto`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(data)
    });
    const ok = await resp.json();
    if (resp.ok && ok) {
        alert("Producto registrado con éxito.");
        window.location.href = "productos.html";
    } else {
        alert("Error al registrar producto.");
    }
});