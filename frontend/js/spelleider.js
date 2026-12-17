const apiBaseUrl = window.gameflowApi.baseUrl;
const feedback = document.getElementById("pagina-feedback");
const gameForm = document.getElementById("game-form");

let authorized = false;

function showFeedback(message) {
    feedback.textContent = message;
}

async function errorMessage(response, fallback) {
    if (response.status === 401) {
        window.location.href = "LogIn.html";
        return "Je sessie is verlopen.";
    }

    if (response.status === 403) {
        return "Je account heeft geen Spelleider- of Adminrol.";
    }

    const body = await response.text();
    if (body) {
        try {
            const parsed = JSON.parse(body);
            if (typeof parsed === "string") {
                return parsed;
            }
            if (typeof parsed.detail === "string") {
                return parsed.detail;
            }
            if (typeof parsed.title === "string") {
                return parsed.title;
            }
        } catch {
            if (body.length < 300) {
                return body;
            }
        }
    }

    return `${fallback} (HTTP ${response.status}).`;
}

async function checkSpelleiderRole() {
    try {
        const response = await fetch(`${apiBaseUrl}/me`, {
            credentials: "include"
        });

        if (response.status === 401) {
            window.location.href = "LogIn.html";
            return;
        }

        if (!response.ok) {
            showFeedback("Je account kon niet worden gecontroleerd.");
            return;
        }

        const gebruiker = await response.json();
        authorized = gebruiker.rollen?.some(
            (rol) => rol === "Admin" || rol === "Spelleider"
        ) ?? false;

        if (!authorized) {
            showFeedback("Alleen een Spelleider of Admin kan deze pagina gebruiken.");
        }
    } catch {
        showFeedback("Kan geen verbinding maken met de server.");
    }
}

gameForm.addEventListener("submit", async (event) => {
    event.preventDefault();
    if (!authorized || !gameForm.reportValidity()) {
        return;
    }

    const submitButton = gameForm.querySelector('button[type="submit"]');
    submitButton.disabled = true;
    showFeedback("Spel aanmaken...");

    try {
        const response = await fetch(`${apiBaseUrl}/game/create`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            credentials: "include",
            body: JSON.stringify({
                maxAantalTeams: Number(
                    document.getElementById("max-teams").value
                ),
                maxTeamgrootte: Number(
                    document.getElementById("max-teamgrootte").value
                )
            })
        });

        if (!response.ok) {
            showFeedback(await errorMessage(response, "Spel aanmaken mislukt"));
            return;
        }

        const game = await response.json();
        if (!Number.isInteger(game.id) ||
            !Number.isInteger(game.maxAantalTeams) ||
            !Number.isInteger(game.maxTeamgrootte)) {
            showFeedback("De server gaf ongeldige spelgegevens terug.");
            return;
        }

        showFeedback(
            `Spel ${game.id} aangemaakt: maximaal ${game.maxAantalTeams} teams, ` +
            `${game.maxTeamgrootte} deelnemers per team.`
        );
    } catch {
        showFeedback("Kan geen verbinding maken met de server.");
    } finally {
        submitButton.disabled = false;
    }
});

checkSpelleiderRole();
