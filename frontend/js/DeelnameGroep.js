const form = document.querySelector("#groep-definitie");
const feedback = document.querySelector("#groep-feedback");
const apiBaseUrl = window.gameflowApi.baseUrl;

const velden = [
    { id: "teamnaam", boodschap: "Vul hier de teamnaam in." },
    { id: "groepscode", boodschap: "Vul een geldige groepscode in." },
];

async function leesBackendMelding(response) {
    const tekst = await response.text();
    if (!tekst) {
        return "";
    }

    try {
        const data = JSON.parse(tekst);
        if (typeof data === "string") {
            return data;
        }
        if (typeof data.detail === "string") {
            return data.detail;
        }
    } catch {
        if (tekst.length < 300) {
            return tekst;
        }
    }

    return "";
}

function valideerVeld(veld) {
    const input = document.querySelector(`#${veld.id}`);
    const foutmelding = document.querySelector(`#${veld.id}-error`);
    const geldig = input.checkValidity();
    input.setAttribute("aria-invalid", String(!geldig));
    foutmelding.textContent = geldig ? "" : veld.boodschap;
    return geldig;
}

async function checkLoginStatus() {
    try {
        const response = await fetch(`${apiBaseUrl}/me`, {
            credentials: "include"
        });

        if (!response.ok) {
            window.location.href = "LogIn.html";
        }
    } catch {
        window.location.href = "LogIn.html";
    }
}

form.addEventListener("submit", async (event) => {
    event.preventDefault();
    const alleGeldig = velden.map(valideerVeld).every(Boolean);
    if (!alleGeldig) {
        return;
    }

    const teamnaam = document.querySelector("#teamnaam").value.trim();
    const groepscode = document.querySelector("#groepscode").value.trim();

    feedback.textContent = "Groep controleren...";

    try {
        const response = await fetch(`${apiBaseUrl}/team/login`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            credentials: "include",
            body: JSON.stringify({
                Teamnaam: teamnaam,
                Groepscode: groepscode
            })
        });

        if (response.status === 404) {
            feedback.textContent =
                "Geen team gevonden met deze naam en groepscode.";
            return;
        }

        if (response.status === 409) {
            feedback.textContent =
                await leesBackendMelding(response) ||
                "Deelnemen is niet mogelijk vanwege een conflict.";
            return;
        }

        if (response.status === 401) {
            feedback.textContent =
                "Je sessie is verlopen. Log opnieuw in en probeer het nog eens.";
            return;
        }

        if (response.status === 403) {
            feedback.textContent =
                "Je account heeft geen toestemming om aan een team deel te nemen.";
            return;
        }

        if (!response.ok) {
            feedback.textContent = `Deelnemen is niet gelukt (HTTP ${response.status}).`;
            return;
        }

        const team = await response.json();
        sessionStorage.setItem("gameflowTeam", JSON.stringify(team));
        window.location.href = "01-dashboard.html";
    } catch {
        feedback.textContent =
            "Kan geen verbinding maken met de server.";
    }
});

checkLoginStatus();
