document.getElementById("formLogin").addEventListener("submit", async (e) => {
    e.preventDefault();
    const correo = document.getElementById("correo").value;
    const clave = document.getElementById("clave").value;
    const errorBox = document.getElementById("mensajeError");
    errorBox.textContent = "";

    try {
        const resp = await fetch(`${API_URL}/login`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ Correo: correo, Clave: clave })
        });

        if (resp.ok) {
            const usuario = await resp.json();
            localStorage.setItem("usuario", JSON.stringify(usuario));
            window.location.href = "view/productos.html";
        } else {
            errorBox.textContent = "Correo o contraseña incorrectos.";
        }
    } catch (error) {
        errorBox.textContent = "No se pudo conectar con la API. Verifica que Visual Studio esté corriendo.";
    }
});