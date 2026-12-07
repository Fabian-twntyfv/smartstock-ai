const idUsu = new URLSearchParams(window.location.search).get("id");
async function iniciar() {
    const resp = await fetch(`${API_URL}/usuario/${idUsu}`);
    const u = (await resp.json())[0];
    document.getElementById("Nombre").value = u.Nombre;
    document.getElementById("Correo").value = u.Correo;
    document.getElementById("Clave").value = u.Clave;
    document.getElementById("Rol").value = u.Rol;
}
iniciar();

document.getElementById("formEditar").addEventListener("submit", async (e) => {
    e.preventDefault();
    const data = {
        IdUsuario: parseInt(idUsu),
        Nombre: document.getElementById("Nombre").value,
        Correo: document.getElementById("Correo").value,
        Clave: document.getElementById("Clave").value,
        Rol: document.getElementById("Rol").value
    };
    const resp = await fetch(`${API_URL}/usuario`, {
        method: "PUT", headers: { "Content-Type": "application/json" }, body: JSON.stringify(data)
    });
    const ok = await resp.json();
    if (resp.ok && ok) { alert("Usuario actualizado."); window.location.href = "usuarios.html"; }
    else alert("Error al actualizar usuario.");
});