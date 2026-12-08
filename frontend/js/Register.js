const form = document.getElementById("register-form");
const feedback = document.getElementById("register-feedback");
const gebruikersnaamInput = document.getElementById("naam");
const wachtwoordInput = document.getElementById("wachtwoord");
const bevestigingInput = document.getElementById("wachtwoord-bevestiging");
const submitButton = form.querySelector('button[type="submit"]');

const apiBaseUrl = window.gameflowApi.baseUrl;

function vertaalIdentityFout(code) {
    const vertalingen = {
        DuplicateUserName: "Deze gebruikersnaam bestaat al.",
        PasswordTooShort: "Het wachtwoord is te kort.",
        PasswordRequiresDigit: "Het wachtwoord moet minimaal één cijfer bevatten.",
        PasswordRequiresUpper: "Het wachtwoord moet minimaal één hoofdletter bevatten.",
        PasswordRequiresLower: "Het wachtwoord moet minimaal één kleine letter bevatten.",
        PasswordRequiresNonAlphanumeric:
            "Het wachtwoord moet minimaal één speciaal teken bevatten.",
        InvalidUserName: "Deze gebruikersnaam is ongeldig."
    };

    return vertalingen[code] ?? "Registratie is niet gelukt.";
}

function leesBackendFouten(status, tekst) {
    if (status === 429) {
        return "Te veel registratiepogingen. Probeer het later opnieuw.";
    }

    if (!tekst) {
        return "Registratie is niet gelukt.";
    }

    try {
        const data = JSON.parse(tekst);
        if (Array.isArray(data)) {
            return data
                .map((fout) => vertaalIdentityFout(fout.code))
                .filter((fout, index, fouten) => fouten.indexOf(fout) === index)
                .join(" ");
        }

        if (typeof data.detail === "string") {
            return data.detail;
        }
    } catch {
        if (typeof tekst === "string" && tekst.length < 300) {
            return tekst;
        }
    }

    return "Registratie is niet gelukt.";
}

bevestigingInput.addEventListener("input", () => {
    bevestigingInput.setCustomValidity(
        bevestigingInput.value === wachtwoordInput.value
            ? ""
            : "De wachtwoorden komen niet overeen."
    );
});

wachtwoordInput.addEventListener("input", () => {
    if (bevestigingInput.value) {
        bevestigingInput.setCustomValidity(
            bevestigingInput.value === wachtwoordInput.value
                ? ""
                : "De wachtwoorden komen niet overeen."
        );
    }
});

form.addEventListener("submit", async (event) => {
    event.preventDefault();

    if (!form.checkValidity()) {
        form.reportValidity();
        return;
    }

    const gebruikersnaam = gebruikersnaamInput.value.trim();
    const wachtwoord = wachtwoordInput.value;

    if (!gebruikersnaam) {
        feedback.textContent = "Vul een gebruikersnaam in.";
        gebruikersnaamInput.focus();
        return;
    }

    submitButton.disabled = true;
    submitButton.textContent = "Registreren...";
    feedback.textContent = "";

    try {
        const response = await fetch(`${apiBaseUrl}/register`, {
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

        const tekst = await response.text();

        if (!response.ok) {
            feedback.textContent = leesBackendFouten(response.status, tekst);
            return;
        }

        feedback.textContent =
            "Je account is aangemaakt. Je kunt nu inloggen.";
        form.reset();
        window.setTimeout(() => {
            window.location.href = "LogIn.html";
        }, 900);
    } catch {
        feedback.textContent =
            "Kan geen verbinding maken met de server.";
    } finally {
        submitButton.disabled = false;
        submitButton.textContent = "Registreren";
    }
});
