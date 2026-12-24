
const opgeslagenTeam = sessionStorage.getItem("gameflowTeam");

if (!opgeslagenTeam) {
    alert("Je moet eerst inloggen bij GameFlow.");
    window.location.href = "DeelnameGroep.html";
} else {
    try {
        const team = JSON.parse(opgeslagenTeam);

        const teamnaam = team.teamnaam ?? team.Teamnaam;
        const game = team.game ?? team.Game;

        if (!teamnaam || game === undefined || game === null) {
            throw new Error("Teamgegevens ontbreken.");
        }

        document.querySelector("#dashboard-welkom").textContent =
            `Welkom, ${teamnaam}!`;

        document.querySelector("#dashboard-team").textContent =
            `Team: ${teamnaam}`;

        document.querySelector("#dashboard-game").textContent =
            `Game-ID: ${game}`;

    } catch (error) {
        console.error("Teamgegevens konden niet worden gelezen:", error);

        sessionStorage.removeItem("gameflowTeam");

        alert("Je teamsessie is ongeldig. Log opnieuw in.");

        window.location.href = "DeelnameGroep.html";
    }
}