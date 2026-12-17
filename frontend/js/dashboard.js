const teamName = document.getElementById("dashboard-team-name");
const feedback = document.getElementById("dashboard-feedback");

async function laadTeamgegevens() {
    try {
        const response = await fetch(
            `${window.gameflowApi.baseUrl}/team/me`,
            { credentials: "include" }
        );

        if (response.status === 401) {
            window.location.href = "LogIn.html";
            return;
        }

        if (response.status === 404) {
            window.location.href = "DeelnameGroep.html";
            return;
        }

        if (response.status === 403) {
            feedback.textContent =
                "Je account heeft geen toegang tot het teamdashboard.";
            feedback.hidden = false;
            return;
        }

        if (!response.ok) {
            feedback.textContent =
                "De teamgegevens konden niet worden opgehaald.";
            feedback.hidden = false;
            return;
        }

        const team = await response.json();
        if (typeof team.teamnaam !== "string" || !team.teamnaam.trim()) {
            feedback.textContent =
                "De server heeft ongeldige teamgegevens teruggegeven.";
            feedback.hidden = false;
            return;
        }

        teamName.textContent = team.teamnaam;
    } catch {
        feedback.textContent =
            "Kan geen verbinding maken met de server.";
        feedback.hidden = false;
    }
}

laadTeamgegevens();
