const form = document.getElementById("login-form");
const feedback = document.getElementById("login-feedback");

const apiBaseUrl = window.gameflowApi.baseUrl;

async function checkLoginStatus() {
    try {
        const response = await fetch(`${apiBaseUrl}/me`, {
            credentials: "include"
        });

        if (response.ok) {
            const gebruiker = await response.json();
            feedback.textContent =
                `Ingelogd als ${gebruiker.gebruikersnaam}.`;
        }
    } catch (error) {
        feedback.textContent =
            "Kan geen verbinding maken met de server.";
    }
}

form.addEventListener("submit", async (event) => {
    event.preventDefault();

    const gebruikersnaam = document.getElementById("naam").value.trim();
    const wachtwoord = document.getElementById("wachtwoord").value;

    feedback.textContent = "Inloggen...";

    try {
        const response = await fetch(`${apiBaseUrl}/login`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            credentials: "include",
            body: JSON.stringify({
                Gebruikersnaam: gebruikersnaam,
                Wachtwoord: wachtwoord
            })
        });

        if (!response.ok) {
            feedback.textContent =
                "Ongeldige gebruikersnaam of wachtwoord.";
            return;
        }

        const result = await response.json();
        feedback.textContent = result.message;
        window.setTimeout(() => {
            window.location.href = "01-dashboard.html";
        }, 300);
    } catch (error) {
        feedback.textContent =
            "Kan geen verbinding maken met de server.";
    }
});

checkLoginStatus();
