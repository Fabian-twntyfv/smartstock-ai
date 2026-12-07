const idCat = new URLSearchParams(window.location.search).get("id");
async function iniciar() {
    const resp = await fetch(`${API_URL}/categoria/${idCat}`);
    const c = (await resp.json())[0];
    document.getElementById("Nombre").value = c.Nombre;
    document.getElementById("Descripcion").value = c.Descripcion;
}
iniciar();

document.getElementById("formEditar").addEventListener("submit", async (e) => {
    e.preventDefault();
    const data = {
        IdCategoria: parseInt(idCat),
        Nombre: document.getElementById("Nombre").value,
        Descripcion: document.getElementById("Descripcion").value
    };
    const resp = await fetch(`${API_URL}/categoria`, {
        method: "PUT", headers: { "Content-Type": "application/json" }, body: JSON.stringify(data)
    });
    const ok = await resp.json();
    if (resp.ok && ok) { alert("Categoría actualizada."); window.location.href = "categorias.html"; }
    else alert("Error al actualizar categoría.");
});