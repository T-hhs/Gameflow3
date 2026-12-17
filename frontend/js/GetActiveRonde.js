const API_URL = "http://localhost:5240";

async function getActiveRonde(gameId) {
    const response = await fetch(
        `${API_URL}/ronde/game/${gameId}/active`,
        {
            method: "GET",
            credentials: "include"
        }
    );

    if (response.status === 401) {
        throw new Error("Je moet eerst inloggen.");
    }

    if (response.status === 403) {
        throw new Error("Je hebt geen toegang tot deze ronde.");
    }

    if (response.status === 404) {
        return null;
    }

    if (!response.ok) {
        throw new Error(
            `Ophalen van actieve ronde mislukt (HTTP ${response.status}).`
        );
    }

    return await response.json();
}

async function toonActieveRonde(gameId) {
    const melding = document.getElementById("rondeMelding");

    try {
        const ronde = await getActiveRonde(gameId);

        if(!ronde) {
            melding.textContent = "Er is momenteel geen actieve ronde.";
            return;
        }

        melding.textContent = "Actieve ronde gevonden.";

        document.getElementById("actiefRondeNummer").textContent = ronde.rondeNummer;
        document.getElementById("actiefSeizoen").textContent = ronde.seizoen;
        document.getElementById("actiefStatus").textContent = ronde.status;
        document.getElementById("actiefTijdsduur").textContent = ronde.tijdsduur;

        //Bestaande onderdelen van de pagina bijwerken
        document.getElementById("rondeTitel").textContent = `Ronde ${ronde.rondeNummer}`;
        document.getElementById("rondeOndertitel").textContent = `${ronde.seizoen} · ${ronde.status}`;
        document.querySelectorAll(".rondeLabel").forEach(element => {
            element.textContent = `Ronde ${ronde.rondeNummer} / 4`;
        });
    }
    catch (error) {
        melding.textContent = error.message;
        console.error(error);
    }
}

async function laadSpelronde() {
    const melding = document.getElementById("rondeMelding");

    try {
        const response = await fetch(
            `${API_URL}/team/me`,
            {
                credentials: "include"
            }
        );

        if (!response.ok) {
            throw new Error(
                "Het gekoppelde team kon niet worden opgehaald."
            );
        }

        const team = await response.json();
        const gameId = Number(team.game);

        if (!Number.isInteger(gameId) || gameId <= 0) {
            throw new Error("Geen geldig spel gevonden voor dit team.");
        }

        await toonActieveRonde(gameId);
    }
    catch (error) {
        melding.textContent = error.message;
        console.error(error);
    }
}

document.addEventListener("DOMContentLoaded", laadSpelronde);
