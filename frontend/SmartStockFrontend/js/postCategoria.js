document.getElementById("formRegistrar").addEventListener("submit", async (e) => {
    e.preventDefault();
    const data = {
        Nombre: document.getElementById("Nombre").value,
        Descripcion: document.getElementById("Descripcion").value
    };
    const resp = await fetch(`${API_URL}/categoria`, {
        method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify(data)
    });
    const ok = await resp.json();
    if (resp.ok && ok) { alert("Categoría registrada."); window.location.href = "categorias.html"; }
    else alert("Error al registrar categoría.");
});