
const form = document.querySelector("#groep-definitie");

const velden = [
    {
        id: "teamnaam",
        boodschap: "Vul hier de teamnaam in."
    },
    {
        id: "groepscode",
        boodschap: "Vul een geldige groepscode in."
    }
];

const apiBaseUrl = "http://localhost:5240";

function valideerVeld(veld) {
    const input = document.querySelector(`#${veld.id}`);
    const foutmelding = document.querySelector(`#${veld.id}-error`);

    const geldig = input.checkValidity();

    input.setAttribute("aria-invalid", String(!geldig));
    foutmelding.textContent = geldig ? "" : veld.boodschap;

    return geldig;
}

form.addEventListener("submit", async (event) => {
    event.preventDefault();

    const alleGeldig = velden.map(valideerVeld).every(Boolean);

    if (!alleGeldig) {
        return;
    }

    const teamnaam = document.querySelector("#teamnaam").value.trim();
    const groepscode = document.querySelector("#groepscode").value.trim();

    try {
        const response = await fetch(`${apiBaseUrl}/team/login`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                groepscode: groepscode,
                teamnaam: teamnaam
            })
        });

        if (response.status === 404) {
            alert("Geen team gevonden met deze groepscode en teamnaam.");
            return;
        }

        if (!response.ok) {
            throw new Error(`Serverfout: ${response.status}`);
        }

        const team = await response.json();

        if (!team.game || team.game <= 0) {
            alert("Dit team is niet gekoppeld aan een geldige game.");
            return;
        }

        sessionStorage.setItem("gameflowTeam", JSON.stringify(team));

        window.location.href = "Dashboard.html";

        // De dashboarddoorverwijzing voegen we toe
        // zodra de juiste bestemming is bevestigd.

    } catch (error) {
        console.error("Fout bij het inloggen:", error);
        alert("Er kon geen verbinding worden gemaakt met de GameFlow-server.");
    }
});
