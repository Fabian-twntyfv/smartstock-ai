document.getElementById("formRegistrar").addEventListener("submit", async (e) => {
    e.preventDefault();
    const data = {
        Nombre: document.getElementById("Nombre").value,
        Correo: document.getElementById("Correo").value,
        Clave: document.getElementById("Clave").value,
        Rol: document.getElementById("Rol").value
    };
    const resp = await fetch(`${API_URL}/usuario`, {
        method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify(data)
    });
    const ok = await resp.json();
    if (resp.ok && ok) { alert("Usuario registrado."); window.location.href = "usuarios.html"; }
    else alert("Error: verifica que el correo no esté repetido.");
});