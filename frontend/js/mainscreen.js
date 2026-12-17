const createGame = document.getElementById("create-game");
const logIn = document.getElementById("log in");
const register = document.getElementById("register");
const logout = document.getElementById("logout");
const manageGame = document.getElementById("manage-game");
const apiBaseUrl = window.gameflowApi.baseUrl;

async function checkLoginStatus() {
    try {
        const response = await fetch(`${apiBaseUrl}/me`, {
            credentials: "include"
        });

        if (response.ok) {
            const gebruiker = await response.json();
            logIn.hidden = true;
            register.hidden = true;
            logout.hidden = false;
            logout.textContent = `Uitloggen (${gebruiker.gebruikersnaam})`;
            manageGame.hidden = !gebruiker.rollen?.some(
                (rol) => rol === "Admin" || rol === "Spelleider"
            );
            return;
        }

        logIn.hidden = false;
        register.hidden = false;
        logout.hidden = true;
        manageGame.hidden = true;
    } catch {
        logIn.hidden = false;
        register.hidden = false;
        logout.hidden = true;
        manageGame.hidden = true;
    }
}

createGame.addEventListener("click", async () => {
    try {
        const response = await fetch(`${apiBaseUrl}/me`, {
            credentials: "include"
        });

        window.location.href = response.ok
            ? "DeelnameGroep.html"
            : "LogIn.html";
    } catch {
        window.location.href = "LogIn.html";
    }
});

logIn.addEventListener("click", () => {
    window.location.href = "LogIn.html";
});

register.addEventListener("click", () => {
    window.location.href = "Register.html";
});

manageGame.addEventListener("click", () => {
    window.location.href = "Spelleider.html";
});

logout.addEventListener("click", async () => {
    await fetch(`${apiBaseUrl}/logout`, {
        method: "POST",
        credentials: "include"
    });
    window.location.reload();
});

checkLoginStatus();
