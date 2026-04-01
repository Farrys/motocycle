document.addEventListener("DOMContentLoaded", () => {
  const form = document.getElementById("contactForm");
  const ok = document.getElementById("contactOk");
  const error = document.getElementById("contactError");

  form.addEventListener("submit", (event) => {
    event.preventDefault();
    const name = document.getElementById("contactName").value.trim();
    const email = document.getElementById("contactEmail").value.trim();
    const message = document.getElementById("contactMessage").value.trim();
    const valid = name && /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email) && message.length >= 10;

    ok.hidden = !valid;
    error.hidden = valid;
  });
});
